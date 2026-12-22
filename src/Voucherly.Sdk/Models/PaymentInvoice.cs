using Voucherly.Sdk.Enums;

namespace Voucherly.Sdk.Models;

/// <summary>
/// The invoice of the Payment. Whether to offer one at your checkout is <c>invoice</c> of <c>POST /v1/payments/checkout</c>, read before the Payment exists.
/// </summary>
public class PaymentInvoice : VoucherlyObject
{
    /// <summary>
    /// Whether the Payment asks for an invoice, or already has one.
    /// </summary>
    public bool Requested { get; set { field = value; MarkAssigned(); } }

    /// <summary>
    /// The billing data the invoice still lacks, when it is requested or the Merchant asks one for every Payment (<c>required</c> in <c>POST /v1/payments/checkout</c>), in this order: <c>name</c> is <c>company</c> or <c>firstName</c> and <c>lastName</c>, <c>taxId</c> is <c>taxCode</c> or <c>vatNumber</c>, <c>address</c> is the whole <c>address</c>, <c>email</c> is needed when there is no <c>vatNumber</c>. Empty when nothing is missing.
    /// Creation and update refuse billing details that ask for the invoice and could not make one, so this lists data not sent yet, such as on a Payment created before the customer wrote them; <c>sdi</c> and <c>pec</c> appear only on Payments written before the Merchant offered the invoice.
    /// While the list is not empty no transaction starts on the Payment: a request for one fails with <c>INVOICE_DATA_REQUIRED</c> and the same list in <c>missing</c>. Update the Payment with the data, or let the customer write them on the payment page or in the receipt and invoice element of Voucherly.js.
    /// </summary>
    /// <remarks>Each item is one of the <see cref="InvoiceMissingData"/> values.</remarks>
    public List<string>? Missing { get; set { field = value; MarkAssigned(); } }
}
