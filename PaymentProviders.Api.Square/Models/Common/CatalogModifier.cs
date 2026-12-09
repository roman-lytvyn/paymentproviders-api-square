using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>A modifier that can be applied to items at the time of sale. For example, a cheese modifier for a burger, or a flavor modifier for a serving of ice cream.</summary>
public class CatalogModifier
{
    /// <summary>The modifier name. This is a searchable attribute for use in applicable query filters, and its value length is of Unicode code points.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>The modifier price.</summary>
    [JsonProperty("price_money")]
    public Money? PriceMoney { get; set; }

    /// <summary>When <c>true</c>, this modifier is selected by default when displaying the modifier list. This setting can be overridden at the item level using <c>CatalogModifierListInfo.modifier_overrides</c>.</summary>
    [JsonProperty("on_by_default")]
    public bool? OnByDefault { get; set; }

    /// <summary>Determines where this <c>CatalogModifier</c> appears in the <c>CatalogModifierList</c>.</summary>
    [JsonProperty("ordinal")]
    public long? Ordinal { get; set; }

    /// <summary>The ID of the <c>CatalogModifierList</c> associated with this modifier.</summary>
    [JsonProperty("modifier_list_id")]
    public string? ModifierListId { get; set; }

    /// <summary>Location-specific price overrides.</summary>
    [JsonProperty("location_overrides")]
    public List<ModifierLocationOverrides>? LocationOverrides { get; set; }

    /// <summary>(Optional) Name that the restaurant wants to display to their kitchen workers instead of the customer-facing name. e.g., customer name might be "Double Baconize" and the kitchen name is "Add 2x bacon"</summary>
    [JsonProperty("kitchen_name")]
    public string? KitchenName { get; set; }

    /// <summary>The ID of the image associated with this <c>CatalogModifier</c> instance. Currently this image is not displayed by Square, but is free to be displayed in 3rd party applications.</summary>
    [JsonProperty("image_id")]
    public string? ImageId { get; set; }

    /// <summary>When <c>true</c>, this modifier is hidden from online ordering channels. This setting can be overridden at the item level using <c>CatalogModifierListInfo.modifier_overrides</c>.</summary>
    [JsonProperty("hidden_online")]
    public bool? HiddenOnline { get; set; }

    /// <summary>Child <c>CatalogModifierList</c>s that this <c>CatalogModifier</c> nests for multi-step choices. When a customer or staff member selects this modifier, the relevant follow-up modifier list appears. For example, selecting "Hummus" reveals a secondary "Choose Hummus Flavor" set, and selecting a flavor could reveal a third-level portion size set. Each entry references a child modifier list. Each modifier can nest up to 15 child modifier lists, and supports up to 3 levels of nesting depth. The order in <c>child_modifier_list_ids</c> determines display order during checkout.</summary>
    [JsonProperty("child_modifier_list_ids")]
    public List<string>? ChildModifierListIds { get; set; }

    /// <summary>The text color for this modifier on Kitchen Display System (KDS) tickets. Kitchen staff use the color to identify important modifiers quickly. See CatalogModifierColor for possible values</summary>
    /// <seealso cref="CatalogModifierColor"/>
    [JsonProperty("kitchen_color")]
    public string? KitchenColor { get; set; }
}
