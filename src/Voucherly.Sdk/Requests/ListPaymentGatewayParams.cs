using Voucherly.Sdk.Enums;

namespace Voucherly.Sdk.Requests;

public sealed class ListPaymentGatewayParams : RequestParams
{
    /// <summary>
    /// The ID of an active Store of yours, in the form <c>sto_01jkqh8ksaeszr3kme0vcq0hbz</c>. Pass the same <c>storeId</c> you will send when creating the Payment: the list then shows the PaymentGateways of the configuration that Payment will use. The configuration is resolved as on Payment creation: <c>paymentGatewayConfigurationId</c> when given, then the default configuration of the API key used for the request, then the configuration of the Store, then the Merchant default configuration.
    /// </summary>
    public string? StoreId { get; set; }

    /// <summary>
    /// The <c>store.externalId1</c> you will send when creating the Payment, for when you identify the Store by your own identifier and do not know its <c>storeId</c>. The Store is looked up as on Payment creation, among your Stores only: by <c>storeExternalId1</c> first, then by <c>storeExternalId2</c> when <c>storeExternalId1</c> is missing or matches no Store. When none matches, nothing is created: the list shows the PaymentGateways a Payment would get with the new Store that its creation makes, which has no configuration of its own, so the default configuration of the API key or the Merchant default configuration applies. When <c>storeId</c> is also given, <c>storeId</c> wins, as on Payment creation.
    /// </summary>
    public string? StoreExternalId1 { get; set; }

    /// <summary>
    /// The <c>store.externalId2</c> you will send when creating the Payment. It is looked up as on Payment creation, when <c>storeExternalId1</c> is missing or matches no Store.
    /// </summary>
    public string? StoreExternalId2 { get; set; }

    /// <summary>
    /// Returns the PaymentGateways of one specific configuration of yours, in the form <c>pgc_01kg2gestgepdbmsn7hs6bsrwp</c>. It must be active, and it wins over the default configuration of the API key and over the one of the Store. When omitted, the configuration is resolved as on Payment creation: the default configuration of the API key used for the request, then the one of the Store given by <c>storeId</c>, <c>storeExternalId1</c> or <c>storeExternalId2</c>, then the Merchant default configuration.
    /// </summary>
    public string? PaymentGatewayConfigurationId { get; set; }

    /// <summary>
    /// Specifies whether to return all payment gateways or only those that are enabled. If true, returns all payment gateways regardless of their enabled status. If false or omitted, returns only enabled payment gateways.
    /// </summary>
    public bool? All { get; set; }

    /// <summary>
    /// An array of nested objects to include in the response.
    /// </summary>
    /// <remarks>Each item is one of the <see cref="PaymentGatewayInclude"/> values.</remarks>
    public IReadOnlyList<string>? Include { get; set; }
}
