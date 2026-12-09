using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

public class CreateCatalogImageRequest
{
    /// <summary>A unique string that identifies this CreateCatalogImage request. Keys can be any valid string but must be unique for every CreateCatalogImage request. See Idempotency keys for more information.</summary>
    [JsonProperty("idempotency_key")]
    public string? IdempotencyKey { get; set; }

    /// <summary>Unique ID of the <c>CatalogObject</c> to attach this <c>CatalogImage</c> object to. Leave this field empty to create unattached images, for example if you are building an integration where an image can be attached to catalog items at a later time.</summary>
    [JsonProperty("object_id")]
    public string? ObjectId { get; set; }

    /// <summary>The new <c>CatalogObject</c> of the <c>IMAGE</c> type, namely, a <c>CatalogImage</c> object, to encapsulate the specified image file.</summary>
    [JsonProperty("image")]
    public CatalogObject? Image { get; set; }

    /// <summary>If this is set to <c>true</c>, the image created will be the primary, or first image of the object referenced by <c>object_id</c>. If the <c>CatalogObject</c> already has a primary <c>CatalogImage</c>, setting this field to <c>true</c> will replace the primary image. If this is set to <c>false</c> and you use the Square API version 2021-12-15 or later, the image id will be appended to the list of <c>image_ids</c> on the object. With Square API version 2021-12-15 or later, the default value is <c>false</c>. Otherwise, the effective default value is <c>true</c>.</summary>
    [JsonProperty("is_primary")]
    public bool? IsPrimary { get; set; }
}
