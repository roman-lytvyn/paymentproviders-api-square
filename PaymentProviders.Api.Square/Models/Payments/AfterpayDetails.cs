using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Additional details about Afterpay payments.</summary>
public class AfterpayDetails
{
    /// <summary>Email address on the buyer's Afterpay account.</summary>
    [JsonProperty("email_address")]
    public string? EmailAddress { get; set; }
}
