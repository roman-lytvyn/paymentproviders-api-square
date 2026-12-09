using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

public class RetrieveInventoryPhysicalCountResponse
{
    /// <summary>Any errors that occurred during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }

    /// <summary>The requested InventoryPhysicalCount.</summary>
    [JsonProperty("count")]
    public InventoryPhysicalCount? Count { get; set; }
}
