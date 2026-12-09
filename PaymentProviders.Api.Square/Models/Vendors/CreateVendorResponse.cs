using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents an output from a call to CreateVendor.</summary>
public class CreateVendorResponse
{
    /// <summary>Errors encountered when the request fails.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }

    /// <summary>The successfully created Vendor object.</summary>
    [JsonProperty("vendor")]
    public Vendor? Vendor { get; set; }
}
