namespace MerchantApi.Utils
{
    public static class DiscountUtil
    {
        public static (int percent, long discountCents, long finalAmount) CalculateDiscount(long totalAmount)
        {
            var myr = totalAmount / 100;
            int basePercent = myr < 200 ? 0 : myr <= 500 ? 5 : myr <= 800 ? 7 : myr <= 1200 ? 10 : 15;
            return (basePercent, totalAmount * basePercent / 100, totalAmount - totalAmount * basePercent / 100);
        }
    }
}
