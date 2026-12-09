using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Square.Models;
using PaymentProviders.Api.Square.Transport;

namespace PaymentProviders.Api.Square.Services;

public sealed partial class WebhookSubscriptionsService
{
    private readonly SquareTransport _transport;

    internal WebhookSubscriptionsService(SquareTransport transport) => _transport = transport;

    /// <summary>ListWebhookEventTypes. Lists all webhook event types that can be subscribed to.</summary>
    public Task<SquareResponse<ListWebhookEventTypesResponse>> ListEventTypesAsync(WebhookSubscriptionsListEventTypesOptions? options = null, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.WebhookSubscriptionsApi.ListEventTypes(SquareQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>ListWebhookSubscriptions. Lists all webhook subscriptions owned by your application.</summary>
    public Task<SquareResponse<ListWebhookSubscriptionsResponse>> ListAsync(WebhookSubscriptionsListOptions? options = null, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.WebhookSubscriptionsApi.List(SquareQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>CreateWebhookSubscription. Creates a webhook subscription.</summary>
    public Task<SquareResponse<CreateWebhookSubscriptionResponse>> CreateAsync(CreateWebhookSubscriptionRequest request, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.WebhookSubscriptionsApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>RetrieveWebhookSubscription. Retrieves a webhook subscription identified by its ID.</summary>
    public Task<SquareResponse<RetrieveWebhookSubscriptionResponse>> RetrieveAsync(string subscriptionId, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.WebhookSubscriptionsApi.Retrieve(subscriptionId, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>UpdateWebhookSubscription. Updates a webhook subscription.</summary>
    public Task<SquareResponse<UpdateWebhookSubscriptionResponse>> UpdateAsync(string subscriptionId, UpdateWebhookSubscriptionRequest request, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.WebhookSubscriptionsApi.Update(subscriptionId, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>DeleteWebhookSubscription. Deletes a webhook subscription.</summary>
    public Task<SquareResponse<DeleteWebhookSubscriptionResponse>> DeleteAsync(string subscriptionId, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.WebhookSubscriptionsApi.Delete(subscriptionId, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>UpdateWebhookSubscriptionSignatureKey. Updates a webhook subscription by replacing the existing signature key with a new one.</summary>
    public Task<SquareResponse<UpdateWebhookSubscriptionSignatureKeyResponse>> UpdateSignatureKeyAsync(string subscriptionId, UpdateWebhookSubscriptionSignatureKeyRequest request, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.WebhookSubscriptionsApi.UpdateSignatureKey(subscriptionId, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>TestWebhookSubscription. Tests a webhook subscription by sending a test event to the notification URL.</summary>
    public Task<SquareResponse<TestWebhookSubscriptionResponse>> TestAsync(string subscriptionId, TestWebhookSubscriptionRequest request, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.WebhookSubscriptionsApi.Test(subscriptionId, request, _transport.Headers(requestOptions), cancellationToken));
}
