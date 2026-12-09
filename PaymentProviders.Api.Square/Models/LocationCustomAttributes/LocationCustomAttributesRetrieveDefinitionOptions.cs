using System.Collections.Generic;
using PaymentProviders.Api.Square.Transport;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Optional query parameters of <c>LocationCustomAttributes.RetrieveDefinitionAsync</c>.</summary>
public class LocationCustomAttributesRetrieveDefinitionOptions
{
    /// <summary>The current version of the custom attribute definition, which is used for strongly consistent reads to guarantee that you receive the most up-to-date data. When included in the request, Square returns the specified version or a higher version if one exists. If the specified version is higher than the current version, Square returns a <c>BAD_REQUEST</c> error.</summary>
    public long? Version { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        SquareQuery.From(null)
            .Add("version", Version)
            .Values;
}
