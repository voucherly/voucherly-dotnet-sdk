using Voucherly.Sdk.Enums;

namespace Voucherly.Sdk.Models;

public class PaymentDiscount : VoucherlyObject
{
    /// <summary>
    /// The discount’s name, meant to be displayable to the customer.
    /// </summary>
    public string? DiscountName { get; set { field = value; MarkAssigned(); } }

    /// <summary>
    /// The discount’s description. Use this field to optionally store a long form explanation of the product being sold for your own rendering purposes.
    /// </summary>
    public string? DiscountDescription { get; set { field = value; MarkAssigned(); } }

    /// <summary>
    /// <c>Line</c> when the discount is already in the <c>discountAmount</c> of the lines it applies to, <c>Subtotal</c> when it comes off the sum of the lines and leaves them as they are.
    /// </summary>
    /// <remarks>One of the <see cref="DiscountLevel"/> values.</remarks>
    public string? Level { get; set { field = value; MarkAssigned(); } }

    /// <summary>
    /// Who prices the discount again when the order changes. <c>Creator</c> is a discount you declared, which a confirmation with <c>lines</c> sends back with what it is worth on the order as delivered, when you declared it with a <c>promotion.externalId</c>. <c>Coupon</c> is a Voucherly coupon, which Voucherly prices again. <c>LoyaltySystem</c> is a promotion of the merchant's loyalty system or POS, which that system prices again.
    /// </summary>
    /// <remarks>One of the <see cref="DiscountOrigin"/> values.</remarks>
    public string? Origin { get; set { field = value; MarkAssigned(); } }

    /// <summary>
    /// In cents, what the discount is worth. A discount of <c>level</c> <c>Subtotal</c> comes off the sum of the lines; one of <c>level</c> <c>Line</c> is already in their <c>discountAmount</c> and is not taken off again.
    /// </summary>
    public int Amount { get; set { field = value; MarkAssigned(); } }

    /// <summary>
    /// In cents, what the discount is worth on what a confirmation with <c>lines</c> delivered, as <c>confirmedFinalAmount</c> is for a line. <c>null</c> while it is worth its <c>amount</c>, before such a confirmation or when the confirmation leaves it whole. A discount you added at confirmation has <c>amount</c> <c>0</c> and is worth this. The lines confirmed, less the <c>confirmedAmount</c> of the discounts of <c>level</c> <c>Subtotal</c>, make the <c>confirmedAmount</c> of the Payment.
    /// </summary>
    public int? ConfirmedAmount { get; set { field = value; MarkAssigned(); } }

    /// <summary>
    /// Primary external reference for the discount, used by Voucherly to reconcile it across systems and to correctly compute reporting.
    /// </summary>
    public string? ExternalId1 { get; set { field = value; MarkAssigned(); } }

    /// <summary>
    /// Secondary external reference for the discount, used by Voucherly to reconcile it across systems and to correctly compute reporting.
    /// </summary>
    public string? ExternalId2 { get; set { field = value; MarkAssigned(); } }

    /// <summary>
    /// The code of the Voucherly coupon that produced this discount, as passed in the <c>couponCode</c> of a discount of the request.
    /// </summary>
    public string? CouponCode { get; set { field = value; MarkAssigned(); } }

    /// <summary>
    /// The code the customer entered to get this discount, outside Voucherly. Either the code of a discount you declared, as passed in the <c>promotion.code</c> of a discount of the request, or the code of a promotion priced by the merchant's POS, such as one entered at the table, which Voucherly passes back to the POS. Voucherly does not validate it.
    /// </summary>
    public string? ExternalCouponCode { get; set { field = value; MarkAssigned(); } }

    /// <summary>
    /// The loyalty points spent to obtain this discount.
    /// </summary>
    public int Points { get; set { field = value; MarkAssigned(); } }
}
