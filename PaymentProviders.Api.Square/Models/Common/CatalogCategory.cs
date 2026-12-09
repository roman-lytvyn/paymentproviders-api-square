using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>A category to which a <c>CatalogItem</c> instance belongs.</summary>
public class CatalogCategory
{
    /// <summary>The category name. This is a searchable attribute for use in applicable query filters, and its value length is of Unicode code points.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>The IDs of images associated with this <c>CatalogCategory</c> instance. Currently these images are not displayed by Square, but are free to be displayed in 3rd party applications.</summary>
    [JsonProperty("image_ids")]
    public List<string>? ImageIds { get; set; }

    /// <summary>The type of the category. See CatalogCategoryType for possible values</summary>
    /// <seealso cref="CatalogCategoryType"/>
    [JsonProperty("category_type")]
    public string? CategoryType { get; set; }

    /// <summary>The parent category of this category instance. This includes the parent category ID and an ordinal value that determines the category's relative position among sibling categories with the same parent.</summary>
    [JsonProperty("parent_category")]
    public CatalogObjectCategory? ParentCategory { get; set; }

    /// <summary>Indicates whether a category is a top level category, which does not have any parent_category.</summary>
    [JsonProperty("is_top_level")]
    public bool? IsTopLevel { get; set; }

    /// <summary>A list of IDs representing channels, such as a Square Online site, where the category can be made visible.</summary>
    [JsonProperty("channels")]
    public List<string>? Channels { get; set; }

    /// <summary>The IDs of the <c>CatalogAvailabilityPeriod</c> objects associated with the category.</summary>
    [JsonProperty("availability_period_ids")]
    public List<string>? AvailabilityPeriodIds { get; set; }

    /// <summary>Indicates whether the category is visible (<c>true</c>) or hidden (<c>false</c>) on all of the seller's Square Online sites.</summary>
    [JsonProperty("online_visibility")]
    public bool? OnlineVisibility { get; set; }

    /// <summary>The top-level category in a category hierarchy.</summary>
    [JsonProperty("root_category")]
    public string? RootCategory { get; set; }

    /// <summary>The SEO data for a seller's Square Online store.</summary>
    [JsonProperty("ecom_seo_data")]
    public CatalogEcomSeoData? EcomSeoData { get; set; }

    /// <summary>The path from the category to its root category. The first node of the path is the parent of the category and the last is the root category. The path is empty if the category is a root category.</summary>
    [JsonProperty("path_to_root")]
    public List<CategoryPathToRootNode>? PathToRoot { get; set; }
}
