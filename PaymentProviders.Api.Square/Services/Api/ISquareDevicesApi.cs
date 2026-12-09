using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Square.Models;
using Refit;

namespace PaymentProviders.Api.Square.Services.Api;

internal interface ISquareDevicesApi
{
    [Get("/v2/devices")]
    Task<ApiResponse<ListDevicesResponse>> List([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2/devices/codes")]
    Task<ApiResponse<ListDeviceCodesResponse>> ListDeviceCodes([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2/devices/codes")]
    Task<ApiResponse<CreateDeviceCodeResponse>> CreateDeviceCode([Body] CreateDeviceCodeRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2/devices/codes/{id}")]
    Task<ApiResponse<GetDeviceCodeResponse>> GetDeviceCode(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2/devices/{deviceId}")]
    Task<ApiResponse<GetDeviceResponse>> Get(string deviceId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
