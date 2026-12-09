using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

public class CatalogInfoResponseLimits
{
    /// <summary>The maximum number of objects that may appear within a single batch in a <c>/v2/catalog/batch-upsert</c> request.</summary>
    [JsonProperty("batch_upsert_max_objects_per_batch")]
    public long? BatchUpsertMaxObjectsPerBatch { get; set; }

    /// <summary>The maximum number of objects that may appear across all batches in a <c>/v2/catalog/batch-upsert</c> request.</summary>
    [JsonProperty("batch_upsert_max_total_objects")]
    public long? BatchUpsertMaxTotalObjects { get; set; }

    /// <summary>The maximum number of object IDs that may appear in a <c>/v2/catalog/batch-retrieve</c> request.</summary>
    [JsonProperty("batch_retrieve_max_object_ids")]
    public long? BatchRetrieveMaxObjectIds { get; set; }

    /// <summary>The maximum number of results that may be returned in a page of a <c>/v2/catalog/search</c> response.</summary>
    [JsonProperty("search_max_page_limit")]
    public long? SearchMaxPageLimit { get; set; }

    /// <summary>The maximum number of object IDs that may be included in a single <c>/v2/catalog/batch-delete</c> request.</summary>
    [JsonProperty("batch_delete_max_object_ids")]
    public long? BatchDeleteMaxObjectIds { get; set; }

    /// <summary>The maximum number of item IDs that may be included in a single <c>/v2/catalog/update-item-taxes</c> request.</summary>
    [JsonProperty("update_item_taxes_max_item_ids")]
    public long? UpdateItemTaxesMaxItemIds { get; set; }

    /// <summary>The maximum number of tax IDs to be enabled that may be included in a single <c>/v2/catalog/update-item-taxes</c> request.</summary>
    [JsonProperty("update_item_taxes_max_taxes_to_enable")]
    public long? UpdateItemTaxesMaxTaxesToEnable { get; set; }

    /// <summary>The maximum number of tax IDs to be disabled that may be included in a single <c>/v2/catalog/update-item-taxes</c> request.</summary>
    [JsonProperty("update_item_taxes_max_taxes_to_disable")]
    public long? UpdateItemTaxesMaxTaxesToDisable { get; set; }

    /// <summary>The maximum number of item IDs that may be included in a single <c>/v2/catalog/update-item-modifier-lists</c> request.</summary>
    [JsonProperty("update_item_modifier_lists_max_item_ids")]
    public long? UpdateItemModifierListsMaxItemIds { get; set; }

    /// <summary>The maximum number of modifier list IDs to be enabled that may be included in a single <c>/v2/catalog/update-item-modifier-lists</c> request.</summary>
    [JsonProperty("update_item_modifier_lists_max_modifier_lists_to_enable")]
    public long? UpdateItemModifierListsMaxModifierListsToEnable { get; set; }

    /// <summary>The maximum number of modifier list IDs to be disabled that may be included in a single <c>/v2/catalog/update-item-modifier-lists</c> request.</summary>
    [JsonProperty("update_item_modifier_lists_max_modifier_lists_to_disable")]
    public long? UpdateItemModifierListsMaxModifierListsToDisable { get; set; }
}
