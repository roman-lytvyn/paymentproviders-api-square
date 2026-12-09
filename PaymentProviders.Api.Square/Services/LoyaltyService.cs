using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Square.Models;
using PaymentProviders.Api.Square.Transport;

namespace PaymentProviders.Api.Square.Services;

public sealed partial class LoyaltyService
{
    private readonly SquareTransport _transport;

    internal LoyaltyService(SquareTransport transport) => _transport = transport;

    /// <summary>CreateLoyaltyAccount. Creates a loyalty account. To create a loyalty account, you must provide the <c>program_id</c> and a <c>mapping</c> with the <c>phone_number</c> of the buyer.</summary>
    public Task<SquareResponse<CreateLoyaltyAccountResponse>> CreateLoyaltyAccountAsync(CreateLoyaltyAccountRequest request, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.LoyaltyApi.CreateLoyaltyAccount(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>SearchLoyaltyAccounts. Searches for loyalty accounts in a loyalty program. You can search for a loyalty account using the phone number or customer ID associated with the account. To return all loyalty accounts, specify an empty <c>query</c> object or omit it entirely. Search results are sorted by <c>created_at</c> in ascending order.</summary>
    public Task<SquareResponse<SearchLoyaltyAccountsResponse>> SearchLoyaltyAccountsAsync(SearchLoyaltyAccountsRequest request, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.LoyaltyApi.SearchLoyaltyAccounts(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>RetrieveLoyaltyAccount. Retrieves a loyalty account.</summary>
    public Task<SquareResponse<RetrieveLoyaltyAccountResponse>> RetrieveLoyaltyAccountAsync(string accountId, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.LoyaltyApi.RetrieveLoyaltyAccount(accountId, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>AccumulateLoyaltyPoints. Adds points earned from a purchase to a loyalty account. - If you are using the Orders API to manage orders, provide the <c>order_id</c>. Square reads the order to compute the points earned from both the base loyalty program and an associated loyalty promotion. For purchases that qualify for multiple accrual rules, Square computes points based on the accrual rule that grants the most points. For purchases that qualify for multiple promotions, Square computes points based on the most recently created promotion. A purchase must first qualify for program points to be eligible for promotion points. - If you are not using the Orders API to manage orders, provide <c>points</c> with the number of points to add. You must first perform a client-side computation of the points earned from the loyalty program and loyalty promotion. For spend-based and visit-based programs, you can call CalculateLoyaltyPoints to compute the points earned from the base loyalty program. For information about computing points earned from a loyalty promotion, see Calculating promotion points.</summary>
    public Task<SquareResponse<AccumulateLoyaltyPointsResponse>> AccumulateLoyaltyPointsAsync(string accountId, AccumulateLoyaltyPointsRequest request, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.LoyaltyApi.AccumulateLoyaltyPoints(accountId, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>AdjustLoyaltyPoints. Adds points to or subtracts points from a buyer's account. Use this endpoint only when you need to manually adjust points. Otherwise, in your application flow, you call AccumulateLoyaltyPoints to add points when a buyer pays for the purchase.</summary>
    public Task<SquareResponse<AdjustLoyaltyPointsResponse>> AdjustLoyaltyPointsAsync(string accountId, AdjustLoyaltyPointsRequest request, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.LoyaltyApi.AdjustLoyaltyPoints(accountId, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>SearchLoyaltyEvents. Searches for loyalty events. A Square loyalty program maintains a ledger of events that occur during the lifetime of a buyer's loyalty account. Each change in the point balance (for example, points earned, points redeemed, and points expired) is recorded in the ledger. Using this endpoint, you can search the ledger for events. Search results are sorted by <c>created_at</c> in descending order.</summary>
    public Task<SquareResponse<SearchLoyaltyEventsResponse>> SearchLoyaltyEventsAsync(SearchLoyaltyEventsRequest request, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.LoyaltyApi.SearchLoyaltyEvents(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>RetrieveLoyaltyProgram. Retrieves the loyalty program in a seller's account, specified by the program ID or the keyword <c>main</c>. Loyalty programs define how buyers can earn points and redeem points for rewards. Square sellers can have only one loyalty program, which is created and managed from the Seller Dashboard. For more information, see Loyalty Program Overview.</summary>
    public Task<SquareResponse<RetrieveLoyaltyProgramResponse>> RetrieveLoyaltyProgramAsync(string programId, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.LoyaltyApi.RetrieveLoyaltyProgram(programId, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>CalculateLoyaltyPoints. Calculates the number of points a buyer can earn from a purchase. Applications might call this endpoint to display the points to the buyer. - If you are using the Orders API to manage orders, provide the <c>order_id</c> and (optional) <c>loyalty_account_id</c>. Square reads the order to compute the points earned from the base loyalty program and an associated loyalty promotion. - If you are not using the Orders API to manage orders, provide <c>transaction_amount_money</c> with the purchase amount. Square uses this amount to calculate the points earned from the base loyalty program, but not points earned from a loyalty promotion. For spend-based and visit-based programs, the <c>tax_mode</c> setting of the accrual rule indicates how taxes should be treated for loyalty points accrual. If the purchase qualifies for program points, call ListLoyaltyPromotions and perform a client-side computation to calculate whether the purchase also qualifies for promotion points. For more information, see Calculating promotion points.</summary>
    public Task<SquareResponse<CalculateLoyaltyPointsResponse>> CalculateLoyaltyPointsAsync(string programId, CalculateLoyaltyPointsRequest request, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.LoyaltyApi.CalculateLoyaltyPoints(programId, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>ListLoyaltyPromotions. Lists the loyalty promotions associated with a loyalty program. Results are sorted by the <c>created_at</c> date in descending order (newest to oldest).</summary>
    public Task<SquareResponse<ListLoyaltyPromotionsResponse>> ListLoyaltyPromotionsAsync(string programId, LoyaltyListLoyaltyPromotionsOptions? options = null, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.LoyaltyApi.ListLoyaltyPromotions(programId, SquareQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>CreateLoyaltyPromotion. Creates a loyalty promotion for a loyalty program. A loyalty promotion enables buyers to earn points in addition to those earned from the base loyalty program. This endpoint sets the loyalty promotion to the <c>ACTIVE</c> or <c>SCHEDULED</c> status, depending on the <c>available_time</c> setting. A loyalty program can have a maximum of 10 loyalty promotions with an <c>ACTIVE</c> or <c>SCHEDULED</c> status.</summary>
    public Task<SquareResponse<CreateLoyaltyPromotionResponse>> CreateLoyaltyPromotionAsync(string programId, CreateLoyaltyPromotionRequest request, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.LoyaltyApi.CreateLoyaltyPromotion(programId, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>RetrieveLoyaltyPromotion. Retrieves a loyalty promotion.</summary>
    public Task<SquareResponse<RetrieveLoyaltyPromotionResponse>> RetrieveLoyaltyPromotionAsync(string programId, string promotionId, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.LoyaltyApi.RetrieveLoyaltyPromotion(programId, promotionId, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>CancelLoyaltyPromotion. Cancels a loyalty promotion. Use this endpoint to cancel an <c>ACTIVE</c> promotion earlier than the end date, cancel an <c>ACTIVE</c> promotion when an end date is not specified, or cancel a <c>SCHEDULED</c> promotion. Because updating a promotion is not supported, you can also use this endpoint to cancel a promotion before you create a new one. This endpoint sets the loyalty promotion to the <c>CANCELED</c> state</summary>
    public Task<SquareResponse<CancelLoyaltyPromotionResponse>> CancelLoyaltyPromotionAsync(string programId, string promotionId, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.LoyaltyApi.CancelLoyaltyPromotion(programId, promotionId, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>CreateLoyaltyReward. Creates a loyalty reward. In the process, the endpoint does following: - Uses the <c>reward_tier_id</c> in the request to determine the number of points to lock for this reward. - If the request includes <c>order_id</c>, it adds the reward and related discount to the order. After a reward is created, the points are locked and not available for the buyer to redeem another reward.</summary>
    public Task<SquareResponse<CreateLoyaltyRewardResponse>> CreateLoyaltyRewardAsync(CreateLoyaltyRewardRequest request, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.LoyaltyApi.CreateLoyaltyReward(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>SearchLoyaltyRewards. Searches for loyalty rewards. This endpoint accepts a request with no query filters and returns results for all loyalty accounts. If you include a <c>query</c> object, <c>loyalty_account_id</c> is required and <c>status</c> is optional. If you know a reward ID, use the RetrieveLoyaltyReward endpoint. Search results are sorted by <c>updated_at</c> in descending order.</summary>
    public Task<SquareResponse<SearchLoyaltyRewardsResponse>> SearchLoyaltyRewardsAsync(SearchLoyaltyRewardsRequest request, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.LoyaltyApi.SearchLoyaltyRewards(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>RetrieveLoyaltyReward. Retrieves a loyalty reward.</summary>
    public Task<SquareResponse<RetrieveLoyaltyRewardResponse>> RetrieveLoyaltyRewardAsync(string rewardId, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.LoyaltyApi.RetrieveLoyaltyReward(rewardId, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>DeleteLoyaltyReward. Deletes a loyalty reward by doing the following: - Returns the loyalty points back to the loyalty account. - If an order ID was specified when the reward was created (see CreateLoyaltyReward), it updates the order by removing the reward and related discounts. You cannot delete a reward that has reached the terminal state (REDEEMED).</summary>
    public Task<SquareResponse<DeleteLoyaltyRewardResponse>> DeleteLoyaltyRewardAsync(string rewardId, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.LoyaltyApi.DeleteLoyaltyReward(rewardId, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>RedeemLoyaltyReward. Redeems a loyalty reward. The endpoint sets the reward to the <c>REDEEMED</c> terminal state. If you are using your own order processing system (not using the Orders API), you call this endpoint after the buyer paid for the purchase. After the reward reaches the terminal state, it cannot be deleted. In other words, points used for the reward cannot be returned to the account.</summary>
    public Task<SquareResponse<RedeemLoyaltyRewardResponse>> RedeemLoyaltyRewardAsync(string rewardId, RedeemLoyaltyRewardRequest request, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.LoyaltyApi.RedeemLoyaltyReward(rewardId, request, _transport.Headers(requestOptions), cancellationToken));
}
