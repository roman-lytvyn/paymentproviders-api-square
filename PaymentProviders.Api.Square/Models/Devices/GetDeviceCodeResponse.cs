using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

public class GetDeviceCodeResponse
{
    /// <summary>Any errors that occurred during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }

    /// <summary>The queried DeviceCode.</summary>
    [JsonProperty("device_code")]
    public DeviceCode? DeviceCode { get; set; }
}
