using System.Collections.Generic;
using PaymentProviders.Api.Square.Transport;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Optional query parameters of <c>Cards.ListAsync</c>.</summary>
public class CardsListOptions
{
    /// <summary>A pagination cursor returned by a previous call to this endpoint. Provide this to retrieve the next set of results for your original query. See Pagination for more information.</summary>
    public string? Cursor { get; set; }

    /// <summary>Limit results to cards associated with the customer supplied. By default, all cards owned by the merchant are returned.</summary>
    public string? CustomerId { get; set; }

    /// <summary>Includes disabled cards. By default, all enabled cards owned by the merchant are returned.</summary>
    public bool? IncludeDisabled { get; set; }

    /// <summary>Limit results to cards associated with the reference_id supplied.</summary>
    public string? ReferenceId { get; set; }

    /// <summary>Sorts the returned list by when the card was created with the specified order. This field defaults to ASC.</summary>
    /// <seealso cref="SortOrder"/>
    public string? SortOrder { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        SquareQuery.From(null)
            .Add("cursor", Cursor)
            .Add("customer_id", CustomerId)
            .Add("include_disabled", IncludeDisabled)
            .Add("reference_id", ReferenceId)
            .Add("sort_order", SortOrder)
            .Values;
}
