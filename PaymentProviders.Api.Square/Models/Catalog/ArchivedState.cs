namespace PaymentProviders.Api.Square.Models;

/// <summary>Defines the values for the <c>archived_state</c> query expression used in SearchCatalogItems to return the archived, not archived or either type of catalog items.</summary>
public static class ArchivedState
{
    public const string ArchivedStateNotArchived = "ARCHIVED_STATE_NOT_ARCHIVED";

    public const string ArchivedStateArchived = "ARCHIVED_STATE_ARCHIVED";

    public const string ArchivedStateAll = "ARCHIVED_STATE_ALL";
}
