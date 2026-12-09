using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents an inventory adjustment reason.</summary>
public class InventoryAdjustmentReason
{
    /// <summary>The identifier for this inventory adjustment reason.</summary>
    [JsonProperty("id")]
    public InventoryAdjustmentReasonId? Id { get; set; }

    /// <summary>The seller-facing name for a custom inventory adjustment reason. This field is empty for standard and system-generated adjustment reasons.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>Indicates whether this inventory adjustment reason increases or decreases inventory. This field is set for custom reasons and for standard seller-selectable reasons. It is empty for system-generated inventory events. See Direction for possible values</summary>
    /// <seealso cref="InventoryAdjustmentReasonDirection"/>
    [JsonProperty("direction")]
    public string? Direction { get; set; }

    /// <summary>An RFC 3339-formatted timestamp that indicates when the custom adjustment reason was created. This field is empty for standard adjustment reasons.</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>An RFC 3339-formatted timestamp that indicates when the custom adjustment reason was last updated. This field is empty for standard adjustment reasons.</summary>
    [JsonProperty("updated_at")]
    public string? UpdatedAt { get; set; }

    /// <summary>Indicates whether this custom inventory adjustment reason has been deleted. Deleted custom reasons can still be retrieved by ID, but are omitted from list responses unless deleted reasons are explicitly included. To restore a deleted custom reason, call RestoreInventoryAdjustmentReason. This field is always <c>false</c> for standard and system-generated adjustment reasons.</summary>
    [JsonProperty("is_deleted")]
    public bool? IsDeleted { get; set; }
}
