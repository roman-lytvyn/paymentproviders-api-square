using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

public class UpsertCatalogObjectRequest
{
    /// <summary>A value you specify that uniquely identifies this request among all your requests. A common way to create a valid idempotency key is to use a Universally unique identifier (UUID). If you're unsure whether a particular request was successful, you can reattempt it with the same idempotency key without worrying about creating duplicate objects. See Idempotency for more information.</summary>
    [JsonProperty("idempotency_key")]
    public string? IdempotencyKey { get; set; }

    /// <summary>A CatalogObject to be created or updated. - For updates, the object must be active (the <c>is_deleted</c> field is not <c>true</c>). - For creates, the object ID must start with <c>#</c>. The provided ID is replaced with a server-generated ID.</summary>
    [JsonProperty("object")]
    public CatalogObject? Object { get; set; }
}
