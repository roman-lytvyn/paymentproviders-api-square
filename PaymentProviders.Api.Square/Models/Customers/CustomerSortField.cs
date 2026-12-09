namespace PaymentProviders.Api.Square.Models;

/// <summary>Specifies customer attributes as the sort key to customer profiles returned from a search.</summary>
public static class CustomerSortField
{
    public const string Default = "DEFAULT";

    public const string CreatedAt = "CREATED_AT";
}
