namespace Voucherly.Sdk.Requests;

/// <summary>
/// A discount you declared, in the shape of the creation.
/// </summary>
public class ConfirmPaymentRequestDiscount : VoucherlyObject
{
    /// <summary>
    /// In cents, what the discount takes off the order as delivered, <c>0</c> when it no longer applies. It may be lower or higher than at creation.
    /// </summary>
    public int Amount { get; set { field = value; MarkAssigned(); } }

    /// <summary>
    /// The promotion behind the discount, found by its <c>externalId</c>, case ignored, which is therefore required. An <c>externalId</c> no discount of the Payment carries adds a discount the merchant gave after the order was placed, and then requires <c>name</c>. For a discount the Payment already has, <c>name</c>, <c>description</c> and <c>code</c> are ignored.
    /// </summary>
    public PaymentDiscountPromotion? Promotion { get; set { field = value; MarkAssigned(); } }
}
