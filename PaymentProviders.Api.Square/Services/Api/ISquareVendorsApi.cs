using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Square.Models;
using Refit;

namespace PaymentProviders.Api.Square.Services.Api;

internal interface ISquareVendorsApi
{
    [Post("/v2/vendors/bulk-create")]
    Task<ApiResponse<BulkCreateVendorsResponse>> BulkCreate([Body] BulkCreateVendorsRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2/vendors/bulk-retrieve")]
    Task<ApiResponse<BulkRetrieveVendorsResponse>> BulkRetrieve([Body] BulkRetrieveVendorsRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Put("/v2/vendors/bulk-update")]
    Task<ApiResponse<BulkUpdateVendorsResponse>> BulkUpdate([Body] BulkUpdateVendorsRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2/vendors/create")]
    Task<ApiResponse<CreateVendorResponse>> Create([Body] CreateVendorRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2/vendors/search")]
    Task<ApiResponse<SearchVendorsResponse>> Search([Body] SearchVendorsRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2/vendors/{vendorId}")]
    Task<ApiResponse<RetrieveVendorResponse>> Retrieve(string vendorId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Put("/v2/vendors/{vendorId}")]
    Task<ApiResponse<UpdateVendorResponse>> Update(string vendorId, [Body] UpdateVendorRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
