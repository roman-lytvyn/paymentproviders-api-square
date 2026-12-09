namespace PaymentProviders.Api.Square.Models;

/// <summary>Indicates whether the price of a CatalogItemVariation should be entered manually at the time of sale.</summary>
public static class CatalogPricingType
{
    public const string FixedPricing = "FIXED_PRICING";

    public const string VariablePricing = "VARIABLE_PRICING";
}
