using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents an output from a call to SearchVendors.</summary>
public class SearchVendorsResponse
{
    /// <summary>Errors encountered when the request fails.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }

    /// <summary>The Vendor objects matching the specified search filter.</summary>
    [JsonProperty("vendors")]
    public List<Vendor>? Vendors { get; set; }

    /// <summary>The pagination cursor to be used in a subsequent request. If unset, this is the final response. See the Pagination guide for more information.</summary>
    [JsonProperty("cursor")]
    public string? Cursor { get; set; }
}
