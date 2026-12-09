namespace PaymentProviders.Api.Square.Models;

/// <summary>Whether to the tax amount should be additional to or included in the CatalogItem price.</summary>
public static class TaxInclusionType
{
    public const string Additive = "ADDITIVE";

    public const string Inclusive = "INCLUSIVE";
}
