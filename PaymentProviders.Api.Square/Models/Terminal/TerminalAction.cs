using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents an action processed by the Square Terminal.</summary>
public class TerminalAction
{
    /// <summary>A unique ID for this <c>TerminalAction</c>.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>The unique Id of the device intended for this <c>TerminalAction</c>. The Id can be retrieved from /v2/devices api.</summary>
    [JsonProperty("device_id")]
    public string? DeviceId { get; set; }

    /// <summary>The duration as an RFC 3339 duration, after which the action will be automatically canceled. TerminalActions that are <c>PENDING</c> will be automatically <c>CANCELED</c> and have a cancellation reason of <c>TIMED_OUT</c> Default: 5 minutes from creation Maximum: 5 minutes</summary>
    [JsonProperty("deadline_duration")]
    public string? DeadlineDuration { get; set; }

    /// <summary>The status of the <c>TerminalAction</c>. Options: <c>PENDING</c>, <c>IN_PROGRESS</c>, <c>CANCEL_REQUESTED</c>, <c>CANCELED</c>, <c>COMPLETED</c></summary>
    [JsonProperty("status")]
    public string? Status { get; set; }

    /// <summary>The reason why <c>TerminalAction</c> is canceled. Present if the status is <c>CANCELED</c>. See ActionCancelReason for possible values</summary>
    /// <seealso cref="ActionCancelReason"/>
    [JsonProperty("cancel_reason")]
    public string? CancelReason { get; set; }

    /// <summary>The time when the <c>TerminalAction</c> was created as an RFC 3339 timestamp.</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>The time when the <c>TerminalAction</c> was last updated as an RFC 3339 timestamp.</summary>
    [JsonProperty("updated_at")]
    public string? UpdatedAt { get; set; }

    /// <summary>The ID of the application that created the action.</summary>
    [JsonProperty("app_id")]
    public string? AppId { get; set; }

    /// <summary>The location id the action is attached to, if a link can be made.</summary>
    [JsonProperty("location_id")]
    public string? LocationId { get; set; }

    /// <summary>Represents the type of the action. See ActionType for possible values</summary>
    /// <seealso cref="TerminalActionActionType"/>
    [JsonProperty("type")]
    public string? Type { get; set; }

    /// <summary>Describes configuration for the QR code action. Requires <c>QR_CODE</c> type.</summary>
    [JsonProperty("qr_code_options")]
    public QrCodeOptions? QrCodeOptions { get; set; }

    /// <summary>Describes configuration for the save-card action. Requires <c>SAVE_CARD</c> type.</summary>
    [JsonProperty("save_card_options")]
    public SaveCardOptions? SaveCardOptions { get; set; }

    /// <summary>Describes configuration for the signature capture action. Requires <c>SIGNATURE</c> type.</summary>
    [JsonProperty("signature_options")]
    public SignatureOptions? SignatureOptions { get; set; }

    /// <summary>Describes configuration for the confirmation action. Requires <c>CONFIRMATION</c> type.</summary>
    [JsonProperty("confirmation_options")]
    public ConfirmationOptions? ConfirmationOptions { get; set; }

    /// <summary>Describes configuration for the receipt action. Requires <c>RECEIPT</c> type.</summary>
    [JsonProperty("receipt_options")]
    public ReceiptOptions? ReceiptOptions { get; set; }

    /// <summary>Describes configuration for the data collection action. Requires <c>DATA_COLLECTION</c> type.</summary>
    [JsonProperty("data_collection_options")]
    public DataCollectionOptions? DataCollectionOptions { get; set; }

    /// <summary>Describes configuration for the select action. Requires <c>SELECT</c> type.</summary>
    [JsonProperty("select_options")]
    public SelectOptions? SelectOptions { get; set; }

    /// <summary>Details about the Terminal that received the action request (such as battery level, operating system version, and network connection settings). Only available for <c>PING</c> action type.</summary>
    [JsonProperty("device_metadata")]
    public DeviceMetadata? DeviceMetadata { get; set; }

    /// <summary>Indicates the action will be linked to another action and requires a waiting dialog to be displayed instead of returning to the idle screen on completion of the action. Only supported on SIGNATURE, CONFIRMATION, DATA_COLLECTION, and SELECT types.</summary>
    [JsonProperty("await_next_action")]
    public bool? AwaitNextAction { get; set; }

    /// <summary>The timeout duration of the waiting dialog as an RFC 3339 duration, after which the waiting dialog will no longer be displayed and the Terminal will return to the idle screen. Default: 5 minutes from when the waiting dialog is displayed Maximum: 5 minutes</summary>
    [JsonProperty("await_next_action_duration")]
    public string? AwaitNextActionDuration { get; set; }
}
