using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Data for creating a new transfer order to move CatalogItemVariations between Locations. Used with the CreateTransferOrder endpoint.</summary>
public class CreateTransferOrderData
{
    /// <summary>The source Location that will send the items. Must be an active location in your Square account with sufficient inventory of the requested items.</summary>
    [JsonProperty("source_location_id")]
    public string? SourceLocationId { get; set; }

    /// <summary>The destination Location that will receive the items. Must be an active location in your Square account</summary>
    [JsonProperty("destination_location_id")]
    public string? DestinationLocationId { get; set; }

    /// <summary>Expected transfer date in RFC 3339 format (e.g. "2023-10-01T12:00:00Z").</summary>
    [JsonProperty("expected_at")]
    public string? ExpectedAt { get; set; }

    /// <summary>Optional notes about the transfer</summary>
    [JsonProperty("notes")]
    public string? Notes { get; set; }

    /// <summary>Optional shipment tracking number</summary>
    [JsonProperty("tracking_number")]
    public string? TrackingNumber { get; set; }

    /// <summary>ID of the TeamMember creating this transfer order. Used for tracking and auditing purposes.</summary>
    [JsonProperty("created_by_team_member_id")]
    public string? CreatedByTeamMemberId { get; set; }

    /// <summary>List of CatalogItemVariations to transfer, including quantities</summary>
    [JsonProperty("line_items")]
    public List<CreateTransferOrderLineData>? LineItems { get; set; }
}
