using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Square.Models;
using PaymentProviders.Api.Square.Transport;

namespace PaymentProviders.Api.Square.Services;

public sealed partial class BankAccountsService
{
    private readonly SquareTransport _transport;

    internal BankAccountsService(SquareTransport transport) => _transport = transport;

    /// <summary>ListBankAccounts. Returns a list of BankAccount objects linked to a Square account.</summary>
    public Task<SquareResponse<ListBankAccountsResponse>> ListAsync(BankAccountsListOptions? options = null, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.BankAccountsApi.List(SquareQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>CreateBankAccount. Store a bank account on file for a square account</summary>
    public Task<SquareResponse<CreateBankAccountResponse>> CreateAsync(CreateBankAccountRequest request, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.BankAccountsApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>GetBankAccountByV1Id. Returns details of a BankAccount identified by V1 bank account ID.</summary>
    public Task<SquareResponse<GetBankAccountByV1IdResponse>> GetByV1IdAsync(string v1BankAccountId, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.BankAccountsApi.GetByV1Id(v1BankAccountId, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>GetBankAccount. Retrieve details of a BankAccount bank account linked to a Square account.</summary>
    public Task<SquareResponse<GetBankAccountResponse>> GetAsync(string bankAccountId, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.BankAccountsApi.Get(bankAccountId, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>DisableBankAccount. Disable a bank account.</summary>
    public Task<SquareResponse<DisableBankAccountResponse>> DisableAsync(string bankAccountId, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.BankAccountsApi.Disable(bankAccountId, _transport.Headers(requestOptions), cancellationToken));
}
