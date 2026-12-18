namespace Voucherly.Sdk.Enums;

/// <summary>
/// <c>required</c> when every Payment gets an invoice, so the billing details must make one before the customer can pay. <c>onRequest</c> when the customer chooses: send a <c>taxCode</c> or a <c>vatNumber</c> in the billing details to ask for it. <c>unavailable</c> when the Merchant issues no invoice at checkout, so your checkout shows no invoice fields.
/// </summary>
public static class InvoiceAvailability
{
    public const string Required = "required";

    public const string OnRequest = "onRequest";

    public const string Unavailable = "unavailable";
}
