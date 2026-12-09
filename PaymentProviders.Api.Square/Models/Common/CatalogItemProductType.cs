namespace PaymentProviders.Api.Square.Models;

/// <summary>The type of a CatalogItem. Connect V2 only allows the creation of <c>REGULAR</c> or <c>APPOINTMENTS_SERVICE</c> items.</summary>
public static class CatalogItemProductType
{
    public const string Regular = "REGULAR";

    public const string GiftCard = "GIFT_CARD";

    public const string AppointmentsService = "APPOINTMENTS_SERVICE";

    public const string FoodAndBev = "FOOD_AND_BEV";

    public const string Event = "EVENT";

    public const string Digital = "DIGITAL";

    public const string Donation = "DONATION";

    public const string LegacySquareOnlineService = "LEGACY_SQUARE_ONLINE_SERVICE";

    public const string LegacySquareOnlineMembership = "LEGACY_SQUARE_ONLINE_MEMBERSHIP";
}
