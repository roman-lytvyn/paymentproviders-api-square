using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Options to control how to override the default behavior of the specified modifier.</summary>
public class CatalogModifierOverride
{
    /// <summary>The ID of the <c>CatalogModifier</c> whose default behavior is being overridden.</summary>
    [JsonProperty("modifier_id")]
    public string? ModifierId { get; set; }

    /// <summary>__Deprecated__: Use <c>on_by_default_override</c> instead.</summary>
    [JsonProperty("on_by_default")]
    public bool? OnByDefault { get; set; }

    /// <summary>If <c>YES</c>, this setting overrides the <c>hidden_online</c> setting on the <c>CatalogModifier</c> object, and the modifier is always hidden from online sales channels. If <c>NO</c>, the modifier is not hidden. It is always visible in online sales channels for this catalog item. <c>NOT_SET</c> means the <c>hidden_online</c> setting on the <c>CatalogModifier</c> object is obeyed. See CatalogModifierToggleOverrideType for possible values</summary>
    /// <seealso cref="CatalogModifierToggleOverrideType"/>
    [JsonProperty("hidden_online_override")]
    public string? HiddenOnlineOverride { get; set; }

    /// <summary>If <c>YES</c>, this setting overrides the <c>on_by_default</c> setting on the <c>CatalogModifier</c> object, and the modifier is always selected by default for the catalog item. If <c>NO</c>, the modifier is not selected by default for this catalog item. <c>NOT_SET</c> means the <c>on_by_default</c> setting on the <c>CatalogModifier</c> object is obeyed. See CatalogModifierToggleOverrideType for possible values</summary>
    /// <seealso cref="CatalogModifierToggleOverrideType"/>
    [JsonProperty("on_by_default_override")]
    public string? OnByDefaultOverride { get; set; }
}
