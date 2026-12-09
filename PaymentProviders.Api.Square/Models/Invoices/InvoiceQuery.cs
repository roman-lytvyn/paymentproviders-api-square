using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Describes query criteria for searching invoices.</summary>
public class InvoiceQuery
{
    /// <summary>Query filters to apply in searching invoices. For more information, see Search for invoices.</summary>
    [JsonProperty("filter")]
    public InvoiceFilter? Filter { get; set; }

    /// <summary>Describes the sort order for the search result.</summary>
    [JsonProperty("sort")]
    public InvoiceSort? Sort { get; set; }
}
