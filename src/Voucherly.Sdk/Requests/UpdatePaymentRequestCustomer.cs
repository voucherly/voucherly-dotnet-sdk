namespace Voucherly.Sdk.Requests;

/// <summary>
/// The details of the customer, known once they fill in your checkout.
/// A Customer you named by ID or by reference, or found by a verified contact, stays on the Payment: these details only fill its empty fields. Otherwise the Customer is looked for again by <c>email</c>, as on creation, and a new one takes the details when nobody has them.
/// </summary>
public class UpdatePaymentRequestCustomer : VoucherlyObject
{
    public string? Email { get; set { field = value; MarkAssigned(); } }

    public string? FirstName { get; set { field = value; MarkAssigned(); } }

    public string? LastName { get; set { field = value; MarkAssigned(); } }

    public string? PhoneNumber { get; set { field = value; MarkAssigned(); } }
}
