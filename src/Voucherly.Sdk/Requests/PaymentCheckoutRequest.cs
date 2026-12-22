using Voucherly.Sdk.Enums;
using Voucherly.Sdk.Models;

namespace Voucherly.Sdk.Requests;

/// <summary>
/// Request body for checking out a Payment. It takes the fields of Create a Payment, none of them required, and a missing <c>mode</c> is <c>Payment</c>.
/// </summary>
public class PaymentCheckoutRequest : VoucherlyObject
{
    /// <summary>
    /// A unique string to reference the Payment. This can be a customer ID, a cart ID, or similar, and can be used to reconcile the Payment with your internal systems.
    /// </summary>
    public string? ReferenceId { get; set { field = value; MarkAssigned(); } }

    /// <summary>
    /// The date this Payment refers to in your own system, when it differs from the date it is created on.
    /// </summary>
    public DateOnly? ReferenceDate { get; set { field = value; MarkAssigned(); } }

    /// <remarks>One of the <see cref="PaymentMode"/> values.</remarks>
    public string? Mode { get; set { field = value; MarkAssigned(); } }

    /// <summary>
    /// The ID of the Company of the Customer of this Payment. If empty, the Company associated with the Customer will be used, if one exists.
    /// You cannot specify both <c>company</c> and <c>companyId</c>. A Company that doesn't exist, or of another merchant, answers 404.
    /// </summary>
    public string? CompanyId { get; set { field = value; MarkAssigned(); } }

    public CreatePaymentRequestCompany? Company { get; set { field = value; MarkAssigned(); } }

    /// <summary>
    /// The ID of an existing Customer of this Payment.
    /// </summary>
    public string? CustomerId { get; set { field = value; MarkAssigned(); } }

    public CreatePaymentRequestCustomer? Customer { get; set { field = value; MarkAssigned(); } }

    /// <summary>
    /// The email address of the customer associated with this Payment. Send <c>customer.email</c> instead.
    /// </summary>
    [Obsolete("The email address of the customer associated with this Payment. Send customer.email instead.")]
    public string? CustomerEmail { get; set { field = value; MarkAssigned(); } }

    /// <summary>
    /// The first name of the customer associated with this Payment. Send <c>customer.firstName</c> instead.
    /// </summary>
    [Obsolete("The first name of the customer associated with this Payment. Send customer.firstName instead.")]
    public string? CustomerFirstName { get; set { field = value; MarkAssigned(); } }

    /// <summary>
    /// The last name of the customer associated with this Payment. Send <c>customer.lastName</c> instead.
    /// </summary>
    [Obsolete("The last name of the customer associated with this Payment. Send customer.lastName instead.")]
    public string? CustomerLastName { get; set { field = value; MarkAssigned(); } }

    /// <summary>
    /// The phone number of the customer associated with this Payment. Send <c>customer.phoneNumber</c> instead.
    /// </summary>
    [Obsolete("The phone number of the customer associated with this Payment. Send customer.phoneNumber instead.")]
    public string? CustomerPhoneNumber { get; set { field = value; MarkAssigned(); } }

    /// <summary>
    /// The ID of the Customer's PaymentMethod to attach to this Payment.
    /// </summary>
    public string? CustomerPaymentMethodId { get; set { field = value; MarkAssigned(); } }

    /// <summary>
    /// Default PaymentGateway used for the first transaction.
    /// </summary>
    public string? SelectedPaymentGatewayId { get; set { field = value; MarkAssigned(); } }

    /// <summary>
    /// The ID of the PaymentGatewayConfiguration to use for this Payment, in the form <c>pgc_01kg2gestgepdbmsn7hs6bsrwp</c>. Use it when the same gateway is configured more than once and you need a specific configuration. When omitted, the configuration is resolved in this order: the default configuration of the API key used for the request, then the one of the Store the Payment refers to, then the Merchant default configuration.
    /// </summary>
    public string? PaymentGatewayConfigurationId { get; set { field = value; MarkAssigned(); } }

    public Dictionary<string, string>? Metadata { get; set { field = value; MarkAssigned(); } }

    /// <summary>
    /// An array of PaymentLine objects representing the line items (products or services) to include in this Payment. Each line must reference a product either by <c>productId</c>, by an inline <c>product</c> object, or both (in which case the inline <c>product</c> overrides the referenced Product configuration).
    /// </summary>
    public List<PaymentLineRequest>? Lines { get; set { field = value; MarkAssigned(); } }

    /// <summary>
    /// The discounts of this Payment. A discount either states its own <c>amount</c>, taken off the subtotal, or carries only a <c>couponCode</c> that Voucherly prices. Not allowed with <c>mode</c> <c>Wallet</c> or <c>Setup</c>, nor on a Payment without lines.
    /// </summary>
    public List<PaymentDiscountRequest>? Discounts { get; set { field = value; MarkAssigned(); } }

    /// <summary>
    /// Lets the customer apply promotion codes, loyalty card coupons and loyalty rewards on the Checkout page. Defaults to <c>false</c>.
    /// </summary>
    public bool? AllowPromotions { get; set { field = value; MarkAssigned(); } }

    /// <summary>
    /// Seconds the customer has to complete the checkout, after which the Payment is voided.
    /// </summary>
    public int? Timeout { get; set { field = value; MarkAssigned(); } }

    /// <summary>
    /// When the Payment counts as paid. Defaults to <c>Standard</c>. See Create a Payment.
    /// </summary>
    /// <remarks>One of the <see cref="CompletionMode"/> values.</remarks>
    public string? CompletionMode { get; set { field = value; MarkAssigned(); } }

    /// <summary>
    /// The ID of an existing store, in the form <c>sto_01jkqh8ksaeszr3kme0vcq0hbz</c>. Use <c>store</c> instead to identify it by your own identifiers.
    /// </summary>
    public string? StoreId { get; set { field = value; MarkAssigned(); } }

    public CreatePaymentRequestStore? Store { get; set { field = value; MarkAssigned(); } }

    /// <summary>
    /// Transactions to prepare on the Payment, each bound to a specific payment gateway.
    /// </summary>
    public List<CreatePaymentRequestTransaction>? Transactions { get; set { field = value; MarkAssigned(); } }

    /// <summary>
    /// Enable or disable auto confirm. Ignored here.
    /// </summary>
    public bool? IsAutoConfirm { get; set { field = value; MarkAssigned(); } }

    /// <summary>
    /// What to do when the amount to charge is below the minimum a payment gateway accepts. With <c>HideGateways</c> such a gateway is left out of the answer. If you don't specify anything the default Merchant configuration will be used.
    /// </summary>
    /// <remarks>One of the <see cref="ExceedingAmountMode"/> values.</remarks>
    public string? ExceedingAmountMode { get; set { field = value; MarkAssigned(); } }

    /// <summary>
    /// The URL to which Voucherly should send customers when payment is complete. Ignored here.
    /// </summary>
    public string? RedirectOkUrl { get; set { field = value; MarkAssigned(); } }

    /// <summary>
    /// The URL to which Voucherly should send customers when payment is cancelled or failed. Ignored here.
    /// </summary>
    public string? RedirectKoUrl { get; set { field = value; MarkAssigned(); } }

    /// <summary>
    /// The URL of the Server-to-Server (S2S) callback. Ignored here.
    /// </summary>
    public string? CallbackUrl { get; set { field = value; MarkAssigned(); } }

    /// <summary>
    /// The language of Voucherly Checkout page.
    /// </summary>
    public string? Language { get; set { field = value; MarkAssigned(); } }

    /// <summary>
    /// The country of the purchase. If different from Italy, voucher payment gateways are not offered.
    /// </summary>
    public string? Country { get; set { field = value; MarkAssigned(); } }

    /// <summary>
    /// Purchase shipping address, as free text. Send <c>shippingDetails</c> instead.
    /// </summary>
    [Obsolete("Purchase shipping address, as free text. Send shippingDetails instead.")]
    public string? ShippingAddress { get; set { field = value; MarkAssigned(); } }

    /// <summary>
    /// The billing details of the order. Ignored here.
    /// </summary>
    public PaymentBillingDetails? BillingDetails { get; set { field = value; MarkAssigned(); } }

    /// <summary>
    /// The delivery details of the order. Ignored here.
    /// </summary>
    public PaymentContactDetails? ShippingDetails { get; set { field = value; MarkAssigned(); } }
}
