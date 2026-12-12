namespace Voucherly.Sdk.Models;

public class PaymentLineDiscounts : VoucherlyObject
{
    /// <summary>
    /// The position of the discount in the <c>discounts</c> of the Payment, from 0.
    /// </summary>
    public int DiscountIndex { get; set { field = value; MarkAssigned(); } }

    /// <summary>
    /// In cents, what the discount takes off this line.
    /// </summary>
    public int Amount { get; set { field = value; MarkAssigned(); } }
}
