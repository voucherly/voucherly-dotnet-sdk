namespace Voucherly.Sdk.Enums;

/// <summary>
/// What in the billing details keeps the requested invoice from being issued, or <c>null</c> when nothing does. Until it is fixed, the payment page shows the reason and the customer cannot pay.
/// </summary>
public static class InvoiceProblem
{
    public const string NameRequired = "nameRequired";

    public const string AddressRequired = "addressRequired";

    public const string TaxIdRequired = "taxIdRequired";

    public const string VatNumberInvalid = "vatNumberInvalid";

    public const string TaxCodeInvalid = "taxCodeInvalid";

    public const string SdiInvalid = "sdiInvalid";

    public const string PecInvalid = "pecInvalid";

    public const string EmailInvalid = "emailInvalid";

    public const string EmailRequired = "emailRequired";

    public const string NameTooLong = "nameTooLong";

    public const string AddressTooLong = "addressTooLong";

    public const string PostalCodeInvalid = "postalCodeInvalid";

    public const string ProvinceInvalid = "provinceInvalid";
}
