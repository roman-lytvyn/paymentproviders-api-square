using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>A tip being returned.</summary>
public class OrderReturnTip
{
    /// <summary>A unique ID that identifies the tip only within this order.</summary>
    [JsonProperty("uid")]
    public string? Uid { get; set; }

    /// <summary>The amount of tip being returned --</summary>
    [JsonProperty("applied_money")]
    public Money? AppliedMoney { get; set; }

    /// <summary>The tender <c>uid</c> from the order that contains the original application of this tip.</summary>
    [JsonProperty("source_tender_uid")]
    public string? SourceTenderUid { get; set; }

    /// <summary>The tender <c>id</c> from the order that contains the original application of this tip.</summary>
    [JsonProperty("source_tender_id")]
    public string? SourceTenderId { get; set; }
}
