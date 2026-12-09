namespace PaymentProviders.Api.Square.Models;

/// <summary>Related resources of requested <c>CatalogObject</c>s to include as part of the response.</summary>
public static class IncludeType
{
    public const string IncludeNestedModifiers = "INCLUDE_NESTED_MODIFIERS";

    public const string IncludeAncestorModifiers = "INCLUDE_ANCESTOR_MODIFIERS";
}
