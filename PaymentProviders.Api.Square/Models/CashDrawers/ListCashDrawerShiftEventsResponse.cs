using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

public class ListCashDrawerShiftEventsResponse
{
    /// <summary>Opaque cursor for fetching the next page. Cursor is not present in the last page of results.</summary>
    [JsonProperty("cursor")]
    public string? Cursor { get; set; }

    /// <summary>Any errors that occurred during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }

    /// <summary>All of the events (payments, refunds, etc.) for a cash drawer during the shift.</summary>
    [JsonProperty("cash_drawer_shift_events")]
    public List<CashDrawerShiftEvent>? CashDrawerShiftEvents { get; set; }
}
