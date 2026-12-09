namespace PaymentProviders.Api.Square.Models;

/// <summary>Indicates the type of gift card activity.</summary>
public static class GiftCardActivityType
{
    public const string Activate = "ACTIVATE";

    public const string Load = "LOAD";

    public const string Redeem = "REDEEM";

    public const string ClearBalance = "CLEAR_BALANCE";

    public const string Deactivate = "DEACTIVATE";

    public const string AdjustIncrement = "ADJUST_INCREMENT";

    public const string AdjustDecrement = "ADJUST_DECREMENT";

    public const string Refund = "REFUND";

    public const string UnlinkedActivityRefund = "UNLINKED_ACTIVITY_REFUND";

    public const string Import = "IMPORT";

    public const string Block = "BLOCK";

    public const string Unblock = "UNBLOCK";

    public const string ImportReversal = "IMPORT_REVERSAL";

    public const string TransferBalanceFrom = "TRANSFER_BALANCE_FROM";

    public const string TransferBalanceTo = "TRANSFER_BALANCE_TO";
}
