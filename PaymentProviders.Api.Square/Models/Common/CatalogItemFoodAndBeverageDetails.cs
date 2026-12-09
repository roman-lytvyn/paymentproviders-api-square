using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>The food and beverage-specific details of a <c>FOOD_AND_BEV</c> item.</summary>
public class CatalogItemFoodAndBeverageDetails
{
    /// <summary>The calorie count (in the unit of kcal) for the <c>FOOD_AND_BEV</c> type of items.</summary>
    [JsonProperty("calorie_count")]
    public long? CalorieCount { get; set; }

    /// <summary>The dietary preferences for the <c>FOOD_AND_BEV</c> item.</summary>
    [JsonProperty("dietary_preferences")]
    public List<CatalogItemFoodAndBeverageDetailsDietaryPreference>? DietaryPreferences { get; set; }

    /// <summary>The ingredients for the <c>FOOD_AND_BEV</c> type item.</summary>
    [JsonProperty("ingredients")]
    public List<CatalogItemFoodAndBeverageDetailsIngredient>? Ingredients { get; set; }
}
