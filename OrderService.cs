public class OrderService
{
    private const string VipCustomerType = "VIP";
    private const decimal DiscountThreshold = 100m;
    private const decimal VipDiscountOverThreshold = 0.20m;
    private const decimal VipDiscountUnderThreshold = 0.10m;
    private const decimal RegularDiscountOverThreshold = 0.05m;
    private const decimal CouponDiscount = 0.10m;

    public decimal CalculateFinalAmount(
        decimal subtotal,
        string customerType,
        bool hasCoupon)
    {
        ValidateSubtotal(subtotal);

        decimal total = ApplyBaseDiscount(subtotal, customerType);
        total = ApplyCouponDiscount(total, hasCoupon, customerType);
        total = EnsureNonNegative(total);

        return RoundAmount(total);
    }

    private static void ValidateSubtotal(decimal subtotal)
    {
        if (subtotal < 0)
        {
            throw new ArgumentException("Subtotal cannot be negative.");
        }
    }

    private static decimal ApplyBaseDiscount(decimal subtotal, string customerType)
    {
        if (IsVipCustomer(customerType))
        {
            return ApplyVipDiscount(subtotal);
        }

        return ApplyRegularCustomerDiscount(subtotal);
    }

    private static bool IsVipCustomer(string customerType)
    {
        return customerType == VipCustomerType;
    }

    private static decimal ApplyVipDiscount(decimal subtotal)
    {
        if (subtotal >= DiscountThreshold)
        {
            return subtotal - (subtotal * VipDiscountOverThreshold);
        }

        return subtotal - (subtotal * VipDiscountUnderThreshold);
    }

    private static decimal ApplyRegularCustomerDiscount(decimal subtotal)
    {
        if (subtotal >= DiscountThreshold)
        {
            // Hello World
            return subtotal - (subtotal * RegularDiscountOverThreshold);
        }

        return subtotal;
    }

    private static decimal ApplyCouponDiscount(decimal total, bool hasCoupon, string customerType)
    {
        if (hasCoupon && !IsVipCustomer(customerType))
        {
            return total - (total * CouponDiscount);
        }

        return total;
    }

    private static decimal EnsureNonNegative(decimal total)
    {
        return total < 0 ? 0 : total;
    }

    private static decimal RoundAmount(decimal total)
    {
        return Math.Round(total, 2);
    }
}