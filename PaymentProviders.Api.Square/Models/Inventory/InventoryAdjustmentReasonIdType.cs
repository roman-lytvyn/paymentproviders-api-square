namespace PaymentProviders.Api.Square.Models;

/// <summary>The type of inventory adjustment reason. Custom reasons use <c>CUSTOM</c> and include a <c>custom_reason_id</c>. Standard seller-selectable reasons use <c>RECEIVED</c>, <c>DAMAGED</c>, <c>THEFT</c>, <c>LOST</c>, <c>RETURNED</c>, <c>SPOILAGE_WASTE</c>, <c>SAMPLES_PROMOTIONAL</c>, <c>INTERNAL_USE</c>, <c>VENDOR_RETURN</c>, or <c>PRODUCTION_WASTE</c>. The writable standard reasons with direction <c>INCREASE</c> are <c>RECEIVED</c> and <c>RETURNED</c>. The writable standard reasons with direction <c>DECREASE</c> are <c>DAMAGED</c>, <c>THEFT</c>, <c>LOST</c>, <c>SPOILAGE_WASTE</c>, <c>SAMPLES_PROMOTIONAL</c>, <c>INTERNAL_USE</c>, <c>VENDOR_RETURN</c>, and <c>PRODUCTION_WASTE</c>. The <c>SALE</c>, <c>RECOUNT</c>, <c>TRANSFER</c>, <c>IN_TRANSIT</c>, and <c>CANCELED_SALE</c> values identify system-generated inventory events. These values can be returned by Square, but cannot be used when writing inventory adjustments.</summary>
public static class InventoryAdjustmentReasonIdType
{
    public const string Received = "RECEIVED";

    public const string Damaged = "DAMAGED";

    public const string Theft = "THEFT";

    public const string Lost = "LOST";

    public const string Returned = "RETURNED";

    public const string SpoilageWaste = "SPOILAGE_WASTE";

    public const string SamplesPromotional = "SAMPLES_PROMOTIONAL";

    public const string InternalUse = "INTERNAL_USE";

    public const string VendorReturn = "VENDOR_RETURN";

    public const string ProductionWaste = "PRODUCTION_WASTE";

    public const string Sale = "SALE";

    public const string Recount = "RECOUNT";

    public const string Transfer = "TRANSFER";

    public const string InTransit = "IN_TRANSIT";

    public const string CanceledSale = "CANCELED_SALE";

    public const string Custom = "CUSTOM";
}
