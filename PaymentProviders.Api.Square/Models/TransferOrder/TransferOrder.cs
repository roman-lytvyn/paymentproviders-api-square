using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents a transfer order for moving CatalogItemVariations between Locations. Transfer orders track the entire lifecycle of an inventory transfer, including: - What items and quantities are being moved - Source and destination locations - Current TransferOrderStatus - Shipping information and tracking - Which TeamMember initiated the transfer This object is commonly used to: - Track CatalogItemVariation movements between Locations - Reconcile expected vs received quantities - Monitor transfer progress and shipping status - Audit inventory movement history</summary>
public class TransferOrder
{
    /// <summary>Unique system-generated identifier for this transfer order. Use this ID for: - Retrieving transfer order details - Tracking status changes via webhooks - Linking transfers in external systems</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>The source Location sending the CatalogItemVariations. This location must: - Be active in your Square organization - Have sufficient inventory for the items being transferred - Not be the same as the destination location This field is not updatable.</summary>
    [JsonProperty("source_location_id")]
    public string? SourceLocationId { get; set; }

    /// <summary>The destination Location receiving the CatalogItemVariations. This location must: - Be active in your Square organization - Not be the same as the source location This field is not updatable.</summary>
    [JsonProperty("destination_location_id")]
    public string? DestinationLocationId { get; set; }

    /// <summary>Current TransferOrderStatus indicating where the order is in its lifecycle. Status transitions follow this progression: 1. DRAFT -&gt; STARTED via StartTransferOrder 2. STARTED -&gt; PARTIALLY_RECEIVED via ReceiveTransferOrder 3. PARTIALLY_RECEIVED -&gt; COMPLETED after all items received Orders can be CANCELED from STARTED or PARTIALLY_RECEIVED status. This field is read-only and reflects the current state of the transfer order, and cannot be updated directly. Use the appropriate endpoints (e.g. StartPurchaseOrder, to change the status. See TransferOrderStatus for possible values</summary>
    /// <seealso cref="TransferOrderStatus"/>
    [JsonProperty("status")]
    public string? Status { get; set; }

    /// <summary>Timestamp when the transfer order was created, in RFC 3339 format. Used for: - Auditing transfer history - Tracking order age - Reporting and analytics</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>Timestamp when the transfer order was last updated, in RFC 3339 format. Updated when: - Order status changes - Items are received - Notes or metadata are modified</summary>
    [JsonProperty("updated_at")]
    public string? UpdatedAt { get; set; }

    /// <summary>Expected transfer completion date, in RFC 3339 format. Used for: - Planning inventory availability - Scheduling receiving staff - Monitoring transfer timeliness</summary>
    [JsonProperty("expected_at")]
    public string? ExpectedAt { get; set; }

    /// <summary>Timestamp when the transfer order was completed or canceled, in RFC 3339 format (e.g. "2023-10-01T12:00:00Z").</summary>
    [JsonProperty("completed_at")]
    public string? CompletedAt { get; set; }

    /// <summary>Optional notes about the transfer.</summary>
    [JsonProperty("notes")]
    public string? Notes { get; set; }

    /// <summary>Shipment tracking number for monitoring transfer progress.</summary>
    [JsonProperty("tracking_number")]
    public string? TrackingNumber { get; set; }

    /// <summary>ID of the TeamMember who created this transfer order. This field is not writeable by the Connect V2 API.</summary>
    [JsonProperty("created_by_team_member_id")]
    public string? CreatedByTeamMemberId { get; set; }

    /// <summary>List of CatalogItemVariations being transferred.</summary>
    [JsonProperty("line_items")]
    public List<TransferOrderLine>? LineItems { get; set; }

    /// <summary>Version for optimistic concurrency control. This is a monotonically increasing integer that changes whenever the transfer order is modified. Use this when calling UpdateTransferOrder and other endpoints to ensure you're not overwriting concurrent changes.</summary>
    [JsonProperty("version")]
    public long? Version { get; set; }
}
