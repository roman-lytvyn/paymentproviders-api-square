namespace PaymentProviders.Api.Square.Models;

/// <summary>Supported sources a booking was created from.</summary>
public static class BookingBookingSource
{
    public const string FirstPartyMerchant = "FIRST_PARTY_MERCHANT";

    public const string FirstPartyBuyer = "FIRST_PARTY_BUYER";

    public const string ThirdPartyBuyer = "THIRD_PARTY_BUYER";

    public const string Api = "API";
}
