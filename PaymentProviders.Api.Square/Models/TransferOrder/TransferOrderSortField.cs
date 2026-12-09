namespace PaymentProviders.Api.Square.Models;

/// <summary>Fields that can be used for sorting TransferOrders in search results. Used with SearchTransferOrders to control the order of returned results.</summary>
public static class TransferOrderSortField
{
    public const string CreatedAt = "CREATED_AT";

    public const string UpdatedAt = "UPDATED_AT";
}
