using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Square.Models;
using PaymentProviders.Api.Square.Transport;

namespace PaymentProviders.Api.Square.Services;

public sealed partial class TerminalService
{
    private readonly SquareTransport _transport;

    internal TerminalService(SquareTransport transport) => _transport = transport;

    /// <summary>CreateTerminalAction. Creates a Terminal action request and sends it to the specified device.</summary>
    public Task<SquareResponse<CreateTerminalActionResponse>> CreateTerminalActionAsync(CreateTerminalActionRequest request, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TerminalApi.CreateTerminalAction(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>SearchTerminalActions. Retrieves a filtered list of Terminal action requests created by the account making the request. Terminal action requests are available for 30 days.</summary>
    public Task<SquareResponse<SearchTerminalActionsResponse>> SearchTerminalActionsAsync(SearchTerminalActionsRequest request, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TerminalApi.SearchTerminalActions(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>GetTerminalAction. Retrieves a Terminal action request by <c>action_id</c>. Terminal action requests are available for 30 days.</summary>
    public Task<SquareResponse<GetTerminalActionResponse>> GetTerminalActionAsync(string actionId, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TerminalApi.GetTerminalAction(actionId, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>CancelTerminalAction. Cancels a Terminal action request if the status of the request permits it.</summary>
    public Task<SquareResponse<CancelTerminalActionResponse>> CancelTerminalActionAsync(string actionId, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TerminalApi.CancelTerminalAction(actionId, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>DismissTerminalAction. Dismisses a Terminal action request if the status and type of the request permits it. See Link and Dismiss Actions for more details.</summary>
    public Task<SquareResponse<DismissTerminalActionResponse>> DismissTerminalActionAsync(string actionId, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TerminalApi.DismissTerminalAction(actionId, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>CreateTerminalCheckout. Creates a Terminal checkout request and sends it to the specified device to take a payment for the requested amount.</summary>
    public Task<SquareResponse<CreateTerminalCheckoutResponse>> CreateTerminalCheckoutAsync(CreateTerminalCheckoutRequest request, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TerminalApi.CreateTerminalCheckout(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>SearchTerminalCheckouts. Returns a filtered list of Terminal checkout requests created by the application making the request. Only Terminal checkout requests created for the merchant scoped to the OAuth token are returned. Terminal checkout requests are available for 30 days.</summary>
    public Task<SquareResponse<SearchTerminalCheckoutsResponse>> SearchTerminalCheckoutsAsync(SearchTerminalCheckoutsRequest request, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TerminalApi.SearchTerminalCheckouts(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>GetTerminalCheckout. Retrieves a Terminal checkout request by <c>checkout_id</c>. Terminal checkout requests are available for 30 days.</summary>
    public Task<SquareResponse<GetTerminalCheckoutResponse>> GetTerminalCheckoutAsync(string checkoutId, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TerminalApi.GetTerminalCheckout(checkoutId, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>CancelTerminalCheckout. Cancels a Terminal checkout request if the status of the request permits it.</summary>
    public Task<SquareResponse<CancelTerminalCheckoutResponse>> CancelTerminalCheckoutAsync(string checkoutId, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TerminalApi.CancelTerminalCheckout(checkoutId, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>DismissTerminalCheckout. Dismisses a Terminal checkout request if the status and type of the request permits it.</summary>
    public Task<SquareResponse<DismissTerminalCheckoutResponse>> DismissTerminalCheckoutAsync(string checkoutId, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TerminalApi.DismissTerminalCheckout(checkoutId, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>CreateTerminalRefund. Creates a request to refund an Interac payment completed on a Square Terminal. Refunds for Interac payments on a Square Terminal are supported only for Interac debit cards in Canada. Other refunds for Terminal payments should use the Refunds API. For more information, see Refunds API.</summary>
    public Task<SquareResponse<CreateTerminalRefundResponse>> CreateTerminalRefundAsync(CreateTerminalRefundRequest request, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TerminalApi.CreateTerminalRefund(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>SearchTerminalRefunds. Retrieves a filtered list of Interac Terminal refund requests created by the seller making the request. Terminal refund requests are available for 30 days.</summary>
    public Task<SquareResponse<SearchTerminalRefundsResponse>> SearchTerminalRefundsAsync(SearchTerminalRefundsRequest request, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TerminalApi.SearchTerminalRefunds(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>GetTerminalRefund. Retrieves an Interac Terminal refund object by ID. Terminal refund objects are available for 30 days.</summary>
    public Task<SquareResponse<GetTerminalRefundResponse>> GetTerminalRefundAsync(string terminalRefundId, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TerminalApi.GetTerminalRefund(terminalRefundId, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>CancelTerminalRefund. Cancels an Interac Terminal refund request by refund request ID if the status of the request permits it.</summary>
    public Task<SquareResponse<CancelTerminalRefundResponse>> CancelTerminalRefundAsync(string terminalRefundId, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TerminalApi.CancelTerminalRefund(terminalRefundId, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>DismissTerminalRefund. Dismisses a Terminal refund request if the status and type of the request permits it.</summary>
    public Task<SquareResponse<DismissTerminalRefundResponse>> DismissTerminalRefundAsync(string terminalRefundId, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TerminalApi.DismissTerminalRefund(terminalRefundId, _transport.Headers(requestOptions), cancellationToken));
}
