using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Describes a <c>SearchInvoices</c> request.</summary>
public class SearchInvoicesRequest
{
    /// <summary>Describes the query criteria for searching invoices.</summary>
    [JsonProperty("query")]
    public InvoiceQuery? Query { get; set; }

    /// <summary>The maximum number of invoices to return (200 is the maximum <c>limit</c>). If not provided, the server uses a default limit of 100 invoices.</summary>
    [JsonProperty("limit")]
    public long? Limit { get; set; }

    /// <summary>A pagination cursor returned by a previous call to this endpoint. Provide this cursor to retrieve the next set of results for your original query. For more information, see Pagination.</summary>
    [JsonProperty("cursor")]
    public string? Cursor { get; set; }
}
