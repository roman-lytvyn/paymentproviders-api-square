namespace PaymentProviders.Api.Square.Models;

/// <summary>Status values for transfer orders. Represents the current state of a TransferOrder in its lifecycle from creation to completion. Each status determines what actions are available and how inventory is affected.</summary>
public static class TransferOrderStatus
{
    public const string Draft = "DRAFT";

    public const string Started = "STARTED";

    public const string PartiallyReceived = "PARTIALLY_RECEIVED";

    public const string Completed = "COMPLETED";

    public const string Canceled = "CANCELED";
}
