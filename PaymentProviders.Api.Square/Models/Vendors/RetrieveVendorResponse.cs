using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents an output from a call to RetrieveVendor.</summary>
public class RetrieveVendorResponse
{
    /// <summary>Errors encountered when the request fails.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }

    /// <summary>The successfully retrieved Vendor object.</summary>
    [JsonProperty("vendor")]
    public Vendor? Vendor { get; set; }
}
