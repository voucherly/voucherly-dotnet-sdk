namespace Voucherly.Sdk.Models;

/// <summary>
/// Who and where, as your order has them. Every field is optional, so you can send what your checkout holds while the customer is still typing.
/// Only the length of each field and the <c>country</c> code are checked: an email or a postal code half written does not fail the request. A blank field counts as missing, and an object with nothing in it counts as no object.
/// </summary>
public class PaymentContactDetails : VoucherlyObject
{
    public string? FirstName { get; set { field = value; MarkAssigned(); } }

    public string? LastName { get; set { field = value; MarkAssigned(); } }

    public string? Company { get; set { field = value; MarkAssigned(); } }

    public string? Email { get; set { field = value; MarkAssigned(); } }

    public string? PhoneNumber { get; set { field = value; MarkAssigned(); } }

    public PaymentAddress? Address { get; set { field = value; MarkAssigned(); } }
}
