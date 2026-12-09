using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Defines the parameters that can be included in the body of a request to the RegisterDomain endpoint.</summary>
public class RegisterDomainRequest
{
    /// <summary>A domain name as described in RFC-1034 that will be registered with ApplePay.</summary>
    [JsonProperty("domain_name")]
    public string? DomainName { get; set; }
}
