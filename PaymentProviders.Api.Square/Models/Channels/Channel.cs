using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

public class Channel
{
    /// <summary>The channel's unique ID.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>The unique ID of the merchant this channel belongs to.</summary>
    [JsonProperty("merchant_id")]
    public string? MerchantId { get; set; }

    /// <summary>The name of the channel.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>The version number which is incremented each time an update is made to the channel.</summary>
    [JsonProperty("version")]
    public long? Version { get; set; }

    /// <summary>Represents an entity the channel is associated with.</summary>
    [JsonProperty("reference")]
    public Reference? Reference { get; set; }

    /// <summary>Status of the channel. See Status for possible values</summary>
    /// <seealso cref="ChannelStatus"/>
    [JsonProperty("status")]
    public string? Status { get; set; }

    /// <summary>The timestamp for when the channel was created, in RFC 3339 format (for example, "2016-09-04T23:59:33.123Z"). For more information, see Working with Dates.</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>The timestamp for when the channel was last updated, in RFC 3339 format (for example, "2016-09-04T23:59:33.123Z"). For more information, see Working with Dates.</summary>
    [JsonProperty("updated_at")]
    public string? UpdatedAt { get; set; }
}
