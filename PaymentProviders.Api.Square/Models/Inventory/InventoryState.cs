namespace PaymentProviders.Api.Square.Models;

/// <summary>Indicates the state of a tracked item quantity in the lifecycle of goods.</summary>
public static class InventoryState
{
    public const string Custom = "CUSTOM";

    public const string InStock = "IN_STOCK";

    public const string Sold = "SOLD";

    public const string ReturnedByCustomer = "RETURNED_BY_CUSTOMER";

    public const string ReservedForSale = "RESERVED_FOR_SALE";

    public const string SoldOnline = "SOLD_ONLINE";

    public const string OrderedFromVendor = "ORDERED_FROM_VENDOR";

    public const string ReceivedFromVendor = "RECEIVED_FROM_VENDOR";

    public const string InTransitTo = "IN_TRANSIT_TO";

    public const string None = "NONE";

    public const string Waste = "WASTE";

    public const string UnlinkedReturn = "UNLINKED_RETURN";

    public const string Composed = "COMPOSED";

    public const string Decomposed = "DECOMPOSED";

    public const string SupportedByNewerVersion = "SUPPORTED_BY_NEWER_VERSION";

    public const string InTransit = "IN_TRANSIT";

    public const string Untracked = "UNTRACKED";
}
