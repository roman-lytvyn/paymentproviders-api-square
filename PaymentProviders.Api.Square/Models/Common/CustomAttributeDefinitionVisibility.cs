namespace PaymentProviders.Api.Square.Models;

/// <summary>The level of permission that a seller or other applications requires to view this custom attribute definition. The <c>Visibility</c> field controls who can read and write the custom attribute values and custom attribute definition.</summary>
public static class CustomAttributeDefinitionVisibility
{
    public const string VisibilityHidden = "VISIBILITY_HIDDEN";

    public const string VisibilityReadOnly = "VISIBILITY_READ_ONLY";

    public const string VisibilityReadWriteValues = "VISIBILITY_READ_WRITE_VALUES";
}
