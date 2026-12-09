using System.Collections.Generic;
using PaymentProviders.Api.Square.Transport;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Optional query parameters of <c>Catalog.RetrieveObjectAsync</c>.</summary>
public class CatalogRetrieveObjectOptions
{
    /// <summary>If <c>true</c>, the response will include additional objects that are related to the requested objects. Related objects are defined as any objects referenced by ID by the results in the <c>objects</c> field of the response. These objects are put in the <c>related_objects</c> field. Setting this to <c>true</c> is helpful when the objects are needed for immediate display to a user. This process only goes one level deep. Objects referenced by the related objects will not be included. For example, if the <c>objects</c> field of the response contains a CatalogItem, its associated CatalogCategory objects, CatalogTax objects, CatalogImage objects and CatalogModifierLists will be returned in the <c>related_objects</c> field of the response. If the <c>objects</c> field of the response contains a CatalogItemVariation, its parent CatalogItem will be returned in the <c>related_objects</c> field of the response. Default value: <c>false</c></summary>
    public bool? IncludeRelatedObjects { get; set; }

    /// <summary>Requests objects as of a specific version of the catalog. This allows you to retrieve historical versions of objects. The value to retrieve a specific version of an object can be found in the version field of CatalogObjects. If not included, results will be from the current version of the catalog.</summary>
    public long? CatalogVersion { get; set; }

    /// <summary>Specifies whether or not to include the <c>path_to_root</c> list for each returned category instance. The <c>path_to_root</c> list consists of <c>CategoryPathToRootNode</c> objects and specifies the path that starts with the immediate parent category of the returned category and ends with its root category. If the returned category is a top-level category, the <c>path_to_root</c> list is empty and is not returned in the response payload.</summary>
    public bool? IncludeCategoryPathToRoot { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        SquareQuery.From(null)
            .Add("include_related_objects", IncludeRelatedObjects)
            .Add("catalog_version", CatalogVersion)
            .Add("include_category_path_to_root", IncludeCategoryPathToRoot)
            .Values;
}
