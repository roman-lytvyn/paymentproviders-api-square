using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents an output from a call to UpdateVendor.</summary>
public class UpdateVendorResponse
{
    /// <summary>Errors occurred when the request fails.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }

    /// <summary>The Vendor that has been updated.</summary>
    [JsonProperty("vendor")]
    public Vendor? Vendor { get; set; }
}
