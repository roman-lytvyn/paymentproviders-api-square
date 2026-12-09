namespace PaymentProviders.Api.Square.Models;

/// <summary>Indicates the method used to enter the card's details.</summary>
public static class TenderCardDetailsEntryMethod
{
    public const string Swiped = "SWIPED";

    public const string Keyed = "KEYED";

    public const string Emv = "EMV";

    public const string OnFile = "ON_FILE";

    public const string Contactless = "CONTACTLESS";
}
