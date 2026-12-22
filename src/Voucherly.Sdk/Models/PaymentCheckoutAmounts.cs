namespace Voucherly.Sdk.Models;

/// <summary>
/// The amounts of a Payment, in cents.
/// </summary>
public class PaymentCheckoutAmounts : VoucherlyObject
{
    /// <summary>
    /// In cents, the sum of the lines before any discount.
    /// </summary>
    public int TotalAmount { get; set { field = value; MarkAssigned(); } }

    /// <summary>
    /// In cents, the sum of the <c>finalAmount</c> of the lines, before the discounts of <c>level</c> <c>Subtotal</c>.
    /// </summary>
    public int SubtotalAmount { get; set { field = value; MarkAssigned(); } }

    /// <summary>
    /// In cents, every discount, on the lines and on the whole Payment.
    /// </summary>
    public int DiscountAmount { get; set { field = value; MarkAssigned(); } }

    /// <summary>
    /// In cents, what the customer pays.
    /// </summary>
    public int FinalAmount { get; set { field = value; MarkAssigned(); } }

    /// <summary>
    /// In cents, the part of <c>finalAmount</c> that meal vouchers can pay.
    /// </summary>
    public int FoodAmount { get; set { field = value; MarkAssigned(); } }
}
