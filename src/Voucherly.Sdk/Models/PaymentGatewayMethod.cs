using Voucherly.Sdk.Enums;

namespace Voucherly.Sdk.Models;

/// <summary>
/// A modality of a payment gateway. Its <c>code</c>, after the gateway <c>id</c> and a colon (<c>STRIPE:cards</c>), offers it alone in <c>paymentGateways.allowed</c> of the Payment Component.
/// </summary>
public class PaymentGatewayMethod : VoucherlyObject
{
    /// <summary>
    /// Identifier of the modality within its payment gateway.
    /// </summary>
    public string? Code { get; set { field = value; MarkAssigned(); } }

    /// <summary>
    /// The display name of the modality.
    /// </summary>
    public string? Name { get; set { field = value; MarkAssigned(); } }

    /// <summary>
    /// The type of the modality, which can differ from the type of its gateway, as the meal vouchers of a digital wallet do.
    /// </summary>
    /// <remarks>One of the <see cref="PaymentGatewayType"/> values.</remarks>
    public string? Type { get; set { field = value; MarkAssigned(); } }

    /// <summary>
    /// The name the Payment Component shows the customer for this modality, such as "Carta di credito o debito" for cards or the name of the merchant's account. Use it for your own checkout option, so it reads the same as the component.
    /// </summary>
    public string? CheckoutName { get; set { field = value; MarkAssigned(); } }

    /// <summary>
    /// URLs of the images of this modality, to show side by side in your own checkout option. One for most modalities, such as the Apple Pay or Google Pay mark; both marks for the express button of a payment provider, which opens Apple Pay or Google Pay; empty for a modality with no image.
    /// </summary>
    public List<string>? CheckoutImages { get; set { field = value; MarkAssigned(); } }

    /// <summary>
    /// True when the modality is paid from a button of its own, which opens its sheet or popup on the customer's click, such as Google Pay and Apple Pay. Mount it with <c>Voucherly.initExpress</c> in place of your own pay button. False when it is paid through the Payment Component, such as cards and meal vouchers.
    /// </summary>
    public bool IsExpress { get; set { field = value; MarkAssigned(); } }
}
