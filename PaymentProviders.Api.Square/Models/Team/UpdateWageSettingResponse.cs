using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents a response from an update request containing the updated <c>WageSetting</c> object or error messages.</summary>
public class UpdateWageSettingResponse
{
    /// <summary>The successfully updated <c>WageSetting</c> object.</summary>
    [JsonProperty("wage_setting")]
    public WageSetting? WageSetting { get; set; }

    /// <summary>The errors that occurred during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }
}
