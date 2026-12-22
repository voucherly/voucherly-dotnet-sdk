namespace Voucherly.Sdk.Requests;

/// <summary>
/// A promotion of your system, such as a cart rule or a coupon of your shop, as <c>product</c> describes the product of a line.
/// </summary>
public class PaymentDiscountPromotion : VoucherlyObject
{
    /// <summary>
    /// The ID of the promotion in your system. A promotion applies once to an order, so two discounts of a Payment cannot share it, case ignored, or the request is refused with a 400 whose <c>parameter</c> is <c>Discounts</c>. A confirmation with <c>lines</c> finds the discount by it and sends back what it is worth on the order as delivered. Returned as the <c>externalId1</c> of the discount, as <c>product.externalId</c> is returned as the <c>productExternalId1</c> of a line.
    /// </summary>
    public string? ExternalId { get; set { field = value; MarkAssigned(); } }

    /// <summary>
    /// The name of the promotion, displayable to the customer. Required, except at confirmation for a discount the Payment already has. Returned as the <c>discountName</c> of the discount.
    /// </summary>
    public string? Name { get; set { field = value; MarkAssigned(); } }

    /// <summary>
    /// A longer explanation of the promotion. Returned as the <c>discountDescription</c> of the discount.
    /// </summary>
    public string? Description { get; set { field = value; MarkAssigned(); } }

    /// <summary>
    /// The code the customer entered in your shop to get the promotion. The payment page shows it among the codes applied, next to <c>name</c>, with nothing to remove it. Voucherly does not validate it. Returned as the <c>externalCouponCode</c> of the discount.
    /// </summary>
    public string? Code { get; set { field = value; MarkAssigned(); } }
}
