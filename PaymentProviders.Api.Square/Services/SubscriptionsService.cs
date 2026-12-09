using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Square.Models;
using PaymentProviders.Api.Square.Transport;

namespace PaymentProviders.Api.Square.Services;

public sealed partial class SubscriptionsService
{
    private readonly SquareTransport _transport;

    internal SubscriptionsService(SquareTransport transport) => _transport = transport;

    /// <summary>CreateSubscription. Enrolls a customer in a subscription. If you provide a card on file in the request, Square charges the card for the subscription. Otherwise, Square sends an invoice to the customer's email address. The subscription starts immediately, unless the request includes the optional <c>start_date</c>. Each individual subscription is associated with a particular location. For more information, see Create a subscription.</summary>
    public Task<SquareResponse<CreateSubscriptionResponse>> CreateAsync(CreateSubscriptionRequest request, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SubscriptionsApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>BulkSwapPlan. Schedules a plan variation change for all active subscriptions under a given plan variation. For more information, see Swap Subscription Plan Variations.</summary>
    public Task<SquareResponse<BulkSwapPlanResponse>> BulkSwapPlanAsync(BulkSwapPlanRequest request, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SubscriptionsApi.BulkSwapPlan(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>SearchSubscriptions. Searches for subscriptions. Results are ordered chronologically by subscription creation date. If the request specifies more than one location ID, the endpoint orders the result by location ID, and then by creation date within each location. If no locations are given in the query, all locations are searched. You can also optionally specify <c>customer_ids</c> to search by customer. If left unset, all customers associated with the specified locations are returned. If the request specifies customer IDs, the endpoint orders results first by location, within location by customer ID, and within customer by subscription creation date.</summary>
    public Task<SquareResponse<SearchSubscriptionsResponse>> SearchAsync(SearchSubscriptionsRequest request, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SubscriptionsApi.Search(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>RetrieveSubscription. Retrieves a specific subscription.</summary>
    public Task<SquareResponse<RetrieveSubscriptionResponse>> RetrieveAsync(string subscriptionId, SubscriptionsRetrieveOptions? options = null, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SubscriptionsApi.Retrieve(subscriptionId, SquareQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>UpdateSubscription. Updates a subscription by modifying or clearing <c>subscription</c> field values. To clear a field, set its value to <c>null</c>.</summary>
    public Task<SquareResponse<UpdateSubscriptionResponse>> UpdateAsync(string subscriptionId, UpdateSubscriptionRequest request, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SubscriptionsApi.Update(subscriptionId, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>DeleteSubscriptionAction. Deletes a scheduled action for a subscription.</summary>
    public Task<SquareResponse<DeleteSubscriptionActionResponse>> DeleteActionAsync(string subscriptionId, string actionId, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SubscriptionsApi.DeleteAction(subscriptionId, actionId, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>ChangeBillingAnchorDate. Changes the billing anchor date for a subscription.</summary>
    public Task<SquareResponse<ChangeBillingAnchorDateResponse>> ChangeBillingAnchorDateAsync(string subscriptionId, ChangeBillingAnchorDateRequest request, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SubscriptionsApi.ChangeBillingAnchorDate(subscriptionId, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>CancelSubscription. Schedules a <c>CANCEL</c> action to cancel an active subscription. This sets the <c>canceled_date</c> field to the end of the active billing period. After this date, the subscription status changes from ACTIVE to CANCELED.</summary>
    public Task<SquareResponse<CancelSubscriptionResponse>> CancelAsync(string subscriptionId, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SubscriptionsApi.Cancel(subscriptionId, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>ListSubscriptionEvents. Lists all events for a specific subscription.</summary>
    public Task<SquareResponse<ListSubscriptionEventsResponse>> ListEventsAsync(string subscriptionId, SubscriptionsListEventsOptions? options = null, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SubscriptionsApi.ListEvents(subscriptionId, SquareQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>PauseSubscription. Schedules a <c>PAUSE</c> action to pause an active subscription.</summary>
    public Task<SquareResponse<PauseSubscriptionResponse>> PauseAsync(string subscriptionId, PauseSubscriptionRequest request, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SubscriptionsApi.Pause(subscriptionId, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>ResumeSubscription. Schedules a <c>RESUME</c> action to resume a paused or a deactivated subscription.</summary>
    public Task<SquareResponse<ResumeSubscriptionResponse>> ResumeAsync(string subscriptionId, ResumeSubscriptionRequest request, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SubscriptionsApi.Resume(subscriptionId, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>SwapPlan. Schedules a <c>SWAP_PLAN</c> action to swap a subscription plan variation in an existing subscription. For more information, see Swap Subscription Plan Variations.</summary>
    public Task<SquareResponse<SwapPlanResponse>> SwapPlanAsync(string subscriptionId, SwapPlanRequest request, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SubscriptionsApi.SwapPlan(subscriptionId, request, _transport.Headers(requestOptions), cancellationToken));
}
