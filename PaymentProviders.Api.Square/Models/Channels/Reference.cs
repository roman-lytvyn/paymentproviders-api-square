using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

public class Reference
{
    /// <summary>The type of entity a channel is associated with. See Type for possible values</summary>
    /// <seealso cref="ReferenceType"/>
    [JsonProperty("type")]
    public string? Type { get; set; }

    /// <summary>The id of the entity a channel is associated with.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }
}
