using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

public class ListDevicesResponse
{
    /// <summary>Information about errors that occurred during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }

    /// <summary>The requested list of <c>Device</c> objects.</summary>
    [JsonProperty("devices")]
    public List<Device>? Devices { get; set; }

    /// <summary>The pagination cursor to be used in a subsequent request. If empty, this is the final response. See Pagination for more information.</summary>
    [JsonProperty("cursor")]
    public string? Cursor { get; set; }
}
