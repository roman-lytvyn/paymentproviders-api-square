using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Controls how a modifier list is applied to a specific item. This object allows for item-specific customization of modifier list behavior and provides the ability to override global modifier list settings.</summary>
public class CatalogItemModifierListInfo
{
    /// <summary>The ID of the <c>CatalogModifierList</c> controlled by this <c>CatalogModifierListInfo</c>.</summary>
    [JsonProperty("modifier_list_id")]
    public string? ModifierListId { get; set; }

    /// <summary>A set of <c>CatalogModifierOverride</c> objects that override default modifier settings for this item.</summary>
    [JsonProperty("modifier_overrides")]
    public List<CatalogModifierOverride>? ModifierOverrides { get; set; }

    /// <summary>The minimum number of modifiers that must be selected from this modifier list. Values: - 0: No selection is required. - -1: Default value, the attribute was not set by the client. When <c>max_selected_modifiers</c> is also -1, use the minimum and maximum selection values set on the <c>CatalogItemModifierList</c>. - &amp;gt;0: The required minimum modifier selections. This can be larger than the total <c>CatalogModifiers</c> when <c>allow_quantities</c> is enabled. - &amp;lt; -1: Invalid. Treated as no selection required.</summary>
    [JsonProperty("min_selected_modifiers")]
    public long? MinSelectedModifiers { get; set; }

    /// <summary>The maximum number of modifiers that can be selected. Values: - 0: No maximum limit. - -1: Default value, the attribute was not set by the client. When <c>min_selected_modifiers</c> is also -1, use the minimum and maximum selection values set on the <c>CatalogItemModifierList</c>. - &amp;gt;0: The maximum total modifier selections. This can be larger than the total <c>CatalogModifiers</c> when <c>allow_quantities</c> is enabled. - &amp;lt; -1: Invalid. Treated as no maximum limit.</summary>
    [JsonProperty("max_selected_modifiers")]
    public long? MaxSelectedModifiers { get; set; }

    /// <summary>If <c>true</c>, enable this <c>CatalogModifierList</c>. The default value is <c>true</c>.</summary>
    [JsonProperty("enabled")]
    public bool? Enabled { get; set; }

    /// <summary>The position of this <c>CatalogItemModifierListInfo</c> object within the <c>modifier_list_info</c> list applied to a <c>CatalogItem</c> instance.</summary>
    [JsonProperty("ordinal")]
    public long? Ordinal { get; set; }

    /// <summary>Controls whether multiple quantities of the same modifier can be selected for this item. - <c>YES</c> means that every modifier in the <c>CatalogModifierList</c> can have multiple quantities selected for this item. - <c>NO</c> means that each modifier in the <c>CatalogModifierList</c> can be selected only once for this item. - <c>NOT_SET</c> means that the <c>allow_quantities</c> setting on the <c>CatalogModifierList</c> is obeyed. See CatalogModifierToggleOverrideType for possible values</summary>
    /// <seealso cref="CatalogModifierToggleOverrideType"/>
    [JsonProperty("allow_quantities")]
    public string? AllowQuantities { get; set; }

    /// <summary>Controls whether conversational mode is enabled for modifiers on this item. - <c>YES</c> means conversational mode is enabled for every modifier in the <c>CatalogModifierList</c>. - <c>NO</c> means that conversational mode is not enabled for any modifier in the <c>CatalogModifierList</c>. - <c>NOT_SET</c> means that conversational mode is not enabled for any modifier in the <c>CatalogModifierList</c>. See CatalogModifierToggleOverrideType for possible values</summary>
    /// <seealso cref="CatalogModifierToggleOverrideType"/>
    [JsonProperty("is_conversational")]
    public string? IsConversational { get; set; }

    /// <summary>Controls whether all modifiers for this item are hidden from customer receipts. - <c>YES</c> means that all modifiers in the <c>CatalogModifierList</c> are hidden from customer receipts for this item. - <c>NO</c> means that all modifiers in the <c>CatalogModifierList</c> are visible on customer receipts for this item. - <c>NOT_SET</c> means that the <c>hidden_from_customer</c> setting on the <c>CatalogModifierList</c> is obeyed. See CatalogModifierToggleOverrideType for possible values</summary>
    /// <seealso cref="CatalogModifierToggleOverrideType"/>
    [JsonProperty("hidden_from_customer_override")]
    public string? HiddenFromCustomerOverride { get; set; }
}
