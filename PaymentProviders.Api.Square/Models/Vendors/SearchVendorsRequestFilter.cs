using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Defines supported query expressions to search for vendors by.</summary>
public class SearchVendorsRequestFilter
{
    /// <summary>The names of the Vendor objects to retrieve.</summary>
    [JsonProperty("name")]
    public List<string>? Name { get; set; }

    /// <summary>The statuses of the Vendor objects to retrieve. See VendorStatus for possible values</summary>
    /// <seealso cref="VendorStatus"/>
    [JsonProperty("status")]
    public List<string>? Status { get; set; }
}
