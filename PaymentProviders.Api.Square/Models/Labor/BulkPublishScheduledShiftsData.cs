using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents options for an individual publish request in a BulkPublishScheduledShifts operation, provided as the value in a key-value pair.</summary>
public class BulkPublishScheduledShiftsData
{
    /// <summary>The current version of the scheduled shift, used to enable optimistic concurrency control. If the provided version doesn't match the server version, the request fails. If omitted, Square executes a blind write, potentially overwriting data from another publish request.</summary>
    [JsonProperty("version")]
    public long? Version { get; set; }
}
