using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

public class UpdateItemModifierListsResponse
{
    /// <summary>Any errors that occurred during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }

    /// <summary>The database timestamp of this update in RFC 3339 format, e.g., <c>2016-09-04T23:59:33.123Z</c>.</summary>
    [JsonProperty("updated_at")]
    public string? UpdatedAt { get; set; }
}
