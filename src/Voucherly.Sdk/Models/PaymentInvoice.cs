using Voucherly.Sdk.Enums;

namespace Voucherly.Sdk.Models;

/// <summary>
/// The invoice of the Payment, as your checkout needs it to collect the invoice data.
/// </summary>
public class PaymentInvoice : VoucherlyObject
{
    /// <summary>
    /// <c>required</c> when every Payment of this sales channel gets an invoice, so the billing details must make one before the customer can pay. <c>onRequest</c> when the customer chooses: send a <c>taxCode</c> or a <c>vatNumber</c> in the billing details to ask for it. <c>unavailable</c> when the merchant issues no invoice at checkout.
    /// </summary>
    /// <remarks>One of the <see cref="InvoiceAvailability"/> values.</remarks>
    public string? Availability { get; set { field = value; MarkAssigned(); } }

    /// <summary>
    /// Whether the Payment asks for an invoice, or already has one.
    /// </summary>
    public bool Requested { get; set { field = value; MarkAssigned(); } }

    /// <summary>
    /// What in the billing details keeps the requested invoice from being issued, or <c>null</c> when nothing does. Until it is fixed, the payment page shows the reason and the customer cannot pay.
    /// </summary>
    /// <remarks>One of the <see cref="InvoiceProblem"/> values.</remarks>
    public string? Problem { get; set { field = value; MarkAssigned(); } }
}
