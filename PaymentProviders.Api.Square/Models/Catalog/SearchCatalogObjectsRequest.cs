using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

public class SearchCatalogObjectsRequest
{
    /// <summary>The pagination cursor returned in the previous response. Leave unset for an initial request. See Pagination for more information.</summary>
    [JsonProperty("cursor")]
    public string? Cursor { get; set; }

    /// <summary>The desired set of object types to appear in the search results. If this is unspecified, the operation returns objects of all the top level types at the version of the Square API used to make the request. Object types that are nested onto other object types are not included in the defaults. At the current API version the default object types are: ITEM, CATEGORY, TAX, DISCOUNT, MODIFIER_LIST, PRICING_RULE, PRODUCT_SET, TIME_PERIOD, MEASUREMENT_UNIT, SUBSCRIPTION_PLAN, ITEM_OPTION, CUSTOM_ATTRIBUTE_DEFINITION, QUICK_AMOUNT_SETTINGS. Note that if you wish for the query to return objects belonging to nested types (i.e., COMPONENT, IMAGE, ITEM_OPTION_VAL, ITEM_VARIATION, or MODIFIER), you must explicitly include all the types of interest in this field.</summary>
    /// <seealso cref="CatalogObjectType"/>
    [JsonProperty("object_types")]
    public List<string>? ObjectTypes { get; set; }

    /// <summary>If <c>true</c>, deleted objects will be included in the results. Defaults to <c>false</c>. Deleted objects will have their <c>is_deleted</c> field set to <c>true</c>. If <c>include_deleted_objects</c> is <c>true</c>, then the <c>include_category_path_to_root</c> request parameter must be <c>false</c>. Both properties cannot be <c>true</c> at the same time.</summary>
    [JsonProperty("include_deleted_objects")]
    public bool? IncludeDeletedObjects { get; set; }

    /// <summary>If <c>true</c>, the response will include additional objects that are related to the requested objects. Related objects are objects that are referenced by object ID by the objects in the response. This is helpful if the objects are being fetched for immediate display to a user. This process only goes one level deep. Objects referenced by the related objects will not be included. For example: If the <c>objects</c> field of the response contains a CatalogItem, its associated CatalogCategory objects, CatalogTax objects, CatalogImage objects and CatalogModifierLists will be returned in the <c>related_objects</c> field of the response. If the <c>objects</c> field of the response contains a CatalogItemVariation, its parent CatalogItem will be returned in the <c>related_objects</c> field of the response. Default value: <c>false</c></summary>
    [JsonProperty("include_related_objects")]
    public bool? IncludeRelatedObjects { get; set; }

    /// <summary>Return objects modified after this timestamp, in RFC 3339 format, e.g., <c>2016-09-04T23:59:33.123Z</c>. The timestamp is exclusive - objects with a timestamp equal to <c>begin_time</c> will not be included in the response.</summary>
    [JsonProperty("begin_time")]
    public string? BeginTime { get; set; }

    /// <summary>A query to be used to filter or sort the results. If no query is specified, the entire catalog will be returned.</summary>
    [JsonProperty("query")]
    public CatalogQuery? Query { get; set; }

    /// <summary>A limit on the number of results to be returned in a single page. The limit is advisory - the implementation may return more or fewer results. If the supplied limit is negative, zero, or is higher than the maximum limit of 1,000, it will be ignored.</summary>
    [JsonProperty("limit")]
    public long? Limit { get; set; }

    /// <summary>Specifies whether or not to include the <c>path_to_root</c> list for each returned category instance. The <c>path_to_root</c> list consists of <c>CategoryPathToRootNode</c> objects and specifies the path that starts with the immediate parent category of the returned category and ends with its root category. If the returned category is a top-level category, the <c>path_to_root</c> list is empty and is not returned in the response payload. If <c>include_category_path_to_root</c> is <c>true</c>, then the <c>include_deleted_objects</c> request parameter must be <c>false</c>. Both properties cannot be <c>true</c> at the same time.</summary>
    [JsonProperty("include_category_path_to_root")]
    public bool? IncludeCategoryPathToRoot { get; set; }

    /// <summary>Options to include related resources in the response.</summary>
    [JsonProperty("include_options")]
    public IncludeOptions? IncludeOptions { get; set; }
}
