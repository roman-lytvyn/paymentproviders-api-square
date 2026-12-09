using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents an input to a call to BulkCreateVendors.</summary>
public class BulkCreateVendorsRequest
{
    /// <summary>Specifies a set of new Vendor objects as represented by a collection of idempotency-key/<c>Vendor</c>-object pairs.</summary>
    [JsonProperty("vendors")]
    public Dictionary<string, Vendor>? Vendors { get; set; }
}
