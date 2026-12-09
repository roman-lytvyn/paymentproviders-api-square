namespace PaymentProviders.Api.Square.Models;

/// <summary>Indicates whether customers should be included in, or excluded from, the result set when they match the filtering criteria.</summary>
public static class CustomerInclusionExclusion
{
    public const string Include = "INCLUDE";

    public const string Exclude = "EXCLUDE";
}
