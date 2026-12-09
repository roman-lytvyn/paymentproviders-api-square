namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents the type of payout fee that can incur as part of a payout.</summary>
public static class PayoutFeeType
{
    public const string TransferFee = "TRANSFER_FEE";

    public const string TaxOnTransferFee = "TAX_ON_TRANSFER_FEE";
}
