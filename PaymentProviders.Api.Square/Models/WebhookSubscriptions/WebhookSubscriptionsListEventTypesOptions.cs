using System.Collections.Generic;
using PaymentProviders.Api.Square.Transport;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Optional query parameters of <c>WebhookSubscriptions.ListEventTypesAsync</c>.</summary>
public class WebhookSubscriptionsListEventTypesOptions
{
    /// <summary>The API version for which to list event types. Setting this field overrides the default version used by the application.</summary>
    public string? ApiVersion { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        SquareQuery.From(null)
            .Add("api_version", ApiVersion)
            .Values;
}
