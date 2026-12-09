using System.Collections.Generic;
using PaymentProviders.Api.Square.Transport;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Optional query parameters of <c>MerchantCustomAttributes.RetrieveAsync</c>.</summary>
public class MerchantCustomAttributesRetrieveOptions
{
    /// <summary>Indicates whether to return the custom attribute definition in the <c>definition</c> field of the custom attribute. Set this parameter to <c>true</c> to get the name and description of the custom attribute, information about the data type, or other definition details. The default value is <c>false</c>.</summary>
    public bool? WithDefinition { get; set; }

    /// <summary>The current version of the custom attribute, which is used for strongly consistent reads to guarantee that you receive the most up-to-date data. When included in the request, Square returns the specified version or a higher version if one exists. If the specified version is higher than the current version, Square returns a <c>BAD_REQUEST</c> error.</summary>
    public long? Version { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        SquareQuery.From(null)
            .Add("with_definition", WithDefinition)
            .Add("version", Version)
            .Values;
}
