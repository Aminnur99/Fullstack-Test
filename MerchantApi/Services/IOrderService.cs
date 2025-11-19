using MerchantApi.Models;

namespace MerchantApi.Services
{
    public interface IOrderService
    {
        (bool ok, OrderResponse response) ProcessOrder(OrderRequest req);
        object MaskSensitiveRequest(OrderRequest req);
    }
}
