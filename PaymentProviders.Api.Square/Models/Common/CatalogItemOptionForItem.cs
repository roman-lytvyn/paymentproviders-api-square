using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>An option that can be assigned to an item. For example, a t-shirt item may offer a color option or a size option.</summary>
public class CatalogItemOptionForItem
{
    /// <summary>The unique id of the item option, used to form the dimensions of the item option matrix in a specified order.</summary>
    [JsonProperty("item_option_id")]
    public string? ItemOptionId { get; set; }
}
