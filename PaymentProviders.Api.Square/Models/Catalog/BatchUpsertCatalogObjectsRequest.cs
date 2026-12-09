using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

public class BatchUpsertCatalogObjectsRequest
{
    /// <summary>A value you specify that uniquely identifies this request among all your requests. A common way to create a valid idempotency key is to use a Universally unique identifier (UUID). If you're unsure whether a particular request was successful, you can reattempt it with the same idempotency key without worrying about creating duplicate objects. See Idempotency for more information.</summary>
    [JsonProperty("idempotency_key")]
    public string? IdempotencyKey { get; set; }

    /// <summary>A batch of CatalogObjects to be inserted/updated atomically. The objects within a batch will be inserted in an all-or-nothing fashion, i.e., if an error occurs attempting to insert or update an object within a batch, the entire batch will be rejected. However, an error in one batch will not affect other batches within the same request. For each object, its <c>updated_at</c> field is ignored and replaced with a current timestamp, and its <c>is_deleted</c> field must not be set to <c>true</c>. To modify an existing object, supply its ID. To create a new object, use an ID starting with <c>#</c>. These IDs may be used to create relationships between an object and attributes of other objects that reference it. For example, you can create a CatalogItem with ID <c>#ABC</c> and a CatalogItemVariation with its <c>item_id</c> attribute set to <c>#ABC</c> in order to associate the CatalogItemVariation with its parent CatalogItem. Any <c>#</c>-prefixed IDs are valid only within a single atomic batch, and will be replaced by server-generated IDs. Each batch may contain up to 1,000 objects. The total number of objects across all batches for a single request may not exceed 10,000. If either of these limits is violated, an error will be returned and no objects will be inserted or updated.</summary>
    [JsonProperty("batches")]
    public List<CatalogObjectBatch>? Batches { get; set; }
}
