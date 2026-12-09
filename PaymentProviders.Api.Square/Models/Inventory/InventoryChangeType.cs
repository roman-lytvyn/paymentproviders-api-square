namespace PaymentProviders.Api.Square.Models;

/// <summary>Indicates how the inventory change was applied to a tracked product quantity.</summary>
public static class InventoryChangeType
{
    public const string PhysicalCount = "PHYSICAL_COUNT";

    public const string Adjustment = "ADJUSTMENT";
}
