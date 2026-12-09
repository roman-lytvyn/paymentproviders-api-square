using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

public class BatchChangeInventoryResponse
{
    /// <summary>Any errors that occurred during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }

    /// <summary>The current counts for all objects referenced in the request.</summary>
    [JsonProperty("counts")]
    public List<InventoryCount>? Counts { get; set; }

    /// <summary>Changes created for the request.</summary>
    [JsonProperty("changes")]
    public List<InventoryChange>? Changes { get; set; }
}
