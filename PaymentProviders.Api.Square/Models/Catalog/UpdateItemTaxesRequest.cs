using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

public class UpdateItemTaxesRequest
{
    /// <summary>IDs for the CatalogItems associated with the CatalogTax objects being updated. No more than 1,000 IDs may be provided.</summary>
    [JsonProperty("item_ids")]
    public List<string>? ItemIds { get; set; }

    /// <summary>IDs of the CatalogTax objects to enable. At least one of <c>taxes_to_enable</c> or <c>taxes_to_disable</c> must be specified.</summary>
    [JsonProperty("taxes_to_enable")]
    public List<string>? TaxesToEnable { get; set; }

    /// <summary>IDs of the CatalogTax objects to disable. At least one of <c>taxes_to_enable</c> or <c>taxes_to_disable</c> must be specified.</summary>
    [JsonProperty("taxes_to_disable")]
    public List<string>? TaxesToDisable { get; set; }
}
