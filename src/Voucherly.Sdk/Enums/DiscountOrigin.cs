namespace Voucherly.Sdk.Enums;

/// <summary>
/// Who prices the discount again when the order changes. <c>Creator</c> is a discount you declared, which a confirmation with <c>lines</c> sends back with what it is worth on the order as delivered, when you declared it with a <c>promotion.externalId</c>. <c>Coupon</c> is a Voucherly coupon, which Voucherly prices again. <c>LoyaltySystem</c> is a promotion of the merchant's loyalty system or POS, which that system prices again.
/// </summary>
public static class DiscountOrigin
{
    public const string Creator = "Creator";

    public const string Coupon = "Coupon";

    public const string LoyaltySystem = "LoyaltySystem";
}
