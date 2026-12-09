using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Describes a payment request reminder (automatic notification) that Square sends to the customer. You configure a reminder relative to the payment request <c>due_date</c>.</summary>
public class InvoicePaymentReminder
{
    /// <summary>A Square-assigned ID that uniquely identifies the reminder within the <c>InvoicePaymentRequest</c>.</summary>
    [JsonProperty("uid")]
    public string? Uid { get; set; }

    /// <summary>The number of days before (a negative number) or after (a positive number) the payment request <c>due_date</c> when the reminder is sent. For example, -3 indicates that the reminder should be sent 3 days before the payment request <c>due_date</c>.</summary>
    [JsonProperty("relative_scheduled_days")]
    public long? RelativeScheduledDays { get; set; }

    /// <summary>The reminder message.</summary>
    [JsonProperty("message")]
    public string? Message { get; set; }

    /// <summary>The status of the reminder. See InvoicePaymentReminderStatus for possible values</summary>
    /// <seealso cref="InvoicePaymentReminderStatus"/>
    [JsonProperty("status")]
    public string? Status { get; set; }

    /// <summary>If sent, the timestamp when the reminder was sent, in RFC 3339 format.</summary>
    [JsonProperty("sent_at")]
    public string? SentAt { get; set; }
}
