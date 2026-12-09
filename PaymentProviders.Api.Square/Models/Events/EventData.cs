using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

public class EventData
{
    /// <summary>The name of the affected object’s type.</summary>
    [JsonProperty("type")]
    public string? Type { get; set; }

    /// <summary>The ID of the affected object.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>This is true if the affected object has been deleted; otherwise, it's absent.</summary>
    [JsonProperty("deleted")]
    public bool? Deleted { get; set; }

    /// <summary>An object containing fields and values relevant to the event. It is absent if the affected object has been deleted.</summary>
    [JsonProperty("object")]
    public Dictionary<string, dynamic>? Object { get; set; }
}
