using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Square.Models;
using PaymentProviders.Api.Square.Transport;

namespace PaymentProviders.Api.Square.Services;

public sealed partial class CustomersService
{
    private readonly SquareTransport _transport;

    internal CustomersService(SquareTransport transport) => _transport = transport;

    /// <summary>ListCustomers. Lists customer profiles associated with a Square account. Under normal operating conditions, newly created or updated customer profiles become available for the listing operation in well under 30 seconds. Occasionally, propagation of the new or updated profiles can take closer to one minute or longer, especially during network incidents and outages.</summary>
    public Task<SquareResponse<ListCustomersResponse>> ListAsync(CustomersListOptions? options = null, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CustomersApi.List(SquareQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>CreateCustomer. Creates a new customer for a business. You must provide at least one of the following values in your request to this endpoint: - <c>given_name</c> - <c>family_name</c> - <c>company_name</c> - <c>email_address</c> - <c>phone_number</c></summary>
    public Task<SquareResponse<CreateCustomerResponse>> CreateAsync(CreateCustomerRequest request, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CustomersApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>BulkCreateCustomers. Creates multiple customer profiles for a business. This endpoint takes a map of individual create requests and returns a map of responses. You must provide at least one of the following values in each create request: - <c>given_name</c> - <c>family_name</c> - <c>company_name</c> - <c>email_address</c> - <c>phone_number</c></summary>
    public Task<SquareResponse<BulkCreateCustomersResponse>> BulkCreateAsync(BulkCreateCustomersRequest request, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CustomersApi.BulkCreate(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>BulkDeleteCustomers. Deletes multiple customer profiles. The endpoint takes a list of customer IDs and returns a map of responses.</summary>
    public Task<SquareResponse<BulkDeleteCustomersResponse>> BulkDeleteAsync(BulkDeleteCustomersRequest request, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CustomersApi.BulkDelete(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>BulkRetrieveCustomers. Retrieves multiple customer profiles. This endpoint takes a list of customer IDs and returns a map of responses.</summary>
    public Task<SquareResponse<BulkRetrieveCustomersResponse>> BulkRetrieveAsync(BulkRetrieveCustomersRequest request, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CustomersApi.BulkRetrieve(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>BulkUpdateCustomers. Updates multiple customer profiles. This endpoint takes a map of individual update requests and returns a map of responses.</summary>
    public Task<SquareResponse<BulkUpdateCustomersResponse>> BulkUpdateAsync(BulkUpdateCustomersRequest request, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CustomersApi.BulkUpdate(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>SearchCustomers. Searches the customer profiles associated with a Square account using one or more supported query filters. Calling <c>SearchCustomers</c> without any explicit query filter returns all customer profiles ordered alphabetically based on <c>given_name</c> and <c>family_name</c>. Under normal operating conditions, newly created or updated customer profiles become available for the search operation in well under 30 seconds. Occasionally, propagation of the new or updated profiles can take closer to one minute or longer, especially during network incidents and outages.</summary>
    public Task<SquareResponse<SearchCustomersResponse>> SearchAsync(SearchCustomersRequest request, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CustomersApi.Search(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>RetrieveCustomer. Returns details for a single customer.</summary>
    public Task<SquareResponse<RetrieveCustomerResponse>> RetrieveAsync(string customerId, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CustomersApi.Retrieve(customerId, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>UpdateCustomer. Updates a customer profile. This endpoint supports sparse updates, so only new or changed fields are required in the request. To add or update a field, specify the new value. To remove a field, specify <c>null</c>. To update a customer profile that was created by merging existing profiles, you must use the ID of the newly created profile.</summary>
    public Task<SquareResponse<UpdateCustomerResponse>> UpdateAsync(string customerId, UpdateCustomerRequest request, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CustomersApi.Update(customerId, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>DeleteCustomer. Deletes a customer profile from a business. To delete a customer profile that was created by merging existing profiles, you must use the ID of the newly created profile.</summary>
    public Task<SquareResponse<DeleteCustomerResponse>> DeleteAsync(string customerId, CustomersDeleteOptions? options = null, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CustomersApi.Delete(customerId, SquareQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>AddGroupToCustomer. Adds a group membership to a customer. The customer is identified by the <c>customer_id</c> value and the customer group is identified by the <c>group_id</c> value.</summary>
    public Task<SquareResponse<AddGroupToCustomerResponse>> AddGroupAsync(string customerId, string groupId, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CustomersApi.AddGroup(customerId, groupId, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>RemoveGroupFromCustomer. Removes a group membership from a customer. The customer is identified by the <c>customer_id</c> value and the customer group is identified by the <c>group_id</c> value.</summary>
    public Task<SquareResponse<RemoveGroupFromCustomerResponse>> RemoveGroupAsync(string customerId, string groupId, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CustomersApi.RemoveGroup(customerId, groupId, _transport.Headers(requestOptions), cancellationToken));
}
