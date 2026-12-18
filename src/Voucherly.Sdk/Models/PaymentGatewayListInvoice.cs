using Voucherly.Sdk.Enums;

namespace Voucherly.Sdk.Models;

/// <summary>
/// The invoice the Merchant offers at checkout, before a Payment exists.
/// </summary>
public class PaymentGatewayListInvoice : VoucherlyObject
{
    /// <summary>
    /// <c>required</c> when every Payment gets an invoice, so the billing details must make one before the customer can pay. <c>onRequest</c> when the customer chooses: send a <c>taxCode</c> or a <c>vatNumber</c> in the billing details to ask for it. <c>unavailable</c> when the Merchant issues no invoice at checkout, so your checkout shows no invoice fields.
    /// </summary>
    /// <remarks>One of the <see cref="InvoiceAvailability"/> values.</remarks>
    public string? Availability { get; set { field = value; MarkAssigned(); } }
}
