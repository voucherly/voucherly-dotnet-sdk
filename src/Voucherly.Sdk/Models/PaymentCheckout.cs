namespace Voucherly.Sdk.Models;

/// <summary>
/// What the Payment Component offers to pay a Payment, saved or only built from a body. Draw from it only the options of your own checkout.
/// </summary>
public class PaymentCheckout : VoucherlyObject
{
    /// <summary>
    /// The ID of the PaymentGatewayConfiguration the methods come from, resolved as on Payment creation.
    /// </summary>
    public string? PaymentGatewayConfigurationId { get; set { field = value; MarkAssigned(); } }

    /// <summary>
    /// The ID of the Store of the Payment. <c>null</c> when the body names no Store, or one that does not exist yet.
    /// </summary>
    public string? StoreId { get; set { field = value; MarkAssigned(); } }

    /// <summary>
    /// The invoice a Payment of the Merchant offers, so your checkout can show its invoice fields. It depends on the Merchant and the environment only.
    /// </summary>
    public PaymentGatewayListInvoice? Invoice { get; set { field = value; MarkAssigned(); } }

    /// <summary>
    /// The amounts of the Payment, priced as on creation. <c>null</c> without lines, and when the Company of the customer hides its prices.
    /// </summary>
    public PaymentCheckoutAmounts? Amounts { get; set { field = value; MarkAssigned(); } }

    /// <summary>
    /// The lines of the Payment, the products given by a coupon included (<c>origin</c> <c>Coupon</c>). <c>null</c> without lines, and when the prices are hidden.
    /// </summary>
    public List<PaymentLine>? Lines { get; set { field = value; MarkAssigned(); } }

    /// <summary>
    /// The discounts of the Payment. <c>null</c> without lines, and when the prices are hidden.
    /// </summary>
    public List<PaymentDiscount>? Discounts { get; set { field = value; MarkAssigned(); } }

    /// <summary>
    /// The payment gateways the Payment Component offers, the customer's credit (<c>WALLET</c>) and prepaid amount (<c>PREPAID</c>) first. A gateway with modalities carries in <c>methods</c> only the ones left, and is listed only while one is left; a gateway without modalities, such as a meal voucher circuit, has empty <c>methods</c> and counts as one option of its <c>type</c>.
    /// Draw one option per modality, except meal vouchers: everything of <c>type</c> <c>MealVoucher</c> goes into a single option, which mounts the Payment Component with <c>paymentGateways.allowed: ["MealVoucher"]</c>.
    /// </summary>
    public List<CheckoutPaymentGateway>? PaymentGateways { get; set { field = value; MarkAssigned(); } }
}
