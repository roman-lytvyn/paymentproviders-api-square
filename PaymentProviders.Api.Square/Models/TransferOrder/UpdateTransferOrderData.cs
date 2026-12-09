using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Data model for updating a transfer order. All fields are optional.</summary>
public class UpdateTransferOrderData
{
    /// <summary>The source Location that will send the items. Must be an active location in your Square account with sufficient inventory of the requested items.</summary>
    [JsonProperty("source_location_id")]
    public string? SourceLocationId { get; set; }

    /// <summary>The destination Location that will receive the items. Must be an active location in your Square account.</summary>
    [JsonProperty("destination_location_id")]
    public string? DestinationLocationId { get; set; }

    /// <summary>Expected transfer date in RFC 3339 format (e.g. "2023-10-01T12:00:00Z").</summary>
    [JsonProperty("expected_at")]
    public string? ExpectedAt { get; set; }

    /// <summary>Optional notes about the transfer</summary>
    [JsonProperty("notes")]
    public string? Notes { get; set; }

    /// <summary>Shipment tracking number</summary>
    [JsonProperty("tracking_number")]
    public string? TrackingNumber { get; set; }

    /// <summary>List of items being transferred</summary>
    [JsonProperty("line_items")]
    public List<UpdateTransferOrderLineData>? LineItems { get; set; }
}
