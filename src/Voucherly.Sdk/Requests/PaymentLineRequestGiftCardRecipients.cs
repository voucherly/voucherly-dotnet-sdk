namespace Voucherly.Sdk.Requests;

public class PaymentLineRequestGiftCardRecipients : VoucherlyObject
{
    /// <summary>
    /// The recipient's name, printed on the voucher. At most 100 characters.
    /// </summary>
    public string? Name { get; set { field = value; MarkAssigned(); } }

    /// <summary>
    /// Where the voucher is sent. Without it the voucher goes only to the customer.
    /// </summary>
    public string? Email { get; set { field = value; MarkAssigned(); } }

    /// <summary>
    /// A message for this recipient, printed on their voucher instead of the dedication of the line. At most 300 characters.
    /// </summary>
    public string? Dedication { get; set { field = value; MarkAssigned(); } }

    /// <summary>
    /// When the recipient's email leaves, rounded up to the next quarter of an hour. With an offset or <c>Z</c> it is that instant; without one, such as <c>2026-12-24T09:30:00</c>, it is the merchant's local time. From today to 365 days ahead, and not after a fixed expiry of the voucher. Without it the email leaves when the payment is confirmed; without an email it is ignored.
    /// </summary>
    public DateTimeOffset? SendAt { get; set { field = value; MarkAssigned(); } }

    /// <summary>
    /// The day the recipient's email leaves, at 9:00 of the merchant's local time. Use <c>sendAt</c>, which also takes the time; <c>sendAt</c> wins when both are given.
    /// </summary>
    [Obsolete("The day the recipient's email leaves, at 9:00 of the merchant's local time. Use sendAt, which also takes the time; sendAt wins when both are given.")]
    public DateOnly? SendOn { get; set { field = value; MarkAssigned(); } }
}
