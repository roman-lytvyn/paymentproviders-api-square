using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Square.Models;
using PaymentProviders.Api.Square.Transport;

namespace PaymentProviders.Api.Square.Services;

public sealed partial class DevicesService
{
    private readonly SquareTransport _transport;

    internal DevicesService(SquareTransport transport) => _transport = transport;

    /// <summary>ListDevices. List devices associated with the merchant. Currently, only Terminal API devices are supported.</summary>
    public Task<SquareResponse<ListDevicesResponse>> ListAsync(DevicesListOptions? options = null, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.DevicesApi.List(SquareQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>ListDeviceCodes. Lists all DeviceCodes associated with the merchant.</summary>
    public Task<SquareResponse<ListDeviceCodesResponse>> ListDeviceCodesAsync(DevicesListDeviceCodesOptions? options = null, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.DevicesApi.ListDeviceCodes(SquareQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>CreateDeviceCode. Creates a DeviceCode that can be used to login to a Square Terminal device to enter the connected terminal mode.</summary>
    public Task<SquareResponse<CreateDeviceCodeResponse>> CreateDeviceCodeAsync(CreateDeviceCodeRequest request, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.DevicesApi.CreateDeviceCode(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>GetDeviceCode. Retrieves DeviceCode with the associated ID.</summary>
    public Task<SquareResponse<GetDeviceCodeResponse>> GetDeviceCodeAsync(string id, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.DevicesApi.GetDeviceCode(id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>GetDevice. Retrieves Device with the associated <c>device_id</c>.</summary>
    public Task<SquareResponse<GetDeviceResponse>> GetAsync(string deviceId, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.DevicesApi.Get(deviceId, _transport.Headers(requestOptions), cancellationToken));
}
