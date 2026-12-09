using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Information about the destination against which the payout was made.</summary>
public class Destination
{
    /// <summary>Type of the destination such as a bank account or debit card. See DestinationType for possible values</summary>
    /// <seealso cref="DestinationType"/>
    [JsonProperty("type")]
    public string? Type { get; set; }

    /// <summary>Square issued unique ID (also known as the instrument ID) associated with this destination.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }
}
