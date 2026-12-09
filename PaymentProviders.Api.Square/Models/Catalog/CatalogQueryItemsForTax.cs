using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>The query filter to return the items containing the specified tax IDs.</summary>
public class CatalogQueryItemsForTax
{
    /// <summary>A set of <c>CatalogTax</c> IDs to be used to find associated <c>CatalogItem</c>s.</summary>
    [JsonProperty("tax_ids")]
    public List<string>? TaxIds { get; set; }
}
