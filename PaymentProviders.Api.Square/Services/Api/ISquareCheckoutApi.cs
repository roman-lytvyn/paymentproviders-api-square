using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Square.Models;
using Refit;

namespace PaymentProviders.Api.Square.Services.Api;

internal interface ISquareCheckoutApi
{
    [Get("/v2/online-checkout/location-settings/{locationId}")]
    Task<ApiResponse<RetrieveLocationSettingsResponse>> RetrieveLocationSettings(string locationId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Put("/v2/online-checkout/location-settings/{locationId}")]
    Task<ApiResponse<UpdateLocationSettingsResponse>> UpdateLocationSettings(string locationId, [Body] UpdateLocationSettingsRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2/online-checkout/merchant-settings")]
    Task<ApiResponse<RetrieveMerchantSettingsResponse>> RetrieveMerchantSettings([HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Put("/v2/online-checkout/merchant-settings")]
    Task<ApiResponse<UpdateMerchantSettingsResponse>> UpdateMerchantSettings([Body] UpdateMerchantSettingsRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2/online-checkout/payment-links")]
    Task<ApiResponse<ListPaymentLinksResponse>> ListPaymentLinks([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2/online-checkout/payment-links")]
    Task<ApiResponse<CreatePaymentLinkResponse>> CreatePaymentLink([Body] CreatePaymentLinkRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2/online-checkout/payment-links/{id}")]
    Task<ApiResponse<RetrievePaymentLinkResponse>> RetrievePaymentLink(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Put("/v2/online-checkout/payment-links/{id}")]
    Task<ApiResponse<UpdatePaymentLinkResponse>> UpdatePaymentLink(string id, [Body] UpdatePaymentLinkRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Delete("/v2/online-checkout/payment-links/{id}")]
    Task<ApiResponse<DeletePaymentLinkResponse>> DeletePaymentLink(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
