namespace Voucherly.Sdk.Requests;

/// <summary>
/// Only on a line whose <c>productId</c> is a voucher of your catalogue. When the payment is confirmed, the line issues one voucher per unit, each with its own code and QR, emailed as a PDF to the customer. A voucher line is never food, so meal vouchers cannot pay for it, and a voucher with tariffs takes exactly one of them in <c>modifiers</c>.
/// </summary>
public class PaymentLineRequestGiftCard : VoucherlyObject
{
    /// <summary>
    /// A message from the buyer, printed on each voucher of the line that has no dedication of its own. At most 300 characters.
    /// </summary>
    public string? Dedication { get; set { field = value; MarkAssigned(); } }

    /// <summary>
    /// Who each voucher of the line is for, in the order of the vouchers, at most one per unit. The customer still receives every voucher; a recipient with an email also receives an email on behalf of the merchant, with a link to the page of their voucher. The email is used only to deliver the voucher.
    /// </summary>
    public List<PaymentLineRequestGiftCardRecipients>? Recipients { get; set { field = value; MarkAssigned(); } }
}
