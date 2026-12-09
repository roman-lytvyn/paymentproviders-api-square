using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Dietary preferences that can be assigned to an <c>FOOD_AND_BEV</c> item and its ingredients.</summary>
public class CatalogItemFoodAndBeverageDetailsDietaryPreference
{
    /// <summary>The dietary preference type. Supported values include <c>STANDARD</c> and <c>CUSTOM</c> as specified in <c>FoodAndBeverageDetails.DietaryPreferenceType</c>. See DietaryPreferenceType for possible values</summary>
    /// <seealso cref="CatalogItemFoodAndBeverageDetailsDietaryPreferenceType"/>
    [JsonProperty("type")]
    public string? Type { get; set; }

    /// <summary>The name of the dietary preference from a standard pre-defined list. This should be null if it's a custom dietary preference. See StandardDietaryPreference for possible values</summary>
    /// <seealso cref="CatalogItemFoodAndBeverageDetailsDietaryPreferenceStandardDietaryPreference"/>
    [JsonProperty("standard_name")]
    public string? StandardName { get; set; }

    /// <summary>The name of a user-defined custom dietary preference. This should be null if it's a standard dietary preference.</summary>
    [JsonProperty("custom_name")]
    public string? CustomName { get; set; }
}
