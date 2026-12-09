using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

public class RetrieveLocationSettingsResponse
{
    /// <summary>Any errors that occurred during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }

    /// <summary>The location settings.</summary>
    [JsonProperty("location_settings")]
    public CheckoutLocationSettings? LocationSettings { get; set; }
}
