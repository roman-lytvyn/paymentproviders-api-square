using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Square.Models;
using Refit;

namespace PaymentProviders.Api.Square.Services.Api;

internal interface ISquareTerminalApi
{
    [Post("/v2/terminals/actions")]
    Task<ApiResponse<CreateTerminalActionResponse>> CreateTerminalAction([Body] CreateTerminalActionRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2/terminals/actions/search")]
    Task<ApiResponse<SearchTerminalActionsResponse>> SearchTerminalActions([Body] SearchTerminalActionsRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2/terminals/actions/{actionId}")]
    Task<ApiResponse<GetTerminalActionResponse>> GetTerminalAction(string actionId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2/terminals/actions/{actionId}/cancel")]
    Task<ApiResponse<CancelTerminalActionResponse>> CancelTerminalAction(string actionId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2/terminals/actions/{actionId}/dismiss")]
    Task<ApiResponse<DismissTerminalActionResponse>> DismissTerminalAction(string actionId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2/terminals/checkouts")]
    Task<ApiResponse<CreateTerminalCheckoutResponse>> CreateTerminalCheckout([Body] CreateTerminalCheckoutRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2/terminals/checkouts/search")]
    Task<ApiResponse<SearchTerminalCheckoutsResponse>> SearchTerminalCheckouts([Body] SearchTerminalCheckoutsRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2/terminals/checkouts/{checkoutId}")]
    Task<ApiResponse<GetTerminalCheckoutResponse>> GetTerminalCheckout(string checkoutId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2/terminals/checkouts/{checkoutId}/cancel")]
    Task<ApiResponse<CancelTerminalCheckoutResponse>> CancelTerminalCheckout(string checkoutId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2/terminals/checkouts/{checkoutId}/dismiss")]
    Task<ApiResponse<DismissTerminalCheckoutResponse>> DismissTerminalCheckout(string checkoutId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2/terminals/refunds")]
    Task<ApiResponse<CreateTerminalRefundResponse>> CreateTerminalRefund([Body] CreateTerminalRefundRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2/terminals/refunds/search")]
    Task<ApiResponse<SearchTerminalRefundsResponse>> SearchTerminalRefunds([Body] SearchTerminalRefundsRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2/terminals/refunds/{terminalRefundId}")]
    Task<ApiResponse<GetTerminalRefundResponse>> GetTerminalRefund(string terminalRefundId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2/terminals/refunds/{terminalRefundId}/cancel")]
    Task<ApiResponse<CancelTerminalRefundResponse>> CancelTerminalRefund(string terminalRefundId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2/terminals/refunds/{terminalRefundId}/dismiss")]
    Task<ApiResponse<DismissTerminalRefundResponse>> DismissTerminalRefund(string terminalRefundId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
