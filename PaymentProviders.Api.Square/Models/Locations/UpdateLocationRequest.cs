using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>The request object for the UpdateLocation endpoint.</summary>
public class UpdateLocationRequest
{
    /// <summary>The <c>Location</c> object with only the fields to update.</summary>
    [JsonProperty("location")]
    public Location? Location { get; set; }
}
