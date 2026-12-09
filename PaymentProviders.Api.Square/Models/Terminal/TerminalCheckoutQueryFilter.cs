using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

public class TerminalCheckoutQueryFilter
{
    /// <summary>The <c>TerminalCheckout</c> objects associated with a specific device. If no device is specified, then all <c>TerminalCheckout</c> objects for the merchant are displayed.</summary>
    [JsonProperty("device_id")]
    public string? DeviceId { get; set; }

    /// <summary>The time range for the beginning of the reporting period, which is inclusive. Default value: The current time minus one day. Note that <c>TerminalCheckout</c>s are available for 30 days after creation.</summary>
    [JsonProperty("created_at")]
    public TimeRange? CreatedAt { get; set; }

    /// <summary>Filtered results with the desired status of the <c>TerminalCheckout</c>. Options: <c>PENDING</c>, <c>IN_PROGRESS</c>, <c>CANCEL_REQUESTED</c>, <c>CANCELED</c>, <c>COMPLETED</c></summary>
    [JsonProperty("status")]
    public string? Status { get; set; }
}
