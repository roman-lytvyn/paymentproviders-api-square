using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

public class BatchChangeInventoryRequest
{
    /// <summary>A client-supplied, universally unique identifier (UUID) for the request. See Idempotency in the API Development 101 section for more information.</summary>
    [JsonProperty("idempotency_key")]
    public string? IdempotencyKey { get; set; }

    /// <summary>The set of physical counts and inventory adjustments to be made. Changes are applied based on the client-supplied timestamp and may be sent out of order.</summary>
    [JsonProperty("changes")]
    public List<InventoryChange>? Changes { get; set; }

    /// <summary>Indicates whether the current physical count should be ignored if the quantity is unchanged since the last physical count. Default: <c>true</c>.</summary>
    [JsonProperty("ignore_unchanged_counts")]
    public bool? IgnoreUnchangedCounts { get; set; }
}
