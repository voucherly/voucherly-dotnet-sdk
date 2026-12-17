namespace Voucherly.Sdk.Models;

/// <summary>
/// A postal address.
/// </summary>
public class PaymentAddress : VoucherlyObject
{
    /// <summary>
    /// The street and the street number.
    /// </summary>
    public string? Line1 { get; set { field = value; MarkAssigned(); } }

    /// <summary>
    /// Apartment, floor, building or any other detail of the address.
    /// </summary>
    public string? Line2 { get; set { field = value; MarkAssigned(); } }

    public string? PostalCode { get; set { field = value; MarkAssigned(); } }

    public string? City { get; set { field = value; MarkAssigned(); } }

    /// <summary>
    /// The code of the subdivision without the country prefix, such as <c>MI</c> for Milano.
    /// </summary>
    public string? Province { get; set { field = value; MarkAssigned(); } }

    /// <summary>
    /// The ISO 3166-1 alpha-2 code of the country, such as <c>IT</c>.
    /// </summary>
    public string? Country { get; set { field = value; MarkAssigned(); } }
}
