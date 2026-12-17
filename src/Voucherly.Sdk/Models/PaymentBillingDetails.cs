namespace Voucherly.Sdk.Models;

/// <summary>
/// Who pays and where, as your order has them, and the data of the invoice when the customer asks for one. Every field is optional, so you can send what your checkout holds while the customer is still typing.
/// Only the length of each field and the <c>country</c> code are checked when you send them: a tax code half written does not fail the request. Whether the data make an invoice is checked when the Payment needs one, and <c>invoice.problem</c> of the Payment says what is missing.
/// A company is invoiced by <c>company</c> and <c>vatNumber</c>. A private customer by <c>firstName</c>, <c>lastName</c> and, in Italy, <c>taxCode</c>, with an <c>email</c> for the copy of the invoice. The invoice also needs the <c>address</c>, with <c>postalCode</c>, <c>city</c> and, in Italy, <c>province</c>.
/// </summary>
public class PaymentBillingDetails : VoucherlyObject
{
    public string? FirstName { get; set { field = value; MarkAssigned(); } }

    public string? LastName { get; set { field = value; MarkAssigned(); } }

    public string? Company { get; set { field = value; MarkAssigned(); } }

    public string? Email { get; set { field = value; MarkAssigned(); } }

    public string? PhoneNumber { get; set { field = value; MarkAssigned(); } }

    public PaymentAddress? Address { get; set { field = value; MarkAssigned(); } }

    /// <summary>
    /// The codice fiscale of the customer, or of the company when it has one apart from the VAT number.
    /// </summary>
    public string? TaxCode { get; set { field = value; MarkAssigned(); } }

    /// <summary>
    /// The VAT number of the company. With one, the invoice goes to the company.
    /// </summary>
    public string? VatNumber { get; set { field = value; MarkAssigned(); } }

    /// <summary>
    /// The recipient code of the company at the SdI, which delivers the invoice to it.
    /// </summary>
    public string? Sdi { get; set { field = value; MarkAssigned(); } }

    /// <summary>
    /// The certified email the SdI delivers the invoice to, when the company has no <c>sdi</c>.
    /// </summary>
    public string? Pec { get; set { field = value; MarkAssigned(); } }
}
