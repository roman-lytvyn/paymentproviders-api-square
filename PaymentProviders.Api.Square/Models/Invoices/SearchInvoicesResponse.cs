using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Describes a <c>SearchInvoices</c> response.</summary>
public class SearchInvoicesResponse
{
    /// <summary>The list of invoices returned by the search.</summary>
    [JsonProperty("invoices")]
    public List<Invoice>? Invoices { get; set; }

    /// <summary>When a response is truncated, it includes a cursor that you can use in a subsequent request to fetch the next set of invoices. If empty, this is the final response. For more information, see Pagination.</summary>
    [JsonProperty("cursor")]
    public string? Cursor { get; set; }

    /// <summary>Information about errors encountered during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }
}
