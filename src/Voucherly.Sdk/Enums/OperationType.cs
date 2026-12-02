namespace Voucherly.Sdk.Enums;

/// <summary>
/// The kind of operation performed on a Transaction. <c>AuthorizationExpired</c> is the payment gateway releasing an authorization nobody captured in time.
/// </summary>
public static class OperationType
{
    public const string Confirm = "Confirm";

    public const string Refund = "Refund";

    public const string Cancel = "Cancel";

    public const string Reverse = "Reverse";

    public const string AuthorizationExpired = "AuthorizationExpired";
}
