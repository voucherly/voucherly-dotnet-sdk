using Voucherly.Sdk.Models;

namespace Voucherly.Sdk.Requests;

/// <summary>
/// Request body for updating a Payment. Every field is optional, and a field left out stays as it is.
/// </summary>
public class UpdatePaymentRequest : VoucherlyObject
{
    /// <summary>
    /// The whole new cart. It replaces every line of the Payment, together with the discounts you declared on it, and the Payment is priced again as on creation. A Payment created without lines takes none.
    /// </summary>
    public List<PaymentLineRequest>? Lines { get; set { field = value; MarkAssigned(); } }

    /// <summary>
    /// The discounts of the new cart, sent together with <c>lines</c>. Leaving them out with new <c>lines</c> removes the ones you declared before. A coupon code can't be sent here.
    /// </summary>
    public List<PaymentDiscountRequest>? Discounts { get; set { field = value; MarkAssigned(); } }

    /// <summary>
    /// The new reference of the Payment, unique among your Payments. An empty string takes the reference away.
    /// </summary>
    public string? ReferenceId { get; set { field = value; MarkAssigned(); } }

    /// <summary>
    /// Merged key by key into the metadata of the Payment. A key you send takes its value, an empty value removes the key, and the keys you don't send stay. The Payment holds up to 10 keys once merged.
    /// </summary>
    public Dictionary<string, string>? Metadata { get; set { field = value; MarkAssigned(); } }

    public UpdatePaymentRequestCustomer? Customer { get; set { field = value; MarkAssigned(); } }

    /// <summary>
    /// The ID of an existing store to move the Payment to, in the form <c>sto_01jkqh8ksaeszr3kme0vcq0hbz</c>. Use <c>store</c> instead to identify it by your own identifiers, never both. <c>null</c> takes the store away.
    /// </summary>
    public string? StoreId { get; set { field = value; MarkAssigned(); } }

    public CreatePaymentRequestStore? Store { get; set { field = value; MarkAssigned(); } }

    /// <summary>
    /// The billing details of the order. They replace the ones of the Payment whole, and <c>null</c> takes them away. With the invoice on request, a <c>taxCode</c> or a <c>vatNumber</c> asks for the invoice instead of the scontrino, and leaving both out goes back to the scontrino. Billing details that ask for the invoice must make one, as on creation, or the update fails with <c>VALIDATION_ERROR</c> on the field to fix. The customer may have corrected them on the payment page or in the receipt and invoice element of Voucherly.js, so read <c>billingDetails</c> of the Payment first and send those, or the customer's corrections are lost.
    /// </summary>
    public PaymentBillingDetails? BillingDetails { get; set { field = value; MarkAssigned(); } }

    /// <summary>
    /// The delivery details of the order. They replace the ones of the Payment whole, and <c>null</c> takes them away.
    /// </summary>
    public PaymentContactDetails? ShippingDetails { get; set { field = value; MarkAssigned(); } }
}
