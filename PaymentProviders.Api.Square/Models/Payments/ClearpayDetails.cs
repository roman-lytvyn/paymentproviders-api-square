using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Additional details about Clearpay payments.</summary>
public class ClearpayDetails
{
    /// <summary>Email address on the buyer's Clearpay account.</summary>
    [JsonProperty("email_address")]
    public string? EmailAddress { get; set; }
}
