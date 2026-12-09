namespace PaymentProviders.Api.Square.Models;

/// <summary>Determines the billing cadence of a Subscription</summary>
public static class SubscriptionCadence
{
    public const string Daily = "DAILY";

    public const string Weekly = "WEEKLY";

    public const string EveryTwoWeeks = "EVERY_TWO_WEEKS";

    public const string ThirtyDays = "THIRTY_DAYS";

    public const string SixtyDays = "SIXTY_DAYS";

    public const string NinetyDays = "NINETY_DAYS";

    public const string Monthly = "MONTHLY";

    public const string EveryTwoMonths = "EVERY_TWO_MONTHS";

    public const string Quarterly = "QUARTERLY";

    public const string EveryFourMonths = "EVERY_FOUR_MONTHS";

    public const string EverySixMonths = "EVERY_SIX_MONTHS";

    public const string Annual = "ANNUAL";

    public const string EveryTwoYears = "EVERY_TWO_YEARS";
}
