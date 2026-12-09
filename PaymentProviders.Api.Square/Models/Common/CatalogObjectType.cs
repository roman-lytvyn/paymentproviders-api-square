namespace PaymentProviders.Api.Square.Models;

/// <summary>Possible types of CatalogObjects returned from the catalog, each containing type-specific properties in the <c>*_data</c> field corresponding to the specified object type.</summary>
public static class CatalogObjectType
{
    public const string Item = "ITEM";

    public const string Image = "IMAGE";

    public const string Category = "CATEGORY";

    public const string ItemVariation = "ITEM_VARIATION";

    public const string Tax = "TAX";

    public const string Discount = "DISCOUNT";

    public const string ModifierList = "MODIFIER_LIST";

    public const string Modifier = "MODIFIER";

    public const string PricingRule = "PRICING_RULE";

    public const string ProductSet = "PRODUCT_SET";

    public const string TimePeriod = "TIME_PERIOD";

    public const string MeasurementUnit = "MEASUREMENT_UNIT";

    public const string SubscriptionPlanVariation = "SUBSCRIPTION_PLAN_VARIATION";

    public const string ItemOption = "ITEM_OPTION";

    public const string ItemOptionVal = "ITEM_OPTION_VAL";

    public const string CustomAttributeDefinition = "CUSTOM_ATTRIBUTE_DEFINITION";

    public const string QuickAmountsSettings = "QUICK_AMOUNTS_SETTINGS";

    public const string SubscriptionPlan = "SUBSCRIPTION_PLAN";

    public const string AvailabilityPeriod = "AVAILABILITY_PERIOD";
}
