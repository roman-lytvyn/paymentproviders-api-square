using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

public class CreateDeviceCodeResponse
{
    /// <summary>Any errors that occurred during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }

    /// <summary>The created DeviceCode object containing the device code string.</summary>
    [JsonProperty("device_code")]
    public DeviceCode? DeviceCode { get; set; }
}
