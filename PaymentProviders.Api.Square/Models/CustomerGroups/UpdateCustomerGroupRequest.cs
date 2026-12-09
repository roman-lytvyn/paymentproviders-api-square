using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Defines the body parameters that can be included in a request to the UpdateCustomerGroup endpoint.</summary>
public class UpdateCustomerGroupRequest
{
    /// <summary>The <c>CustomerGroup</c> object including all the updates you want to make.</summary>
    [JsonProperty("group")]
    public CustomerGroup? Group { get; set; }
}
