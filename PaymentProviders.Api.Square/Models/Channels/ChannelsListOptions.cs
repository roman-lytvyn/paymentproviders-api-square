using System.Collections.Generic;
using PaymentProviders.Api.Square.Transport;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Optional query parameters of <c>Channels.ListAsync</c>.</summary>
public class ChannelsListOptions
{
    /// <summary>Type of reference associated to channel</summary>
    /// <seealso cref="ReferenceType"/>
    public string? ReferenceType { get; set; }

    /// <summary>id of reference associated to channel</summary>
    public string? ReferenceId { get; set; }

    /// <summary>Status of channel</summary>
    /// <seealso cref="ChannelStatus"/>
    public string? Status { get; set; }

    /// <summary>Cursor to fetch the next result</summary>
    public string? Cursor { get; set; }

    /// <summary>Maximum number of results to return. When not provided the returned results will be cap at 100 channels.</summary>
    public long? Limit { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        SquareQuery.From(null)
            .Add("reference_type", ReferenceType)
            .Add("reference_id", ReferenceId)
            .Add("status", Status)
            .Add("cursor", Cursor)
            .Add("limit", Limit)
            .Values;
}
