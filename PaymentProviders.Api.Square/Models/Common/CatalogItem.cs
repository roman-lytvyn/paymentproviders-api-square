using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>A CatalogObject instance of the <c>ITEM</c> type, also referred to as an item, in the catalog.</summary>
public class CatalogItem
{
    /// <summary>The item's name. This is a searchable attribute for use in applicable query filters, its value must not be empty, and the length is of Unicode code points.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>The item's description. This is a searchable attribute for use in applicable query filters, and its value length is of Unicode code points. Deprecated at 2022-07-20, this field is planned to retire in 6 months. You should migrate to use <c>description_html</c> to set the description of the CatalogItem instance. The <c>description</c> and <c>description_html</c> field values are kept in sync. If you try to set the both fields, the <c>description_html</c> text value overwrites the <c>description</c> value. Updates in one field are also reflected in the other, except for when you use an early version before Square API 2022-07-20 and <c>description_html</c> is set to blank, setting the <c>description</c> value to null does not nullify <c>description_html</c>.</summary>
    [JsonProperty("description")]
    public string? Description { get; set; }

    /// <summary>The text of the item's display label in the Square Point of Sale app. Only up to the first five characters of the string are used. This attribute is searchable, and its value length is of Unicode code points.</summary>
    [JsonProperty("abbreviation")]
    public string? Abbreviation { get; set; }

    /// <summary>The color of the item's display label in the Square Point of Sale app. This must be a valid hex color code.</summary>
    [JsonProperty("label_color")]
    public string? LabelColor { get; set; }

    /// <summary>Indicates whether the item is taxable (<c>true</c>) or non-taxable (<c>false</c>). Default is <c>true</c>.</summary>
    [JsonProperty("is_taxable")]
    public bool? IsTaxable { get; set; }

    /// <summary>The ID of the item's category, if any. Deprecated since 2023-12-13. Use <c>CatalogItem.categories</c>, instead.</summary>
    [JsonProperty("category_id")]
    public string? CategoryId { get; set; }

    /// <summary>The override to a product name to display to users</summary>
    [JsonProperty("buyer_facing_name")]
    public string? BuyerFacingName { get; set; }

    /// <summary>A set of IDs indicating the taxes enabled for this item. When updating an item, any taxes listed here will be added to the item. Taxes may also be added to or deleted from an item using <c>UpdateItemTaxes</c>.</summary>
    [JsonProperty("tax_ids")]
    public List<string>? TaxIds { get; set; }

    /// <summary>A set of <c>CatalogItemModifierListInfo</c> objects representing the modifier lists that apply to this item, along with the overrides and min and max limits that are specific to this item. Modifier lists may also be added to or deleted from an item using <c>UpdateItemModifierLists</c>.</summary>
    [JsonProperty("modifier_list_info")]
    public List<CatalogItemModifierListInfo>? ModifierListInfo { get; set; }

    /// <summary>A list of CatalogItemVariation objects for this item. An item must have at least one variation.</summary>
    [JsonProperty("variations")]
    public List<CatalogObject>? Variations { get; set; }

    /// <summary>The product type of the item. Once set, the <c>product_type</c> value cannot be modified. Items of the <c>LEGACY_SQUARE_ONLINE_SERVICE</c> and <c>LEGACY_SQUARE_ONLINE_MEMBERSHIP</c> product types can be updated but cannot be created using the API. See CatalogItemProductType for possible values</summary>
    /// <seealso cref="CatalogItemProductType"/>
    [JsonProperty("product_type")]
    public string? ProductType { get; set; }

    /// <summary>If <c>false</c>, the Square Point of Sale app will present the <c>CatalogItem</c>'s details screen immediately, allowing the merchant to choose <c>CatalogModifier</c>s before adding the item to the cart. This is the default behavior. If <c>true</c>, the Square Point of Sale app will immediately add the item to the cart with the pre-selected modifiers, and merchants can edit modifiers by drilling down onto the item's details. Third-party clients are encouraged to implement similar behaviors.</summary>
    [JsonProperty("skip_modifier_screen")]
    public bool? SkipModifierScreen { get; set; }

    /// <summary>List of item options IDs for this item. Used to manage and group item variations in a specified order. Maximum: 6 item options.</summary>
    [JsonProperty("item_options")]
    public List<CatalogItemOptionForItem>? ItemOptions { get; set; }

    /// <summary>Deprecated. A URI pointing to a published e-commerce product page for the Item.</summary>
    [Obsolete("Deprecated by Square.")]
    [JsonProperty("ecom_uri")]
    public string? EcomUri { get; set; }

    /// <summary>Deprecated. A comma-separated list of encoded URIs pointing to a set of published e-commerce images for the Item.</summary>
    [Obsolete("Deprecated by Square.")]
    [JsonProperty("ecom_image_uris")]
    public List<string>? EcomImageUris { get; set; }

    /// <summary>The IDs of images associated with this <c>CatalogItem</c> instance. These images will be shown to customers in Square Online Store. The first image will show up as the icon for this item in POS.</summary>
    [JsonProperty("image_ids")]
    public List<string>? ImageIds { get; set; }

    /// <summary>A name to sort the item by. If this name is unspecified, namely, the <c>sort_name</c> field is absent, the regular <c>name</c> field is used for sorting. Its value must not be empty. It is currently supported for sellers of the Japanese locale only.</summary>
    [JsonProperty("sort_name")]
    public string? SortName { get; set; }

    /// <summary>The list of categories to which this item belongs. Each entry includes the category ID and an ordinal value that determines the item's relative position within that category.</summary>
    [JsonProperty("categories")]
    public List<CatalogObjectCategory>? Categories { get; set; }

    /// <summary>The item's description as expressed in valid HTML elements. The length of this field value, including those of HTML tags, is of Unicode points. With application query filters, the text values of the HTML elements and attributes are searchable. Invalid or unsupported HTML elements or attributes are ignored. Supported HTML elements include: - <c>a</c>: Link. Supports linking to website URLs, email address, and telephone numbers. - <c>b</c>, <c>strong</c>: Bold text - <c>br</c>: Line break - <c>code</c>: Computer code - <c>div</c>: Section - <c>h1-h6</c>: Headings - <c>i</c>, <c>em</c>: Italics - <c>li</c>: List element - <c>ol</c>: Numbered list - <c>p</c>: Paragraph - <c>ul</c>: Bullet list - <c>u</c>: Underline Supported HTML attributes include: - <c>align</c>: Alignment of the text content - <c>href</c>: Link destination - <c>rel</c>: Relationship between link's target and source - <c>target</c>: Place to open the linked document</summary>
    [JsonProperty("description_html")]
    public string? DescriptionHtml { get; set; }

    /// <summary>A server-generated plaintext version of the <c>description_html</c> field, without formatting tags.</summary>
    [JsonProperty("description_plaintext")]
    public string? DescriptionPlaintext { get; set; }

    /// <summary>(Optional) Name that the restaurant wants to display to their kitchen workers instead of the customer-facing name. e.g., customer name might be "Big John's Mega Burger" and the kitchen name is "12oz beef burger"</summary>
    [JsonProperty("kitchen_name")]
    public string? KitchenName { get; set; }

    /// <summary>A list of IDs representing channels, such as a Square Online site, where the item can be made visible or available. This field is read only and cannot be edited.</summary>
    [JsonProperty("channels")]
    public List<string>? Channels { get; set; }

    /// <summary>Indicates whether this item is archived (<c>true</c>) or not (<c>false</c>).</summary>
    [JsonProperty("is_archived")]
    public bool? IsArchived { get; set; }

    /// <summary>The SEO data for a seller's Square Online store.</summary>
    [JsonProperty("ecom_seo_data")]
    public CatalogEcomSeoData? EcomSeoData { get; set; }

    /// <summary>The food and beverage-specific details for the <c>FOOD_AND_BEV</c> item.</summary>
    [JsonProperty("food_and_beverage_details")]
    public CatalogItemFoodAndBeverageDetails? FoodAndBeverageDetails { get; set; }

    /// <summary>The item's reporting category.</summary>
    [JsonProperty("reporting_category")]
    public CatalogObjectCategory? ReportingCategory { get; set; }

    /// <summary>Indicates whether this item is alcoholic (<c>true</c>) or not (<c>false</c>).</summary>
    [JsonProperty("is_alcoholic")]
    public bool? IsAlcoholic { get; set; }
}
