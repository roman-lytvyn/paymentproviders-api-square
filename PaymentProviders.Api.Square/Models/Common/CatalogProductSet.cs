using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents a collection of catalog objects for the purpose of applying a <c>PricingRule</c>. Including a catalog object will include all of its subtypes. For example, including a category in a product set will include all of its items and associated item variations in the product set. Including an item in a product set will also include its item variations.</summary>
public class CatalogProductSet
{
    /// <summary>User-defined name for the product set. For example, "Clearance Items" or "Winter Sale Items".</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>Unique IDs for any <c>CatalogObject</c> included in this product set. Any number of these catalog objects can be in an order for a pricing rule to apply. This can be used with <c>product_ids_all</c> in a parent <c>CatalogProductSet</c> to match groups of products for a bulk discount, such as a discount for an entree and side combo. Only one of <c>product_ids_all</c>, <c>product_ids_any</c>, or <c>all_products</c> can be set. Max: 5000 catalog object IDs.</summary>
    [JsonProperty("product_ids_any")]
    public List<string>? ProductIdsAny { get; set; }

    /// <summary>Unique IDs for any <c>CatalogObject</c> included in this product set. All objects in this set must be included in an order for a pricing rule to apply. Only one of <c>product_ids_all</c>, <c>product_ids_any</c>, or <c>all_products</c> can be set. Max: 5000 catalog object IDs.</summary>
    [JsonProperty("product_ids_all")]
    public List<string>? ProductIdsAll { get; set; }

    /// <summary>If set, there must be exactly this many items from <c>products_any</c> or <c>products_all</c> in the cart for the discount to apply. Cannot be combined with either <c>quantity_min</c> or <c>quantity_max</c>.</summary>
    [JsonProperty("quantity_exact")]
    public long? QuantityExact { get; set; }

    /// <summary>If set, there must be at least this many items from <c>products_any</c> or <c>products_all</c> in a cart for the discount to apply. See <c>quantity_exact</c>. Defaults to 0 if <c>quantity_exact</c>, <c>quantity_min</c> and <c>quantity_max</c> are all unspecified.</summary>
    [JsonProperty("quantity_min")]
    public long? QuantityMin { get; set; }

    /// <summary>If set, the pricing rule will apply to a maximum of this many items from <c>products_any</c> or <c>products_all</c>.</summary>
    [JsonProperty("quantity_max")]
    public long? QuantityMax { get; set; }

    /// <summary>If set to <c>true</c>, the product set will include every item in the catalog. Only one of <c>product_ids_all</c>, <c>product_ids_any</c>, or <c>all_products</c> can be set.</summary>
    [JsonProperty("all_products")]
    public bool? AllProducts { get; set; }
}
