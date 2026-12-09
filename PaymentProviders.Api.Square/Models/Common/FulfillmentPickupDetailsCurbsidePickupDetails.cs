using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Specific details for curbside pickup.</summary>
public class FulfillmentPickupDetailsCurbsidePickupDetails
{
    /// <summary>Specific details for curbside pickup, such as parking number and vehicle model.</summary>
    [JsonProperty("curbside_details")]
    public string? CurbsideDetails { get; set; }

    /// <summary>The timestamp indicating when the buyer arrived and is waiting for pickup. The timestamp must be in RFC 3339 format (for example, "2016-09-04T23:59:33.123Z").</summary>
    [JsonProperty("buyer_arrived_at")]
    public string? BuyerArrivedAt { get; set; }
}
