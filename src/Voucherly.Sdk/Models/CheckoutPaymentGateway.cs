using Voucherly.Sdk.Enums;

namespace Voucherly.Sdk.Models;

/// <summary>
/// A payment gateway of the checkout of a Payment, as in List all PaymentGateways with <c>include=Methods</c>, and the customer's balance for the credit and the prepaid amount.
/// </summary>
public class CheckoutPaymentGateway : VoucherlyObject
{
    /// <summary>
    /// Unique identifier for the payment gateway.
    /// </summary>
    public string? Id { get; set { field = value; MarkAssigned(); } }

    /// <summary>
    /// The display name of the payment gateway.
    /// </summary>
    public string? Name { get; set { field = value; MarkAssigned(); } }

    /// <summary>
    /// The type of payment gateway.
    /// </summary>
    /// <remarks>One of the <see cref="PaymentGatewayType"/> values.</remarks>
    public string? Type { get; set { field = value; MarkAssigned(); } }

    /// <summary>
    /// The type of checkout action required by this payment gateway.
    /// </summary>
    /// <remarks>One of the <see cref="CheckoutAction"/> values.</remarks>
    public string? PaymentAction { get; set { field = value; MarkAssigned(); } }

    /// <summary>
    /// URL of the image to display for this payment gateway.
    /// </summary>
    public string? Image { get; set { field = value; MarkAssigned(); } }

    /// <summary>
    /// URL of the image to display for this payment gateway in the checkout page.
    /// </summary>
    public string? CheckoutImage { get; set { field = value; MarkAssigned(); } }

    /// <summary>
    /// URL of the icon to display for this payment gateway.
    /// </summary>
    public string? Icon { get; set { field = value; MarkAssigned(); } }

    /// <summary>
    /// The name the Payment Component shows the customer for this payment gateway. Use it for your own checkout option of a gateway with no modalities.
    /// </summary>
    public string? CheckoutName { get; set { field = value; MarkAssigned(); } }

    /// <summary>
    /// URLs of the images of this payment gateway, to show side by side in your own checkout option. Empty for the credit and the prepaid amount, which are shown by name only.
    /// </summary>
    public List<string>? CheckoutImages { get; set { field = value; MarkAssigned(); } }

    /// <summary>
    /// Always <c>true</c> here.
    /// </summary>
    public bool IsActive { get; set { field = value; MarkAssigned(); } }

    /// <summary>
    /// Merchant-specific configuration for this payment gateway.
    /// </summary>
    public MerchantPaymentGateway? MerchantConfiguration { get; set { field = value; MarkAssigned(); } }

    /// <summary>
    /// Never returned here.
    /// </summary>
    public List<PaymentGatewayParameter>? Parameters { get; set { field = value; MarkAssigned(); } }

    /// <summary>
    /// The modalities left to offer for this Payment, the express ones included. Empty for a gateway without modalities.
    /// </summary>
    public List<PaymentGatewayMethod>? Methods { get; set { field = value; MarkAssigned(); } }

    /// <summary>
    /// The customer's credit, on <c>WALLET</c> only. Missing without a <c>customerId</c> and without lines.
    /// </summary>
    public CheckoutWallet? Wallet { get; set { field = value; MarkAssigned(); } }

    /// <summary>
    /// The prepaid amount of the customer's Company, on <c>PREPAID</c> only. Missing without a <c>customerId</c> and without lines.
    /// </summary>
    public CheckoutPrepaid? Prepaid { get; set { field = value; MarkAssigned(); } }
}
