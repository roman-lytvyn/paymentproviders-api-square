namespace PaymentProviders.Api.Square.Models;

/// <summary>Defines the visibility of a custom attribute to applications other than their creating application.</summary>
public static class CatalogCustomAttributeDefinitionAppVisibility
{
    public const string AppVisibilityHidden = "APP_VISIBILITY_HIDDEN";

    public const string AppVisibilityReadOnly = "APP_VISIBILITY_READ_ONLY";

    public const string AppVisibilityReadWriteValues = "APP_VISIBILITY_READ_WRITE_VALUES";
}
