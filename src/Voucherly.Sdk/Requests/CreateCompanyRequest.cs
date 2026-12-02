namespace Voucherly.Sdk.Requests;

/// <summary>
/// Request body for creating a Company, or for updating the one with the same <c>referenceId</c>.
/// </summary>
public class CreateCompanyRequest : VoucherlyObject
{
    /// <summary>
    /// A unique 6-character code that can be used to join or reference this Company. Another Company with the same code answers 409. Without it a new Company gets a generated code, and an existing one keeps its own.
    /// </summary>
    public string JoinCode { get; set { field = value; MarkAssigned(); } } = null!;

    /// <summary>
    /// Company name. It renames the Company with the same <c>referenceId</c> when it differs.
    /// </summary>
    public string Name { get; set { field = value; MarkAssigned(); } } = null!;

    /// <summary>
    /// The ID of the Company in your own system. When a Company already has it, that Company is updated instead of creating another one.
    /// </summary>
    public string? ReferenceId { get; set { field = value; MarkAssigned(); } }

    /// <summary>
    /// The fields of the Company, with the limits of the Customer. On the Company with the same <c>referenceId</c> it is the whole set, and a key left out is removed. Two keys that differ only in case are one key, and answer 400.
    /// </summary>
    public Dictionary<string, string>? Metadata { get; set { field = value; MarkAssigned(); } }
}
