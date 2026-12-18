namespace Voucherly.Sdk.Models;

/// <summary>
/// Response object containing a list of available PaymentGateways.
/// </summary>
public class PaymentGatewayList : VoucherlyObject
{
    /// <summary>
    /// The ID of the PaymentGatewayConfiguration the list comes from, in the form <c>pgc_01kg2gestgepdbmsn7hs6bsrwp</c>, resolved as on Payment creation. Pass it as <c>paymentGatewayConfigurationId</c> when creating the Payment to keep it on these PaymentGateways even if the Merchant changes the configuration of the Store in between.
    /// </summary>
    public string? PaymentGatewayConfigurationId { get; set { field = value; MarkAssigned(); } }

    /// <summary>
    /// The ID of the Store the configuration was resolved for, found by <c>storeId</c>, <c>storeExternalId1</c> or <c>storeExternalId2</c>. <c>null</c> when none of them was given, or when no Store has that <c>storeExternalId1</c> or <c>storeExternalId2</c> and Payment creation would make a new one.
    /// </summary>
    public string? StoreId { get; set { field = value; MarkAssigned(); } }

    /// <summary>
    /// The invoice a new Payment of the Merchant would offer, so your checkout can show its invoice fields before the Payment exists. It depends on the Merchant and the environment only, not on the configuration or the Store.
    /// </summary>
    public PaymentGatewayListInvoice? Invoice { get; set { field = value; MarkAssigned(); } }

    /// <summary>
    /// An array of PaymentGateway objects representing all available PaymentGateways.
    /// </summary>
    public List<PaymentGateway>? Items { get; set { field = value; MarkAssigned(); } }
}
