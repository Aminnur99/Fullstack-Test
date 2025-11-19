using MerchantApi.Models;

namespace MerchantApi.Utils
{
    public static class ValidationHelper
    {
        public static string? GetMissingRequiredParams(OrderRequest req) =>
            string.IsNullOrEmpty(req.MerchantCode) ? "merchantCode" :
            string.IsNullOrEmpty(req.MerchantName) ? "merchantName" :
            string.IsNullOrEmpty(req.MerchantPassword) ? "merchantPassword" :
            string.IsNullOrEmpty(req.OrderRefNo) ? "orderRefNo" :
            req.TotalAmount == 0 ? "totalAmount" :
            string.IsNullOrEmpty(req.Timestamp) ? "timestamp" :
            string.IsNullOrEmpty(req.Signature) ? "signature" : null;
    }
}
