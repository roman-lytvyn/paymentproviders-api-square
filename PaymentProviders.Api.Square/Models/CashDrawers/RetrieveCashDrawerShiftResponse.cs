using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

public class RetrieveCashDrawerShiftResponse
{
    /// <summary>The cash drawer shift queried for.</summary>
    [JsonProperty("cash_drawer_shift")]
    public CashDrawerShift? CashDrawerShift { get; set; }

    /// <summary>Any errors that occurred during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }
}
