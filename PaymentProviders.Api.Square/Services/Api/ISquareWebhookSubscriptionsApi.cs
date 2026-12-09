using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Square.Models;
using Refit;

namespace PaymentProviders.Api.Square.Services.Api;

internal interface ISquareWebhookSubscriptionsApi
{
    [Get("/v2/webhooks/event-types")]
    Task<ApiResponse<ListWebhookEventTypesResponse>> ListEventTypes([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2/webhooks/subscriptions")]
    Task<ApiResponse<ListWebhookSubscriptionsResponse>> List([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2/webhooks/subscriptions")]
    Task<ApiResponse<CreateWebhookSubscriptionResponse>> Create([Body] CreateWebhookSubscriptionRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2/webhooks/subscriptions/{subscriptionId}")]
    Task<ApiResponse<RetrieveWebhookSubscriptionResponse>> Retrieve(string subscriptionId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Put("/v2/webhooks/subscriptions/{subscriptionId}")]
    Task<ApiResponse<UpdateWebhookSubscriptionResponse>> Update(string subscriptionId, [Body] UpdateWebhookSubscriptionRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Delete("/v2/webhooks/subscriptions/{subscriptionId}")]
    Task<ApiResponse<DeleteWebhookSubscriptionResponse>> Delete(string subscriptionId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2/webhooks/subscriptions/{subscriptionId}/signature-key")]
    Task<ApiResponse<UpdateWebhookSubscriptionSignatureKeyResponse>> UpdateSignatureKey(string subscriptionId, [Body] UpdateWebhookSubscriptionSignatureKeyRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2/webhooks/subscriptions/{subscriptionId}/test")]
    Task<ApiResponse<TestWebhookSubscriptionResponse>> Test(string subscriptionId, [Body] TestWebhookSubscriptionRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
