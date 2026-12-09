using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

public class CatalogInfoResponse
{
    /// <summary>Any errors that occurred during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }

    /// <summary>Limits that apply to this API.</summary>
    [JsonProperty("limits")]
    public CatalogInfoResponseLimits? Limits { get; set; }

    /// <summary>Names and abbreviations for standard units.</summary>
    [JsonProperty("standard_unit_description_group")]
    public StandardUnitDescriptionGroup? StandardUnitDescriptionGroup { get; set; }
}
