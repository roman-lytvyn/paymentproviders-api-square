using System.Collections.Generic;
using PaymentProviders.Api.Square.Transport;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Optional query parameters of <c>OrderCustomAttributes.RetrieveDefinitionAsync</c>.</summary>
public class OrderCustomAttributesRetrieveDefinitionOptions
{
    /// <summary>To enable optimistic concurrency control, include this optional field and specify the current version of the custom attribute.</summary>
    public long? Version { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        SquareQuery.From(null)
            .Add("version", Version)
            .Values;
}
