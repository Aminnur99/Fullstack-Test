using MerchantApi.Models;
using MerchantApi.Utils;
using Serilog;

namespace MerchantApi.Services
{
    public class OrderService : IOrderService
    {
        private readonly Dictionary<string, (string Name, string PasswordPlain)> _merchants =
            new()
            {
                { "MK-0001", ("MEGAKART", "MYPASSWORD123") },
                { "MK-0002", ("SHOPSTAR", "SHOP4567") }
            };

        private readonly Serilog.ILogger _logger = Log.ForContext<OrderService>();


        public (bool ok, OrderResponse response) ProcessOrder(OrderRequest req)
        {
            var missing = ValidationHelper.GetMissingRequiredParams(req);
            if (missing != null)
                return (false, new OrderResponse { Result = 0, ResultMessage = $"{missing} is Required" });

            if (!_merchants.TryGetValue(req.MerchantCode, out var m) ||
                !string.Equals(m.Name, req.MerchantName, StringComparison.OrdinalIgnoreCase))
                return AccessDenied();

            string decodedPwd;
            try
            {
                decodedPwd = System.Text.Encoding.UTF8.GetString(Convert.FromBase64String(req.MerchantPassword));
            }
            catch
            {
                return AccessDenied();
            }

            if (decodedPwd != m.PasswordPlain)
                return AccessDenied();

            var expectedSig = SignatureUtil.ComputeSignature(
                req.Timestamp, req.MerchantCode, req.MerchantName, req.OrderRefNo, req.TotalAmount, req.MerchantPassword);

            if (!string.Equals(expectedSig, req.Signature, StringComparison.Ordinal))
                return AccessDenied();

            if (!DateTime.TryParse(req.Timestamp, out var tsUtc) ||
                (DateTime.UtcNow - tsUtc).Duration() > TimeSpan.FromMinutes(5))
                return (false, new OrderResponse { Result = 0, ResultMessage = "Expired timestamp" });

            long itemsSum = 0;
            if (req.Items != null)
            {
                foreach (var it in req.Items)
                {
                    if (it.Quantity > 5)
                        return (false, new OrderResponse { Result = 0, ResultMessage = "Invalid Quantity" });

                    itemsSum += it.UnitPrice * it.Quantity;
                }

                if (itemsSum != req.TotalAmount)
                    return (false, new OrderResponse { Result = 0, ResultMessage = "Invalid Total Amount" });
            }

            var (_, discount, final) = DiscountUtil.CalculateDiscount(req.TotalAmount);

            return (true, new OrderResponse { Result = 1, TotalAmount = req.TotalAmount, TotalDiscount = discount, FinalAmount = final });
        }

        private static (bool, OrderResponse) AccessDenied() =>
            (false, new OrderResponse { Result = 0, ResultMessage = "Access Denied!" });

        public object MaskSensitiveRequest(OrderRequest req) =>
            new { req.MerchantCode, req.MerchantName, MerchantPassword = "****", req.OrderRefNo, req.TotalAmount, req.Items, req.Timestamp, Signature = "****" };
    }
}
