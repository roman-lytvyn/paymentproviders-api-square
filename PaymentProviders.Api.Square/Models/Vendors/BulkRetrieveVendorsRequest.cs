using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents an input to a call to BulkRetrieveVendors.</summary>
public class BulkRetrieveVendorsRequest
{
    /// <summary>IDs of the Vendor objects to retrieve.</summary>
    [JsonProperty("vendor_ids")]
    public List<string>? VendorIds { get; set; }
}
