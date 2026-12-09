namespace PaymentProviders.Api.Square.Models;

/// <summary>The type of platform concept a channel can represent.</summary>
public static class ReferenceType
{
    public const string UnknownType = "UNKNOWN_TYPE";

    public const string Location = "LOCATION";

    public const string FirstPartyIntegration = "FIRST_PARTY_INTEGRATION";

    public const string OauthApplication = "OAUTH_APPLICATION";

    public const string OnlineSite = "ONLINE_SITE";

    public const string OnlineCheckout = "ONLINE_CHECKOUT";

    public const string Invoice = "INVOICE";

    public const string GiftCard = "GIFT_CARD";

    public const string GiftCardMarketplace = "GIFT_CARD_MARKETPLACE";

    public const string RecurringSubscription = "RECURRING_SUBSCRIPTION";

    public const string OnlineBookingFlow = "ONLINE_BOOKING_FLOW";

    public const string SquareAssistant = "SQUARE_ASSISTANT";

    public const string CashLocal = "CASH_LOCAL";

    public const string PointOfSale = "POINT_OF_SALE";

    public const string Kiosk = "KIOSK";
}
