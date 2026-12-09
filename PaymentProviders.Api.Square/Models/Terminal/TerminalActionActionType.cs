namespace PaymentProviders.Api.Square.Models;

/// <summary>Describes the type of this unit and indicates which field contains the unit information. This is an ‘open’ enum.</summary>
public static class TerminalActionActionType
{
    public const string QrCode = "QR_CODE";

    public const string Ping = "PING";

    public const string SaveCard = "SAVE_CARD";

    public const string Signature = "SIGNATURE";

    public const string Confirmation = "CONFIRMATION";

    public const string Receipt = "RECEIPT";

    public const string DataCollection = "DATA_COLLECTION";

    public const string Select = "SELECT";
}
