using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>A line item modifier being returned.</summary>
public class OrderReturnLineItemModifier
{
    /// <summary>A unique ID that identifies the return modifier only within this order.</summary>
    [JsonProperty("uid")]
    public string? Uid { get; set; }

    /// <summary>The modifier <c>uid</c> from the order's line item that contains the original sale of this line item modifier.</summary>
    [JsonProperty("source_modifier_uid")]
    public string? SourceModifierUid { get; set; }

    /// <summary>The catalog object ID referencing CatalogModifier.</summary>
    [JsonProperty("catalog_object_id")]
    public string? CatalogObjectId { get; set; }

    /// <summary>The version of the catalog object that this line item modifier references.</summary>
    [JsonProperty("catalog_version")]
    public long? CatalogVersion { get; set; }

    /// <summary>The name of the item modifier.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>The base price for the modifier. <c>base_price_money</c> is required for ad hoc modifiers. If both <c>catalog_object_id</c> and <c>base_price_money</c> are set, <c>base_price_money</c> overrides the predefined CatalogModifier price.</summary>
    [JsonProperty("base_price_money")]
    public Money? BasePriceMoney { get; set; }

    /// <summary>The total price of the item modifier for its line item. This is the modifier's <c>base_price_money</c> multiplied by the line item's quantity.</summary>
    [JsonProperty("total_price_money")]
    public Money? TotalPriceMoney { get; set; }

    /// <summary>The quantity of the line item modifier. The modifier quantity can be 0 or more. For example, suppose a restaurant offers a cheeseburger on the menu. When a buyer orders this item, the restaurant records the purchase by creating an <c>Order</c> object with a line item for a burger. The line item includes a line item modifier: the name is cheese and the quantity is 1. The buyer has the option to order extra cheese (or no cheese). If the buyer chooses the extra cheese option, the modifier quantity increases to 2. If the buyer does not want any cheese, the modifier quantity is set to 0.</summary>
    [JsonProperty("quantity")]
    public string? Quantity { get; set; }
}
