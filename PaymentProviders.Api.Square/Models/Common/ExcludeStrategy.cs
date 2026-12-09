namespace PaymentProviders.Api.Square.Models;

/// <summary>Indicates which products matched by a CatalogPricingRule will be excluded if the pricing rule uses an exclude set.</summary>
public static class ExcludeStrategy
{
    public const string LeastExpensive = "LEAST_EXPENSIVE";

    public const string MostExpensive = "MOST_EXPENSIVE";

    public const string MostExpensiveLowestValue = "MOST_EXPENSIVE_LOWEST_VALUE";
}
