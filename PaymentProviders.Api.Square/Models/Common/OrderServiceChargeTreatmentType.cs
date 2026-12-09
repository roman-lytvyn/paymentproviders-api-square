namespace PaymentProviders.Api.Square.Models;

/// <summary>Indicates whether the service charge will be treated as a value-holding line item or apportioned toward a line item.</summary>
public static class OrderServiceChargeTreatmentType
{
    public const string LineItemTreatment = "LINE_ITEM_TREATMENT";

    public const string ApportionedTreatment = "APPORTIONED_TREATMENT";
}
