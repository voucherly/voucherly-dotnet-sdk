using Voucherly.Sdk.Enums;

namespace Voucherly.Sdk.Models;

/// <summary>
/// Detailed information about a payment gateway, including merchant configuration and parameters.
/// </summary>
public class PaymentGateway : VoucherlyObject
{
    /// <summary>
    /// Unique identifier for the payment gateway.
    /// </summary>
    public string? Id { get; set { field = value; MarkAssigned(); } }

    /// <summary>
    /// The display name of the payment gateway (e.g., "Visa", "Mastercard", "Edenred").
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
    /// The name the Payment Component shows the customer for this payment gateway, such as "Credito personale" for the customer's Voucherly credit or "Quota prepagata" for the prepaid amount of their company. Use it for your own checkout option of a gateway with no modalities, so it reads the same as the component.
    /// </summary>
    public string? CheckoutName { get; set { field = value; MarkAssigned(); } }

    /// <summary>
    /// URLs of the images of this payment gateway, to show side by side in your own checkout option. Empty for the customer's own balances, the Voucherly credit and the prepaid amount, which are shown by name only.
    /// </summary>
    public List<string>? CheckoutImages { get; set { field = value; MarkAssigned(); } }

    /// <summary>
    /// Indicates whether this payment gateway is currently active and available for use.
    /// </summary>
    public bool IsActive { get; set { field = value; MarkAssigned(); } }

    /// <summary>
    /// Merchant-specific configuration for this payment gateway.
    /// </summary>
    public MerchantPaymentGateway? MerchantConfiguration { get; set { field = value; MarkAssigned(); } }

    /// <summary>
    /// An array of configuration parameters for this payment gateway.
    /// </summary>
    public List<PaymentGatewayParameter>? Parameters { get; set { field = value; MarkAssigned(); } }

    /// <summary>
    /// The modalities of this payment gateway that the merchant has switched on, such as cards and express wallets for a card processor. Returned only with <c>include=Methods</c>.
    /// </summary>
    public List<PaymentGatewayMethod>? Methods { get; set { field = value; MarkAssigned(); } }
}
