using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>The wrapper object for the catalog entries of a given object type. Depending on the <c>type</c> attribute value, a <c>CatalogObject</c> instance assumes a type-specific data to yield the corresponding type of catalog object. For example, if <c>type=ITEM</c>, the <c>CatalogObject</c> instance must have the ITEM-specific data set on the <c>item_data</c> attribute. The resulting <c>CatalogObject</c> instance is also a <c>CatalogItem</c> instance. In general, if <c>type=</c>, the <c>CatalogObject</c> instance must have the <c></c>-specific data set on the <c>_data</c> attribute. The resulting <c>CatalogObject</c> instance is also a <c>Catalog</c> instance. For a more detailed discussion of the Catalog data model, please see the Design a Catalog guide.</summary>
public class CatalogObject
{
    /// <summary>The type of this object. Each object type has expected properties expressed in a structured format within its corresponding <c>*_data</c> field below. See CatalogObjectType for possible values</summary>
    /// <seealso cref="CatalogObjectType"/>
    [JsonProperty("type")]
    public string? Type { get; set; }

    /// <summary>An identifier to reference this object in the catalog. When a new <c>CatalogObject</c> is inserted, the client should set the id to a temporary identifier starting with a "<c>#</c>" character. Other objects being inserted or updated within the same request may use this identifier to refer to the new object. When the server receives the new object, it will supply a unique identifier that replaces the temporary identifier for all future references.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>Last modification timestamp in RFC 3339 format, e.g., <c>"2016-08-15T23:59:33.123Z"</c> would indicate the UTC time (denoted by <c>Z</c>) of August 15, 2016 at 23:59:33 and 123 milliseconds.</summary>
    [JsonProperty("updated_at")]
    public string? UpdatedAt { get; set; }

    /// <summary>The version of the object. When updating an object, the version supplied should match the version in the database. If it does not, the server attempts a three-way merge. If the client's changes and the concurrent changes don't overlap, the merge succeeds silently. A <c>VERSION_MISMATCH</c> error is only returned when both sides changed the same field to different values. Use the same API version (<c>Square-Version</c> header) for both reading and writing catalog objects. The server uses the API version on a write request to determine which missing fields the client intentionally cleared versus which fields the client simply could not see at that version. If a client reads an object at an older API version and writes it back at a newer version, fields that were introduced between those two versions will be absent from the request, and the server will interpret that absence as an intentional clear.</summary>
    [JsonProperty("version")]
    public long? Version { get; set; }

    /// <summary>If <c>true</c>, the object has been deleted from the database. Must be <c>false</c> for new objects being inserted. When deleted, the <c>updated_at</c> field will equal the deletion time.</summary>
    [JsonProperty("is_deleted")]
    public bool? IsDeleted { get; set; }

    /// <summary>A map (key-value pairs) of application-defined custom attribute values. The value of a key-value pair is a CatalogCustomAttributeValue object. The key is the <c>key</c> attribute value defined in the associated CatalogCustomAttributeDefinition object defined by the application making the request. If the <c>CatalogCustomAttributeDefinition</c> object is defined by another application, the <c>CatalogCustomAttributeDefinition</c>'s key attribute value is prefixed by the defining application ID. For example, if the <c>CatalogCustomAttributeDefinition</c> has a <c>key</c> attribute of <c>"cocoa_brand"</c> and the defining application ID is <c>"abcd1234"</c>, the key in the map is <c>"abcd1234:cocoa_brand"</c> if the application making the request is different from the application defining the custom attribute definition. Otherwise, the key used in the map is simply <c>"cocoa_brand"</c>. Application-defined custom attributes are set at a global (location-independent) level. Custom attribute values are intended to store additional information about a catalog object or associations with an entity in another system. Do not use custom attributes to store any sensitive information (personally identifiable information, card details, etc.).</summary>
    [JsonProperty("custom_attribute_values")]
    public Dictionary<string, CatalogCustomAttributeValue>? CustomAttributeValues { get; set; }

    /// <summary>The Connect v1 IDs for this object at each location where it is present, where they differ from the object's Connect V2 ID. The field will only be present for objects that have been created or modified by legacy APIs.</summary>
    [JsonProperty("catalog_v1_ids")]
    public List<CatalogV1Id>? CatalogV1Ids { get; set; }

    /// <summary>Controls whether this object is present at all locations, including future locations. Most object types have independent location control, including <c>TAX</c>, <c>DISCOUNT</c>, and <c>MODIFIER_LIST</c>. <c>ITEM</c> and <c>ITEM_VARIATION</c> have separate settings, but a variation can only be enabled at locations where its parent item is enabled. Disabling a variation everywhere is valid even when the parent item is enabled at specific locations. <c>MODIFIER</c> objects nested within a <c>MODIFIER_LIST</c> inherit location settings from their parent. Some object types, including <c>CATEGORY</c>, <c>IMAGE</c>, and <c>CUSTOM_ATTRIBUTE_DEFINITION</c>, must always be globally enabled and cannot use location-specific fields. The field operates in two modes. When true (the default), the object is available at all current and future locations except those in <c>absent_at_location_ids</c>. When false, the object is available only at locations in <c>present_at_location_ids</c>. The unused list in each mode is ignored.</summary>
    [JsonProperty("present_at_all_locations")]
    public bool? PresentAtAllLocations { get; set; }

    /// <summary>Locations where the object is present, used when <c>present_at_all_locations</c> is false. When <c>present_at_all_locations</c> is true, this field is ignored since the object is already present everywhere. Can include deactivated locations. Empty strings are rejected.</summary>
    [JsonProperty("present_at_location_ids")]
    public List<string>? PresentAtLocationIds { get; set; }

    /// <summary>Locations where the object is not present, used when <c>present_at_all_locations</c> is true. When <c>present_at_all_locations</c> is false, this field is ignored since the object is already absent everywhere except those in <c>present_at_location_ids</c>. Can include deactivated locations. Empty strings are rejected.</summary>
    [JsonProperty("absent_at_location_ids")]
    public List<string>? AbsentAtLocationIds { get; set; }

    /// <summary>Structured data for a <c>CatalogItem</c>, set for CatalogObjects of type <c>ITEM</c>.</summary>
    [JsonProperty("item_data")]
    public CatalogItem? ItemData { get; set; }

    /// <summary>Structured data for a <c>CatalogCategory</c>, set for CatalogObjects of type <c>CATEGORY</c>.</summary>
    [JsonProperty("category_data")]
    public CatalogCategory? CategoryData { get; set; }

    /// <summary>Structured data for a <c>CatalogItemVariation</c>, set for CatalogObjects of type <c>ITEM_VARIATION</c>.</summary>
    [JsonProperty("item_variation_data")]
    public CatalogItemVariation? ItemVariationData { get; set; }

    /// <summary>Structured data for a <c>CatalogTax</c>, set for CatalogObjects of type <c>TAX</c>.</summary>
    [JsonProperty("tax_data")]
    public CatalogTax? TaxData { get; set; }

    /// <summary>Structured data for a <c>CatalogDiscount</c>, set for CatalogObjects of type <c>DISCOUNT</c>.</summary>
    [JsonProperty("discount_data")]
    public CatalogDiscount? DiscountData { get; set; }

    /// <summary>Structured data for a <c>CatalogModifierList</c>, set for CatalogObjects of type <c>MODIFIER_LIST</c>.</summary>
    [JsonProperty("modifier_list_data")]
    public CatalogModifierList? ModifierListData { get; set; }

    /// <summary>Structured data for a <c>CatalogModifier</c>, set for CatalogObjects of type <c>MODIFIER</c>.</summary>
    [JsonProperty("modifier_data")]
    public CatalogModifier? ModifierData { get; set; }

    /// <summary>Structured data for a <c>CatalogTimePeriod</c>, set for CatalogObjects of type <c>TIME_PERIOD</c>.</summary>
    [JsonProperty("time_period_data")]
    public CatalogTimePeriod? TimePeriodData { get; set; }

    /// <summary>Structured data for a <c>CatalogProductSet</c>, set for CatalogObjects of type <c>PRODUCT_SET</c>.</summary>
    [JsonProperty("product_set_data")]
    public CatalogProductSet? ProductSetData { get; set; }

    /// <summary>Structured data for a <c>CatalogPricingRule</c>, set for CatalogObjects of type <c>PRICING_RULE</c>. A <c>CatalogPricingRule</c> object often works with a <c>CatalogProductSet</c> object or a <c>CatalogTimePeriod</c> object.</summary>
    [JsonProperty("pricing_rule_data")]
    public CatalogPricingRule? PricingRuleData { get; set; }

    /// <summary>Structured data for a <c>CatalogImage</c>, set for CatalogObjects of type <c>IMAGE</c>.</summary>
    [JsonProperty("image_data")]
    public CatalogImage? ImageData { get; set; }

    /// <summary>Structured data for a <c>CatalogMeasurementUnit</c>, set for CatalogObjects of type <c>MEASUREMENT_UNIT</c>.</summary>
    [JsonProperty("measurement_unit_data")]
    public CatalogMeasurementUnit? MeasurementUnitData { get; set; }

    /// <summary>Structured data for a <c>CatalogSubscriptionPlan</c>, set for CatalogObjects of type <c>SUBSCRIPTION_PLAN</c>.</summary>
    [JsonProperty("subscription_plan_data")]
    public CatalogSubscriptionPlan? SubscriptionPlanData { get; set; }

    /// <summary>Structured data for a <c>CatalogItemOption</c>, set for CatalogObjects of type <c>ITEM_OPTION</c>.</summary>
    [JsonProperty("item_option_data")]
    public CatalogItemOption? ItemOptionData { get; set; }

    /// <summary>Structured data for a <c>CatalogItemOptionValue</c>, set for CatalogObjects of type <c>ITEM_OPTION_VAL</c>.</summary>
    [JsonProperty("item_option_value_data")]
    public CatalogItemOptionValue? ItemOptionValueData { get; set; }

    /// <summary>Structured data for a <c>CatalogCustomAttributeDefinition</c>, set for CatalogObjects of type <c>CUSTOM_ATTRIBUTE_DEFINITION</c>.</summary>
    [JsonProperty("custom_attribute_definition_data")]
    public CatalogCustomAttributeDefinition? CustomAttributeDefinitionData { get; set; }

    /// <summary>Structured data for a <c>CatalogQuickAmountsSettings</c>, set for CatalogObjects of type <c>QUICK_AMOUNTS_SETTINGS</c>.</summary>
    [JsonProperty("quick_amounts_settings_data")]
    public CatalogQuickAmountsSettings? QuickAmountsSettingsData { get; set; }

    /// <summary>Structured data for a <c>CatalogSubscriptionPlanVariation</c>, set for CatalogObjects of type <c>SUBSCRIPTION_PLAN_VARIATION</c>.</summary>
    [JsonProperty("subscription_plan_variation_data")]
    public CatalogSubscriptionPlanVariation? SubscriptionPlanVariationData { get; set; }

    /// <summary>Structured data for a <c>CatalogAvailabilityPeriod</c>, set for CatalogObjects of type <c>AVAILABILITY_PERIOD</c>.</summary>
    [JsonProperty("availability_period_data")]
    public CatalogAvailabilityPeriod? AvailabilityPeriodData { get; set; }
}
