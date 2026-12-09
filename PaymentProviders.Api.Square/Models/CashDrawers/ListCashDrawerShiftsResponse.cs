using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

public class ListCashDrawerShiftsResponse
{
    /// <summary>Opaque cursor for fetching the next page of results. Cursor is not present in the last page of results.</summary>
    [JsonProperty("cursor")]
    public string? Cursor { get; set; }

    /// <summary>Any errors that occurred during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }

    /// <summary>A collection of CashDrawerShiftSummary objects for shifts that match the query.</summary>
    [JsonProperty("cash_drawer_shifts")]
    public List<CashDrawerShiftSummary>? CashDrawerShifts { get; set; }
}
