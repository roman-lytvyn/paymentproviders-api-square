namespace PaymentProviders.Api.Square.Models;

/// <summary>Specifies which timestamp to use to sort <c>SearchOrder</c> results.</summary>
public static class SearchOrdersSortField
{
    public const string CreatedAt = "CREATED_AT";

    public const string UpdatedAt = "UPDATED_AT";

    public const string ClosedAt = "CLOSED_AT";
}
