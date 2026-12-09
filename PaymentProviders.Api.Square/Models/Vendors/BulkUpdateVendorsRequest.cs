using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents an input to a call to BulkUpdateVendors.</summary>
public class BulkUpdateVendorsRequest
{
    /// <summary>A set of UpdateVendorRequest objects encapsulating to-be-updated Vendor objects. The set is represented by a collection of <c>Vendor</c>-ID/<c>UpdateVendorRequest</c>-object pairs.</summary>
    [JsonProperty("vendors")]
    public Dictionary<string, UpdateVendorRequest>? Vendors { get; set; }
}
