using System.Collections.Generic;
using PaymentProviders.Api.Square.Transport;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Optional query parameters of <c>OrderCustomAttributes.RetrieveAsync</c>.</summary>
public class OrderCustomAttributesRetrieveOptions
{
    /// <summary>To enable optimistic concurrency control, include this optional field and specify the current version of the custom attribute.</summary>
    public long? Version { get; set; }

    /// <summary>Indicates whether to return the custom attribute definition in the <c>definition</c> field of each custom attribute. Set this parameter to <c>true</c> to get the name and description of each custom attribute, information about the data type, or other definition details. The default value is <c>false</c>.</summary>
    public bool? WithDefinition { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        SquareQuery.From(null)
            .Add("version", Version)
            .Add("with_definition", WithDefinition)
            .Values;
}
