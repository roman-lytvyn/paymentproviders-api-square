using System.Collections.Generic;
using PaymentProviders.Api.Square.Transport;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Optional query parameters of <c>Subscriptions.RetrieveAsync</c>.</summary>
public class SubscriptionsRetrieveOptions
{
    /// <summary>A query parameter to specify related information to be included in the response. The supported query parameter values are: - <c>actions</c>: to include scheduled actions on the targeted subscription.</summary>
    public string? Include { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        SquareQuery.From(null)
            .Add("include", Include)
            .Values;
}
