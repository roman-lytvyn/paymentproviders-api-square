using System.Collections.Generic;
using PaymentProviders.Api.Square.Transport;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Optional query parameters of <c>BankAccounts.ListAsync</c>.</summary>
public class BankAccountsListOptions
{
    /// <summary>The pagination cursor returned by a previous call to this endpoint. Use it in the next <c>ListBankAccounts</c> request to retrieve the next set of results. See the Pagination guide for more information.</summary>
    public string? Cursor { get; set; }

    /// <summary>Upper limit on the number of bank accounts to return in the response. Currently, 1000 is the largest supported limit. You can specify a limit of up to 1000 bank accounts. This is also the default limit.</summary>
    public long? Limit { get; set; }

    /// <summary>Location ID. You can specify this optional filter to retrieve only the linked bank accounts belonging to a specific location.</summary>
    public string? LocationId { get; set; }

    /// <summary>Customer ID. You can specify this optional filter to retrieve only the linked bank accounts belonging to a specific customer.</summary>
    public string? CustomerId { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        SquareQuery.From(null)
            .Add("cursor", Cursor)
            .Add("limit", Limit)
            .Add("location_id", LocationId)
            .Add("customer_id", CustomerId)
            .Values;
}
