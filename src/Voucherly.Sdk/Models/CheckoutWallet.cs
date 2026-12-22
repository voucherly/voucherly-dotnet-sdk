namespace Voucherly.Sdk.Models;

/// <summary>
/// The customer's Voucherly credit, with the names of Customers.CustomerWalletTotals. Its balance is the sum of the parts topped up with meal vouchers, in cash and through a payment.
/// </summary>
public class CheckoutWallet : VoucherlyObject
{
    /// <summary>
    /// In cents, the balance of the credit. Show it in the note of your option.
    /// </summary>
    public int TotalAmount { get; set { field = value; MarkAssigned(); } }

    /// <summary>
    /// In cents, the part topped up with meal vouchers, which pays only food products.
    /// </summary>
    public int TotalVoucherAmount { get; set { field = value; MarkAssigned(); } }

    /// <summary>
    /// In cents, the part topped up in cash.
    /// </summary>
    public int TotalCashAmount { get; set { field = value; MarkAssigned(); } }

    /// <summary>
    /// In cents, the part topped up through a payment, with a card or another digital method.
    /// </summary>
    public int TotalDigitalAmount { get; set { field = value; MarkAssigned(); } }

    /// <summary>
    /// In cents, what the credit pays on this Payment. With a cart of non-food products only, the meal vouchers of the credit pay nothing.
    /// </summary>
    public int SpendableAmount { get; set { field = value; MarkAssigned(); } }

    /// <summary>
    /// The customer can top the credit up, so the option is shown even with an empty balance.
    /// </summary>
    public bool IsTopUpEnabled { get; set { field = value; MarkAssigned(); } }
}
