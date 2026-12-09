using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Square.Models;
using PaymentProviders.Api.Square.Transport;

namespace PaymentProviders.Api.Square.Services;

public sealed partial class VendorsService
{
    private readonly SquareTransport _transport;

    internal VendorsService(SquareTransport transport) => _transport = transport;

    /// <summary>BulkCreateVendors. Creates one or more Vendor objects to represent suppliers to a seller.</summary>
    public Task<SquareResponse<BulkCreateVendorsResponse>> BulkCreateAsync(BulkCreateVendorsRequest request, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.VendorsApi.BulkCreate(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>BulkRetrieveVendors. Retrieves one or more vendors of specified Vendor IDs.</summary>
    public Task<SquareResponse<BulkRetrieveVendorsResponse>> BulkRetrieveAsync(BulkRetrieveVendorsRequest request, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.VendorsApi.BulkRetrieve(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>BulkUpdateVendors. Updates one or more of existing Vendor objects as suppliers to a seller.</summary>
    public Task<SquareResponse<BulkUpdateVendorsResponse>> BulkUpdateAsync(BulkUpdateVendorsRequest request, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.VendorsApi.BulkUpdate(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>CreateVendor. Creates a single Vendor object to represent a supplier to a seller.</summary>
    public Task<SquareResponse<CreateVendorResponse>> CreateAsync(CreateVendorRequest request, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.VendorsApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>SearchVendors. Searches for vendors using a filter against supported Vendor properties and a supported sorter.</summary>
    public Task<SquareResponse<SearchVendorsResponse>> SearchAsync(SearchVendorsRequest request, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.VendorsApi.Search(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>RetrieveVendor. Retrieves the vendor of a specified Vendor ID.</summary>
    public Task<SquareResponse<RetrieveVendorResponse>> RetrieveAsync(string vendorId, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.VendorsApi.Retrieve(vendorId, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>UpdateVendor. Updates an existing Vendor object as a supplier to a seller.</summary>
    public Task<SquareResponse<UpdateVendorResponse>> UpdateAsync(string vendorId, UpdateVendorRequest request, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.VendorsApi.Update(vendorId, request, _transport.Headers(requestOptions), cancellationToken));
}
