using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>A container for a list of modifiers, or a text-based modifier. For text-based modifiers, this represents text configuration for an item. (For example, custom text to print on a t-shirt). For non text-based modifiers, this represents a list of modifiers that can be applied to items at the time of sale. (For example, a list of condiments for a hot dog, or a list of ice cream flavors). Each element of the modifier list is a <c>CatalogObject</c> instance of the <c>MODIFIER</c> type.</summary>
public class CatalogModifierList
{
    /// <summary>The name of the <c>CatalogModifierList</c> instance. This is a searchable attribute for use in applicable query filters, and its value length is of Unicode code points.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>The position of this <c>CatalogModifierList</c> within a list of <c>CatalogModifierList</c> instances.</summary>
    [JsonProperty("ordinal")]
    public long? Ordinal { get; set; }

    /// <summary>__Deprecated__: Indicates whether a single (<c>SINGLE</c>) modifier or multiple (<c>MULTIPLE</c>) modifiers can be selected. Use <c>min_selected_modifiers</c> and <c>max_selected_modifiers</c> instead. See CatalogModifierListSelectionType for possible values</summary>
    /// <seealso cref="CatalogModifierListSelectionType"/>
    [JsonProperty("selection_type")]
    public string? SelectionType { get; set; }

    /// <summary>A non-empty list of <c>CatalogModifier</c> objects to be included in the <c>CatalogModifierList</c>, for non text-based modifiers when the <c>modifier_type</c> attribute is <c>LIST</c>. Each element of this list is a <c>CatalogObject</c> instance of the <c>MODIFIER</c> type, containing the following attributes:</summary>
    [JsonProperty("modifiers")]
    public List<CatalogObject>? Modifiers { get; set; }

    /// <summary>The IDs of images associated with this <c>CatalogModifierList</c> instance. Currently these images are not displayed on Square products, but may be displayed in 3rd-party applications.</summary>
    [JsonProperty("image_ids")]
    public List<string>? ImageIds { get; set; }

    /// <summary>When <c>true</c>, allows multiple quantities of the same modifier to be selected.</summary>
    [JsonProperty("allow_quantities")]
    public bool? AllowQuantities { get; set; }

    /// <summary>True if modifiers belonging to this list can be used conversationally.</summary>
    [JsonProperty("is_conversational")]
    public bool? IsConversational { get; set; }

    /// <summary>The type of the modifier. When this <c>modifier_type</c> value is <c>TEXT</c>, the <c>CatalogModifierList</c> represents a text-based modifier. When this <c>modifier_type</c> value is <c>LIST</c>, the <c>CatalogModifierList</c> contains a list of <c>CatalogModifier</c> objects. See CatalogModifierListModifierType for possible values</summary>
    /// <seealso cref="CatalogModifierListModifierType"/>
    [JsonProperty("modifier_type")]
    public string? ModifierType { get; set; }

    /// <summary>The maximum length, in Unicode points, of the text string of the text-based modifier as represented by this <c>CatalogModifierList</c> object with the <c>modifier_type</c> set to <c>TEXT</c>.</summary>
    [JsonProperty("max_length")]
    public long? MaxLength { get; set; }

    /// <summary>Whether the text string must be a non-empty string (<c>true</c>) or not (<c>false</c>) for a text-based modifier as represented by this <c>CatalogModifierList</c> object with the <c>modifier_type</c> set to <c>TEXT</c>.</summary>
    [JsonProperty("text_required")]
    public bool? TextRequired { get; set; }

    /// <summary>A note for internal use by the business. For example, for a text-based modifier applied to a T-shirt item, if the buyer-supplied text of "Hello, Kitty!" is to be printed on the T-shirt, this <c>internal_name</c> attribute can be "Use italic face" as an instruction for the business to follow. For non text-based modifiers, this <c>internal_name</c> attribute can be used to include SKUs, internal codes, or supplemental descriptions for internal use.</summary>
    [JsonProperty("internal_name")]
    public string? InternalName { get; set; }

    /// <summary>The minimum number of modifiers that must be selected from this list. The value can be overridden with <c>CatalogItemModifierListInfo</c>. Values: - 0: No selection is required. - -1: Default value, the attribute was not set by the client. Treated as no selection required. - &amp;gt;0: The required minimum modifier selections. This can be larger than the total <c>CatalogModifiers</c> when <c>allow_quantities</c> is enabled. - &amp;lt; -1: Invalid. Treated as no selection required.</summary>
    [JsonProperty("min_selected_modifiers")]
    public long? MinSelectedModifiers { get; set; }

    /// <summary>The maximum number of modifiers that must be selected from this list. The value can be overridden with <c>CatalogItemModifierListInfo</c>. Values: - 0: No maximum limit. - -1: Default value, the attribute was not set by the client. Treated as no maximum limit. - &amp;gt;0: The maximum total modifier selections. This can be larger than the total <c>CatalogModifiers</c> when <c>allow_quantities</c> is enabled. - &amp;lt; -1: Invalid. Treated as no maximum limit.</summary>
    [JsonProperty("max_selected_modifiers")]
    public long? MaxSelectedModifiers { get; set; }

    /// <summary>If <c>true</c>, modifiers from this list are hidden from customer receipts. The default value is <c>false</c>. This setting can be overridden with <c>CatalogItemModifierListInfo.hidden_from_customer_override</c>.</summary>
    [JsonProperty("hidden_from_customer")]
    public bool? HiddenFromCustomer { get; set; }
}
