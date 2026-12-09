using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>A mapping between a temporary client-supplied ID and a permanent server-generated ID. When calling UpsertCatalogObject or BatchUpsertCatalogObjects to create a CatalogObject instance, you can supply a temporary ID for the to-be-created object, especially when the object is to be referenced elsewhere in the same request body. This temporary ID can be any string unique within the call, but must be prefixed by "#". After the request is submitted and the object created, a permanent server-generated ID is assigned to the new object. The permanent ID is unique across the Square catalog.</summary>
public class CatalogIdMapping
{
    /// <summary>The client-supplied temporary <c>#</c>-prefixed ID for a new <c>CatalogObject</c>.</summary>
    [JsonProperty("client_object_id")]
    public string? ClientObjectId { get; set; }

    /// <summary>The permanent ID for the CatalogObject created by the server.</summary>
    [JsonProperty("object_id")]
    public string? ObjectId { get; set; }
}
