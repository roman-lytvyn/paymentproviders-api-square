using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

public class TerminalRefundQueryFilter
{
    /// <summary><c>TerminalRefund</c> objects associated with a specific device. If no device is specified, then all <c>TerminalRefund</c> objects for the signed-in account are displayed.</summary>
    [JsonProperty("device_id")]
    public string? DeviceId { get; set; }

    /// <summary>The timestamp for the beginning of the reporting period, in RFC 3339 format. Inclusive. Default value: The current time minus one day. Note that <c>TerminalRefund</c>s are available for 30 days after creation.</summary>
    [JsonProperty("created_at")]
    public TimeRange? CreatedAt { get; set; }

    /// <summary>Filtered results with the desired status of the <c>TerminalRefund</c>. Options: <c>PENDING</c>, <c>IN_PROGRESS</c>, <c>CANCEL_REQUESTED</c>, <c>CANCELED</c>, or <c>COMPLETED</c>.</summary>
    [JsonProperty("status")]
    public string? Status { get; set; }
}
