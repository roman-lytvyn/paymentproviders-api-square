using System.Collections.Generic;
using PaymentProviders.Api.Square.Transport;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Optional query parameters of <c>TransferOrder.DeleteAsync</c>.</summary>
public class TransferOrderDeleteOptions
{
    /// <summary>Version for optimistic concurrency</summary>
    public long? Version { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        SquareQuery.From(null)
            .Add("version", Version)
            .Values;
}
