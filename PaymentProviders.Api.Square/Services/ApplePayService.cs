using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Square.Models;
using PaymentProviders.Api.Square.Transport;

namespace PaymentProviders.Api.Square.Services;

public sealed partial class ApplePayService
{
    private readonly SquareTransport _transport;

    internal ApplePayService(SquareTransport transport) => _transport = transport;

    /// <summary>RegisterDomain. Activates a domain for use with Apple Pay on the Web and Square. A validation is performed on this domain by Apple to ensure that it is properly set up as an Apple Pay enabled domain. This endpoint provides an easy way for platform developers to bulk activate Apple Pay on the Web with Square for merchants using their platform. Note: You will need to host a valid domain verification file on your domain to support Apple Pay. The current version of this file is always available at https://app.squareup.com/digital-wallets/apple-pay/apple-developer-merchantid-domain-association, and should be hosted at <c>.well_known/apple-developer-merchantid-domain-association</c> on your domain. This file is subject to change; we strongly recommend checking for updates regularly and avoiding long-lived caches that might not keep in sync with the correct file version. To learn more about the Web Payments SDK and how to add Apple Pay, see Take an Apple Pay Payment.</summary>
    public Task<SquareResponse<RegisterDomainResponse>> RegisterDomainAsync(RegisterDomainRequest request, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.ApplePayApi.RegisterDomain(request, _transport.Headers(requestOptions), cancellationToken));
}
