using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Describes the ingredient used in a <c>FOOD_AND_BEV</c> item.</summary>
public class CatalogItemFoodAndBeverageDetailsIngredient
{
    /// <summary>The dietary preference type of the ingredient. Supported values include <c>STANDARD</c> and <c>CUSTOM</c> as specified in <c>FoodAndBeverageDetails.DietaryPreferenceType</c>. See DietaryPreferenceType for possible values</summary>
    /// <seealso cref="CatalogItemFoodAndBeverageDetailsDietaryPreferenceType"/>
    [JsonProperty("type")]
    public string? Type { get; set; }

    /// <summary>The name of the ingredient from a standard pre-defined list. This should be null if it's a custom dietary preference. See StandardIngredient for possible values</summary>
    /// <seealso cref="CatalogItemFoodAndBeverageDetailsIngredientStandardIngredient"/>
    [JsonProperty("standard_name")]
    public string? StandardName { get; set; }

    /// <summary>The name of a custom user-defined ingredient. This should be null if it's a standard dietary preference.</summary>
    [JsonProperty("custom_name")]
    public string? CustomName { get; set; }
}
