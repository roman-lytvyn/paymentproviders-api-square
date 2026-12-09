using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

public class TerminalActionQueryFilter
{
    /// <summary><c>TerminalAction</c>s associated with a specific device. If no device is specified then all <c>TerminalAction</c>s for the merchant will be displayed.</summary>
    [JsonProperty("device_id")]
    public string? DeviceId { get; set; }

    /// <summary>Time range for the beginning of the reporting period. Inclusive. Default value: The current time minus one day. Note that <c>TerminalAction</c>s are available for 30 days after creation.</summary>
    [JsonProperty("created_at")]
    public TimeRange? CreatedAt { get; set; }

    /// <summary>Filter results with the desired status of the <c>TerminalAction</c> Options: <c>PENDING</c>, <c>IN_PROGRESS</c>, <c>CANCEL_REQUESTED</c>, <c>CANCELED</c>, <c>COMPLETED</c></summary>
    [JsonProperty("status")]
    public string? Status { get; set; }

    /// <summary>Filter results with the requested ActionType. See TerminalActionActionType for possible values</summary>
    /// <seealso cref="TerminalActionActionType"/>
    [JsonProperty("type")]
    public string? Type { get; set; }
}
