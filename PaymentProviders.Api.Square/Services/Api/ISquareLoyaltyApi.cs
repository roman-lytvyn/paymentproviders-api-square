using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Square.Models;
using Refit;

namespace PaymentProviders.Api.Square.Services.Api;

internal interface ISquareLoyaltyApi
{
    [Post("/v2/loyalty/accounts")]
    Task<ApiResponse<CreateLoyaltyAccountResponse>> CreateLoyaltyAccount([Body] CreateLoyaltyAccountRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2/loyalty/accounts/search")]
    Task<ApiResponse<SearchLoyaltyAccountsResponse>> SearchLoyaltyAccounts([Body] SearchLoyaltyAccountsRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2/loyalty/accounts/{accountId}")]
    Task<ApiResponse<RetrieveLoyaltyAccountResponse>> RetrieveLoyaltyAccount(string accountId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2/loyalty/accounts/{accountId}/accumulate")]
    Task<ApiResponse<AccumulateLoyaltyPointsResponse>> AccumulateLoyaltyPoints(string accountId, [Body] AccumulateLoyaltyPointsRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2/loyalty/accounts/{accountId}/adjust")]
    Task<ApiResponse<AdjustLoyaltyPointsResponse>> AdjustLoyaltyPoints(string accountId, [Body] AdjustLoyaltyPointsRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2/loyalty/events/search")]
    Task<ApiResponse<SearchLoyaltyEventsResponse>> SearchLoyaltyEvents([Body] SearchLoyaltyEventsRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2/loyalty/programs/{programId}")]
    Task<ApiResponse<RetrieveLoyaltyProgramResponse>> RetrieveLoyaltyProgram(string programId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2/loyalty/programs/{programId}/calculate")]
    Task<ApiResponse<CalculateLoyaltyPointsResponse>> CalculateLoyaltyPoints(string programId, [Body] CalculateLoyaltyPointsRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2/loyalty/programs/{programId}/promotions")]
    Task<ApiResponse<ListLoyaltyPromotionsResponse>> ListLoyaltyPromotions(string programId, [Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2/loyalty/programs/{programId}/promotions")]
    Task<ApiResponse<CreateLoyaltyPromotionResponse>> CreateLoyaltyPromotion(string programId, [Body] CreateLoyaltyPromotionRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2/loyalty/programs/{programId}/promotions/{promotionId}")]
    Task<ApiResponse<RetrieveLoyaltyPromotionResponse>> RetrieveLoyaltyPromotion(string programId, string promotionId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2/loyalty/programs/{programId}/promotions/{promotionId}/cancel")]
    Task<ApiResponse<CancelLoyaltyPromotionResponse>> CancelLoyaltyPromotion(string programId, string promotionId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2/loyalty/rewards")]
    Task<ApiResponse<CreateLoyaltyRewardResponse>> CreateLoyaltyReward([Body] CreateLoyaltyRewardRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2/loyalty/rewards/search")]
    Task<ApiResponse<SearchLoyaltyRewardsResponse>> SearchLoyaltyRewards([Body] SearchLoyaltyRewardsRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2/loyalty/rewards/{rewardId}")]
    Task<ApiResponse<RetrieveLoyaltyRewardResponse>> RetrieveLoyaltyReward(string rewardId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Delete("/v2/loyalty/rewards/{rewardId}")]
    Task<ApiResponse<DeleteLoyaltyRewardResponse>> DeleteLoyaltyReward(string rewardId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2/loyalty/rewards/{rewardId}/redeem")]
    Task<ApiResponse<RedeemLoyaltyRewardResponse>> RedeemLoyaltyReward(string rewardId, [Body] RedeemLoyaltyRewardRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
