using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

public class ListDeviceCodesResponse
{
    /// <summary>Any errors that occurred during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }

    /// <summary>The queried DeviceCode.</summary>
    [JsonProperty("device_codes")]
    public List<DeviceCode>? DeviceCodes { get; set; }

    /// <summary>A pagination cursor to retrieve the next set of results for your original query to the endpoint. This value is present only if the request succeeded and additional results are available. See Paginating results for more information.</summary>
    [JsonProperty("cursor")]
    public string? Cursor { get; set; }
}
