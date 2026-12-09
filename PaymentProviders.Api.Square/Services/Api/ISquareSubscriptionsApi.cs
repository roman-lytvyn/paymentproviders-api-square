using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Square.Models;
using Refit;

namespace PaymentProviders.Api.Square.Services.Api;

internal interface ISquareSubscriptionsApi
{
    [Post("/v2/subscriptions")]
    Task<ApiResponse<CreateSubscriptionResponse>> Create([Body] CreateSubscriptionRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2/subscriptions/bulk-swap-plan")]
    Task<ApiResponse<BulkSwapPlanResponse>> BulkSwapPlan([Body] BulkSwapPlanRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2/subscriptions/search")]
    Task<ApiResponse<SearchSubscriptionsResponse>> Search([Body] SearchSubscriptionsRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2/subscriptions/{subscriptionId}")]
    Task<ApiResponse<RetrieveSubscriptionResponse>> Retrieve(string subscriptionId, [Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Put("/v2/subscriptions/{subscriptionId}")]
    Task<ApiResponse<UpdateSubscriptionResponse>> Update(string subscriptionId, [Body] UpdateSubscriptionRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Delete("/v2/subscriptions/{subscriptionId}/actions/{actionId}")]
    Task<ApiResponse<DeleteSubscriptionActionResponse>> DeleteAction(string subscriptionId, string actionId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2/subscriptions/{subscriptionId}/billing-anchor")]
    Task<ApiResponse<ChangeBillingAnchorDateResponse>> ChangeBillingAnchorDate(string subscriptionId, [Body] ChangeBillingAnchorDateRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2/subscriptions/{subscriptionId}/cancel")]
    Task<ApiResponse<CancelSubscriptionResponse>> Cancel(string subscriptionId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2/subscriptions/{subscriptionId}/events")]
    Task<ApiResponse<ListSubscriptionEventsResponse>> ListEvents(string subscriptionId, [Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2/subscriptions/{subscriptionId}/pause")]
    Task<ApiResponse<PauseSubscriptionResponse>> Pause(string subscriptionId, [Body] PauseSubscriptionRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2/subscriptions/{subscriptionId}/resume")]
    Task<ApiResponse<ResumeSubscriptionResponse>> Resume(string subscriptionId, [Body] ResumeSubscriptionRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2/subscriptions/{subscriptionId}/swap-plan")]
    Task<ApiResponse<SwapPlanResponse>> SwapPlan(string subscriptionId, [Body] SwapPlanRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
