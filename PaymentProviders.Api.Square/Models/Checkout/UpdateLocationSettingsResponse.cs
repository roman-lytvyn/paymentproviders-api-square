using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

public class UpdateLocationSettingsResponse
{
    /// <summary>Any errors that occurred when updating the location settings.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }

    /// <summary>The updated location settings.</summary>
    [JsonProperty("location_settings")]
    public CheckoutLocationSettings? LocationSettings { get; set; }
}
