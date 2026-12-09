namespace PaymentProviders.Api.Square.Models;

/// <summary>Indicates whether Square should alert the merchant when the inventory quantity of a CatalogItemVariation is low.</summary>
public static class InventoryAlertType
{
    public const string None = "NONE";

    public const string LowQuantity = "LOW_QUANTITY";
}
