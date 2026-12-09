using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

public class CashDrawerShiftEvent
{
    /// <summary>The unique ID of the event.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>The type of cash drawer shift event. See CashDrawerEventType for possible values</summary>
    /// <seealso cref="CashDrawerEventType"/>
    [JsonProperty("event_type")]
    public string? EventType { get; set; }

    /// <summary>The amount of money that was added to or removed from the cash drawer in the event. The amount can be positive (for added money) or zero (for other tender type payments). The addition or removal of money can be determined by by the event type.</summary>
    [JsonProperty("event_money")]
    public Money? EventMoney { get; set; }

    /// <summary>The event time in RFC 3339 format.</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>An optional description of the event, entered by the employee that created the event.</summary>
    [JsonProperty("description")]
    public string? Description { get; set; }

    /// <summary>The ID of the team member that created the event.</summary>
    [JsonProperty("team_member_id")]
    public string? TeamMemberId { get; set; }
}
