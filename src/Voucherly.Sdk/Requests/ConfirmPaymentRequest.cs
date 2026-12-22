using Voucherly.Sdk.Enums;

namespace Voucherly.Sdk.Requests;

/// <summary>
/// Specify at most one of:
/// - nothing, to capture every authorized transaction in full;
/// - <c>transactions</c>, to choose yourself which transactions to capture and for how much;
/// - <c>lines</c>, to confirm the quantities actually delivered: Voucherly adds them up, discounts of the Payment included, and settles the transactions on that amount;
/// - <c>finalAmount</c> with <c>foodAmount</c>, to confirm at an amount without resending the lines.
/// A confirmation accounts, it does not rewrite the order: the lines, the discounts and the amounts of the Payment keep describing what was ordered, and what was settled is in <c>confirmedAmount</c>, <c>cancelledAmount</c> and <c>refundedAmount</c>, and per line in <c>confirmedQuantity</c>.
/// With <c>lines</c> or with the amounts, meal vouchers cover at most the food amount and the other transactions cover the rest: authorizations are captured partially or voided. Money already captured is given back only as <c>refundMode</c> allows.
/// </summary>
public class ConfirmPaymentRequest : VoucherlyObject
{
    /// <summary>
    /// List of transactions to be confirmed.
    /// </summary>
    public List<ConfirmPaymentRequestTransaction>? Transactions { get; set { field = value; MarkAssigned(); } }

    /// <summary>
    /// Every line of the Payment with the quantity delivered, <c>0</c> for a line not delivered. Each one is paired with a line of the Payment by your own <c>externalId</c> first and, when it is not sent, by product: <c>productId</c>, then <c>product.externalId</c>, then product name and variant, in any order; lines sharing the same product are paired in order of appearance, which is why sending your own <c>externalId</c> is the safe choice.
    /// Prices stay the ones ordered, a discount on the whole line follows the quantity, and the discounts of the Payment are applied to the amount delivered: a discount of <c>level</c> <c>Subtotal</c> stays whole, unless you send it back in <c>discounts</c>. The one way a line can cost more than ordered is <c>pieces</c>, on a line created with <c>product.unit</c>: their amounts replace the ordered price, within what the <c>PreauthorizationMargin</c> line authorised. The line keeps what was ordered and carries the result in <c>confirmedQuantity</c>, <c>confirmedFinalAmount</c> and <c>confirmedPieces</c>. A line missing or matching no line of the Payment fails with <c>LINES_MISMATCH</c>; a quantity above the ordered one fails with <c>QUANTITY_EXCEEDS_ORDERED</c>. The <c>PreauthorizationMargin</c> line is the exception: leave it out, or send it with quantity <c>0</c>.
    /// </summary>
    public List<ConfirmPaymentRequestLine>? Lines { get; set { field = value; MarkAssigned(); } }

    /// <summary>
    /// Only with <c>lines</c>: the discounts you declared at creation with a <c>promotion.externalId</c>, each with what your system takes off the order once it is changed. Voucherly cannot price them again, since their rules are yours: a percentage of the cart that drops with the goods removed comes back lower, one the merchant raised or added after the order was placed comes back higher or new. Every discount you declared with a <c>promotion.externalId</c> must come back, with <c>amount</c> <c>0</c> when it no longer applies, or the confirmation fails with <c>DISCOUNTS_MISMATCH</c>; one you declared without it stays whole. Together they never take off more than the lines delivered.
    /// Coupons of Voucherly and promotions of the merchant's loyalty system are priced by Voucherly and are not sent back: sending one fails with <c>DISCOUNTS_MISMATCH</c>.
    /// </summary>
    public List<ConfirmPaymentRequestDiscount>? Discounts { get; set { field = value; MarkAssigned(); } }

    /// <summary>
    /// The amount to confirm, in cents. It only drives what is captured, voided and given back on the transactions. Requires <c>foodAmount</c>.
    /// </summary>
    public int? FinalAmount { get; set { field = value; MarkAssigned(); } }

    /// <summary>
    /// The part of <c>finalAmount</c> that meal vouchers can pay, in cents. Requires <c>finalAmount</c>, and can't be higher than it.
    /// </summary>
    public int? FoodAmount { get; set { field = value; MarkAssigned(); } }

    /// <summary>
    /// How money already captured is given back when the confirmed amounts are lower than what was captured. Only with <c>lines</c>, or with <c>finalAmount</c> and <c>foodAmount</c>. Defaults to <c>NoRefund</c>.
    /// </summary>
    /// <remarks>One of the <see cref="RefundMode"/> values.</remarks>
    public string? RefundMode { get; set { field = value; MarkAssigned(); } }
}
