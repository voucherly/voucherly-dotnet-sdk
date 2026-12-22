namespace Voucherly.Sdk.Models;

/// <summary>
/// The prepaid amount of the customer's Company, with the names of the prepaid balance of a Customer. Every amount is <c>null</c> when the Company hides its prices, and the prepaid amount is offered then only when it covers all that is left to pay.
/// </summary>
public class CheckoutPrepaid : VoucherlyObject
{
    /// <summary>
    /// In cents, what is left of the daily allowance on the <c>referenceDate</c> of the Payment. <c>null</c> with no daily cap.
    /// </summary>
    public int? AvailableAmount { get; set { field = value; MarkAssigned(); } }

    /// <summary>
    /// In cents, what was already spent on that day.
    /// </summary>
    public int? UsedAmount { get; set { field = value; MarkAssigned(); } }

    /// <summary>
    /// In cents, what the prepaid amount pays on this Payment.
    /// </summary>
    public int? SpendableAmount { get; set { field = value; MarkAssigned(); } }
}
