using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>The summary of a closed cash drawer shift. This model contains only the money counted to start a cash drawer shift, counted at the end of the shift, and the amount that should be in the drawer at shift end based on summing all cash drawer shift events.</summary>
public class CashDrawerShiftSummary
{
    /// <summary>The shift unique ID.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>The shift current state. See CashDrawerShiftState for possible values</summary>
    /// <seealso cref="CashDrawerShiftState"/>
    [JsonProperty("state")]
    public string? State { get; set; }

    /// <summary>The shift start time in ISO 8601 format.</summary>
    [JsonProperty("opened_at")]
    public string? OpenedAt { get; set; }

    /// <summary>The shift end time in ISO 8601 format.</summary>
    [JsonProperty("ended_at")]
    public string? EndedAt { get; set; }

    /// <summary>The shift close time in ISO 8601 format.</summary>
    [JsonProperty("closed_at")]
    public string? ClosedAt { get; set; }

    /// <summary>An employee free-text description of a cash drawer shift.</summary>
    [JsonProperty("description")]
    public string? Description { get; set; }

    /// <summary>The amount of money in the cash drawer at the start of the shift. This must be a positive amount.</summary>
    [JsonProperty("opened_cash_money")]
    public Money? OpenedCashMoney { get; set; }

    /// <summary>The amount of money that should be in the cash drawer at the end of the shift, based on the cash drawer events on the shift. The amount is correct if all shift employees accurately recorded their cash drawer shift events. Unrecorded events and events with the wrong amount result in an incorrect expected_cash_money amount that can be negative.</summary>
    [JsonProperty("expected_cash_money")]
    public Money? ExpectedCashMoney { get; set; }

    /// <summary>The amount of money found in the cash drawer at the end of the shift by an auditing employee. The amount must be greater than or equal to zero.</summary>
    [JsonProperty("closed_cash_money")]
    public Money? ClosedCashMoney { get; set; }

    /// <summary>The shift start time in RFC 3339 format.</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>The shift updated at time in RFC 3339 format.</summary>
    [JsonProperty("updated_at")]
    public string? UpdatedAt { get; set; }

    /// <summary>The ID of the location the cash drawer shift belongs to.</summary>
    [JsonProperty("location_id")]
    public string? LocationId { get; set; }
}
