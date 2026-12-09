namespace PaymentProviders.Api.Square.Models;

/// <summary>Indicates the method used to create the customer profile.</summary>
public static class CustomerCreationSource
{
    public const string Other = "OTHER";

    public const string Appointments = "APPOINTMENTS";

    public const string Coupon = "COUPON";

    public const string DeletionRecovery = "DELETION_RECOVERY";

    public const string Directory = "DIRECTORY";

    public const string Egifting = "EGIFTING";

    public const string EmailCollection = "EMAIL_COLLECTION";

    public const string Feedback = "FEEDBACK";

    public const string Import = "IMPORT";

    public const string Invoices = "INVOICES";

    public const string Loyalty = "LOYALTY";

    public const string Marketing = "MARKETING";

    public const string Merge = "MERGE";

    public const string OnlineStore = "ONLINE_STORE";

    public const string InstantProfile = "INSTANT_PROFILE";

    public const string Terminal = "TERMINAL";

    public const string ThirdParty = "THIRD_PARTY";

    public const string ThirdPartyImport = "THIRD_PARTY_IMPORT";

    public const string UnmergeRecovery = "UNMERGE_RECOVERY";
}
