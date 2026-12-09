using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Defines the request body for the SearchCatalogItems endpoint.</summary>
public class SearchCatalogItemsRequest
{
    /// <summary>The text filter expression to return items or item variations containing specified text in the <c>name</c>, <c>description</c>, or <c>abbreviation</c> attribute value of an item, or in the <c>name</c>, <c>sku</c>, or <c>upc</c> attribute value of an item variation.</summary>
    [JsonProperty("text_filter")]
    public string? TextFilter { get; set; }

    /// <summary>The category id query expression to return items containing the specified category IDs.</summary>
    [JsonProperty("category_ids")]
    public List<string>? CategoryIds { get; set; }

    /// <summary>The stock-level query expression to return item variations with the specified stock levels. See SearchCatalogItemsRequestStockLevel for possible values</summary>
    /// <seealso cref="SearchCatalogItemsRequestStockLevel"/>
    [JsonProperty("stock_levels")]
    public List<string>? StockLevels { get; set; }

    /// <summary>The enabled-location query expression to return items and item variations having specified enabled locations.</summary>
    [JsonProperty("enabled_location_ids")]
    public List<string>? EnabledLocationIds { get; set; }

    /// <summary>The pagination token, returned in the previous response, used to fetch the next batch of pending results.</summary>
    [JsonProperty("cursor")]
    public string? Cursor { get; set; }

    /// <summary>The maximum number of results to return per page. The default value is 100.</summary>
    [JsonProperty("limit")]
    public long? Limit { get; set; }

    /// <summary>The order to sort the results by item names. The default sort order is ascending (<c>ASC</c>). See SortOrder for possible values</summary>
    /// <seealso cref="SortOrder"/>
    [JsonProperty("sort_order")]
    public string? SortOrder { get; set; }

    /// <summary>The product types query expression to return items or item variations having the specified product types.</summary>
    /// <seealso cref="CatalogItemProductType"/>
    [JsonProperty("product_types")]
    public List<string>? ProductTypes { get; set; }

    /// <summary>The customer-attribute filter to return items or item variations matching the specified custom attribute expressions. A maximum number of 10 custom attribute expressions are supported in a single call to the SearchCatalogItems endpoint.</summary>
    [JsonProperty("custom_attribute_filters")]
    public List<CustomAttributeFilter>? CustomAttributeFilters { get; set; }

    /// <summary>The query filter to return not archived (<c>ARCHIVED_STATE_NOT_ARCHIVED</c>), archived (<c>ARCHIVED_STATE_ARCHIVED</c>), or either type (<c>ARCHIVED_STATE_ALL</c>) of items.</summary>
    /// <seealso cref="ArchivedState"/>
    [JsonProperty("archived_state")]
    public string? ArchivedState { get; set; }

    /// <summary>Options to include related resources in the response.</summary>
    [JsonProperty("include_options")]
    public IncludeOptions? IncludeOptions { get; set; }
}
