namespace PaymentProviders.Api.Square.Models;

/// <summary>The type of the loyalty event.</summary>
public static class LoyaltyEventType
{
    public const string AccumulatePoints = "ACCUMULATE_POINTS";

    public const string CreateReward = "CREATE_REWARD";

    public const string RedeemReward = "REDEEM_REWARD";

    public const string DeleteReward = "DELETE_REWARD";

    public const string AdjustPoints = "ADJUST_POINTS";

    public const string ExpirePoints = "EXPIRE_POINTS";

    public const string Other = "OTHER";

    public const string AccumulatePromotionPoints = "ACCUMULATE_PROMOTION_POINTS";
}
