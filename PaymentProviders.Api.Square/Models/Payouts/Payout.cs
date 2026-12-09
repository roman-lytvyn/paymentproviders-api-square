using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>An accounting of the amount owed the seller and record of the actual transfer to their external bank account or to the Square balance.</summary>
public class Payout
{
    /// <summary>A unique ID for the payout.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>Indicates the payout status. See PayoutStatus for possible values</summary>
    /// <seealso cref="PayoutStatus"/>
    [JsonProperty("status")]
    public string? Status { get; set; }

    /// <summary>The ID of the location associated with the payout.</summary>
    [JsonProperty("location_id")]
    public string? LocationId { get; set; }

    /// <summary>The timestamp of when the payout was created and submitted for deposit to the seller's banking destination, in RFC 3339 format.</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>The timestamp of when the payout was last updated, in RFC 3339 format.</summary>
    [JsonProperty("updated_at")]
    public string? UpdatedAt { get; set; }

    /// <summary>The amount of money involved in the payout. A positive amount indicates a deposit, and a negative amount indicates a withdrawal. This amount is never zero.</summary>
    [JsonProperty("amount_money")]
    public Money? AmountMoney { get; set; }

    /// <summary>Information about the banking destination (such as a bank account, Square checking account, or debit card) against which the payout was made.</summary>
    [JsonProperty("destination")]
    public Destination? Destination { get; set; }

    /// <summary>The version number, which is incremented each time an update is made to this payout record. The version number helps developers receive event notifications or feeds out of order.</summary>
    [JsonProperty("version")]
    public long? Version { get; set; }

    /// <summary>Indicates the payout type. See PayoutType for possible values</summary>
    /// <seealso cref="PayoutType"/>
    [JsonProperty("type")]
    public string? Type { get; set; }

    /// <summary>A list of transfer fees and any taxes on the fees assessed by Square for this payout.</summary>
    [JsonProperty("payout_fee")]
    public List<PayoutFee>? PayoutFee { get; set; }

    /// <summary>The calendar date, in ISO 8601 format (YYYY-MM-DD), when the payout is due to arrive in the seller’s banking destination.</summary>
    [JsonProperty("arrival_date")]
    public string? ArrivalDate { get; set; }

    /// <summary>A unique ID for each <c>Payout</c> object that might also appear on the seller’s bank statement. You can use this ID to automate the process of reconciling each payout with the corresponding line item on the bank statement.</summary>
    [JsonProperty("end_to_end_id")]
    public string? EndToEndId { get; set; }
}
