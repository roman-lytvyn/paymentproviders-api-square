using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Square.Models;
using Refit;

namespace PaymentProviders.Api.Square.Services.Api;

internal interface ISquareBankAccountsApi
{
    [Get("/v2/bank-accounts")]
    Task<ApiResponse<ListBankAccountsResponse>> List([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2/bank-accounts")]
    Task<ApiResponse<CreateBankAccountResponse>> Create([Body] CreateBankAccountRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2/bank-accounts/by-v1-id/{v1BankAccountId}")]
    Task<ApiResponse<GetBankAccountByV1IdResponse>> GetByV1Id(string v1BankAccountId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2/bank-accounts/{bankAccountId}")]
    Task<ApiResponse<GetBankAccountResponse>> Get(string bankAccountId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2/bank-accounts/{bankAccountId}/disable")]
    Task<ApiResponse<DisableBankAccountResponse>> Disable(string bankAccountId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
