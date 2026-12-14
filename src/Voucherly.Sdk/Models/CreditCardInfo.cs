namespace Voucherly.Sdk.Models;

/// <summary>
/// If this is a card PaymentMethod, this contains the user’s card details.
/// </summary>
public class CreditCardInfo : VoucherlyObject
{
    /// <summary>
    /// Card brand.
    /// </summary>
    public string? Brand { get; set { field = value; MarkAssigned(); } }

    /// <summary>
    /// Card masked PAN.
    /// </summary>
    public string? Pan { get; set { field = value; MarkAssigned(); } }

    /// <summary>
    /// The card's expiration date, typically in MM/YY format. Empty when the payment gateway did not report it.
    /// </summary>
    public string? Expiration { get; set { field = value; MarkAssigned(); } }

    /// <summary>
    /// Two-digit number representing the card’s expiration month. Null when the payment gateway did not report the expiration.
    /// </summary>
    public int? ExpirationMonth { get; set { field = value; MarkAssigned(); } }

    /// <summary>
    /// Four-digit number representing the card’s expiration year. Null when the payment gateway did not report the expiration.
    /// </summary>
    public int? ExpirationYear { get; set { field = value; MarkAssigned(); } }

    /// <summary>
    /// The card product type (e.g., "Visa Classic", "Mastercard Gold"). Null when the payment gateway does not provide it.
    /// </summary>
    public string? Product { get; set { field = value; MarkAssigned(); } }

    /// <summary>
    /// The identifier the payment gateway gives to the card number, the same on every payment made with that card. It is unique only within the gateway that issued it, so compare two fingerprints only when the payment methods share the gateway. Null when the gateway does not provide one.
    /// </summary>
    public string? Fingerprint { get; set { field = value; MarkAssigned(); } }
}
