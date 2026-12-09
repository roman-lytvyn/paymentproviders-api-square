using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>The customer address filter. This filter is used in a CustomerCustomAttributeFilterValue filter when searching by an <c>Address</c>-type custom attribute.</summary>
public class CustomerAddressFilter
{
    /// <summary>The postal code to search for. Only an <c>exact</c> match is supported.</summary>
    [JsonProperty("postal_code")]
    public CustomerTextFilter? PostalCode { get; set; }

    /// <summary>The country code to search for. See Country for possible values</summary>
    /// <seealso cref="Country"/>
    [JsonProperty("country")]
    public string? Country { get; set; }
}
