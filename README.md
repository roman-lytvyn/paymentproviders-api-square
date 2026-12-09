# Square API client for .NET

[![pipeline status](https://img.shields.io/gitlab/pipeline-status/payments%2Fapi%2Fsquare?gitlab_url=https%3A%2F%2Fgit.lytvyn.org&branch=main)](https://git.lytvyn.org/payments/api/square/-/pipelines)
[![coverage](https://img.shields.io/gitlab/pipeline-coverage/payments%2Fapi%2Fsquare?gitlab_url=https%3A%2F%2Fgit.lytvyn.org&branch=main)](https://git.lytvyn.org/payments/api/square/-/pipelines)
[![endpoints](https://img.shields.io/endpoint?url=https%3A%2F%2Fgit.lytvyn.org%2Fapi%2Fv4%2Fprojects%2Fpayments%252Fapi%252Fsquare%2Fjobs%2Fartifacts%2Fmain%2Fraw%2FTestResults%2Fendpoints.json%3Fjob%3Dintegration-tests)](https://git.lytvyn.org/payments/api/square/-/jobs/artifacts/main/raw/TestResults/endpoints.txt?job=integration-tests)
[![NuGet version](https://img.shields.io/nuget/v/PaymentProviders.Api.Square)](https://www.nuget.org/packages/PaymentProviders.Api.Square)
[![NuGet downloads](https://img.shields.io/nuget/dt/PaymentProviders.Api.Square)](https://www.nuget.org/packages/PaymentProviders.Api.Square)
[![license: MIT](https://img.shields.io/badge/license-MIT-blue)](https://git.lytvyn.org/payments/api/square/-/blob/main/LICENSE)

A typed client for the [Square API](https://developer.squareup.com/reference/square): payments and refunds,
checkout links, orders, catalog, inventory, customers and cards on file, invoices, subscriptions, disputes, bookings,
team and labor, loyalty, gift cards and webhook subscriptions.

- **One access token.** Give it the token and call the API.
- **No exceptions for API errors.** Every call returns a response that holds either the result or Square's errors.
- **Runs almost anywhere.** Targets `netstandard2.0` and `net10.0`.

## Installation

```shell
dotnet add package PaymentProviders.Api.Square
```

## Quick start

Take an access token from your application in the [Square Developer Console](https://developer.squareup.com/apps) (sandbox and production tokens are on its Credentials page), then create a payment link:

```csharp
using PaymentProviders.Api.Square;
using PaymentProviders.Api.Square.Models;

var square = SquareApiClient.Create(accessToken); // sandbox

var link = await square.Checkout.CreatePaymentLinkAsync(new CreatePaymentLinkRequest
{
    IdempotencyKey = Guid.NewGuid().ToString(),
    QuickPay = new QuickPay
    {
        Name = "Order 1001",
        PriceMoney = new Money { Amount = 4200, Currency = Currency.Usd }, // in minor units: 42.00 USD
        LocationId = locationId
    }
});

if (link.IsSuccess)
    Console.WriteLine($"Send the buyer to {link.Value!.PaymentLink!.Url}");
```

The sandbox is the default. For real payments pass the environment:
`SquareApiClient.Create(accessToken, SquareEnvironment.Production)`.

## Common tasks

### Charge a card or a wallet

`sourceId` is the token your page or app gets from Square's payment form.

```csharp
var payment = await square.Payments.CreateAsync(new CreatePaymentRequest
{
    SourceId = sourceId,
    IdempotencyKey = $"order-{orderNumber}",
    AmountMoney = new Money { Amount = 4200, Currency = Currency.Usd }
});
```

### Check whether a payment is completed

```csharp
var payment = await square.Payments.GetAsync(paymentId);

if (payment.Value?.Payment?.Status == PaymentStatus.Completed)
    Console.WriteLine("Paid");
```

### Hold the money and take it later

```csharp
var held = await square.Payments.CreateAsync(new CreatePaymentRequest
{
    SourceId = sourceId,
    IdempotencyKey = $"order-{orderNumber}",
    AmountMoney = new Money { Amount = 4200, Currency = Currency.Usd },
    Autocomplete = false
});

// later
await square.Payments.CompleteAsync(held.Value!.Payment!.Id!, new CompletePaymentRequest());
```

### Refund a payment

```csharp
var refund = await square.Refunds.RefundPaymentAsync(new RefundPaymentRequest
{
    IdempotencyKey = $"refund-{orderNumber}",
    PaymentId = paymentId,
    AmountMoney = new Money { Amount = 500, Currency = Currency.Usd }
});
```

### Go through a list page by page

```csharp
var options = new CustomersListOptions { Limit = 50 };
do
{
    var page = await square.Customers.ListAsync(options);
    if (!page.IsSuccess)
        break;

    foreach (var customer in page.Value!.Customers ?? new())
        Console.WriteLine(customer.EmailAddress);

    options.Cursor = page.Value.Cursor;
} while (options.Cursor != null);
```

### Send evidence for a dispute

```csharp
using var receipt = File.OpenRead("receipt.pdf");

await square.Disputes.CreateEvidenceFileAsync(disputeId,
    new CreateDisputeEvidenceFileRequest { IdempotencyKey = $"evidence-{orderNumber}" },
    new SquareFile(receipt, "receipt.pdf"));

await square.Disputes.SubmitEvidenceAsync(disputeId);
```

### Work on behalf of a seller

Create one client for the seller's OAuth access token, or send it with a single call:

```csharp
var locations = await square.Locations.ListAsync(
    new SquareRequestOptions { Authorization = $"Bearer {sellerAccessToken}" });
```

`OAuth.RevokeTokenAsync` takes the application secret the same way: `Authorization = $"Client {applicationSecret}"`.

## Handling responses

Calls return `SquareResponse<T>`.

| Member | Meaning |
|---|---|
| `IsSuccess` | `true` when Square accepted the request |
| `StatusCode` | HTTP status code of the answer |
| `Value` | the result, `null` when the call failed |
| `Error` | what Square reported, `null` when the call succeeded |

```csharp
var response = await square.Payments.GetAsync(paymentId);

if (!response.IsSuccess)
    foreach (var error in response.Error!.Errors)
        Console.WriteLine($"{response.StatusCode}: {error.Code} {error.Detail}");
```

## Cancellation and client settings

Every call takes an optional `CancellationToken`:

```csharp
using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(5));

var payment = await square.Payments.GetAsync(paymentId, cancellationToken: timeout.Token);
```

The request timeout and the API version are settings. The third argument of the constructor takes your own
`HttpMessageHandler`, for example for a proxy:

```csharp
var square = new SquareApiClient(new SquareApiSettings
{
    AccessToken = accessToken,
    Environment = SquareEnvironment.Production,
    Timeout = TimeSpan.FromSeconds(30)
}, innerHandler: new HttpClientHandler { Proxy = proxy });
```

## Webhooks

Create a webhook subscription in the Developer Console or with `WebhookSubscriptions.CreateAsync`, keep its signature
key and check the signature on the **raw** request body before trusting a notification. The verifier also needs the
notification URL exactly as the subscription has it:

```csharp
using PaymentProviders.Api.Square.Webhooks;

var verifier = new SquareWebhookVerifier(signatureKey, "https://example.com/square/events");

app.MapPost("/square/events", async (HttpRequest request) =>
{
    var body = await new StreamReader(request.Body).ReadToEndAsync();

    if (!verifier.Verify(request.Headers["x-square-hmacsha256-signature"], body))
        return Results.BadRequest();

    var notification = SquareWebhookVerifier.Parse(body);

    if (notification.Type == SquareEventType.PaymentUpdated)
    {
        // handle notification.Data
    }

    return Results.Ok();
});
```

## Logging

Implement [`IApiLogger`](https://git.lytvyn.org/payments/api/core/-/blob/main/PaymentProviders.Api.Core/IApiLogger.cs)
to see every request and response:

```csharp
using PaymentProviders.Api.Core;

public class ConsoleApiLogger : IApiLogger
{
    public Task LogAsync(ApiLogItem item)
    {
        Console.WriteLine($"{item.Request?.Method} {item.Request?.Uri} -> {(int?)item.Response?.StatusCode} in {item.Duration.TotalMilliseconds:F0} ms");
        return Task.CompletedTask;
    }
}
```

```csharp
var square = new SquareApiClient(new SquareApiSettings { AccessToken = accessToken }, new ConsoleApiLogger());
```

> **Careful:** headers and bodies contain your access token, card data and personal data. Do not write them to logs as they
> are.

## Running the tests

The unit tests need no Square account:

```
dotnet test PaymentProviders.Api.Square.UnitTests
```

The integration tests call the Square sandbox. Put a sandbox access token into the `SQUARE_ACCESS_TOKEN` environment
variable (or into a `key.txt` file in the integration test project) and run:

```
dotnet test PaymentProviders.Api.Square.IntegrationTests
```

Without it these tests are skipped. They create test data in the sandbox account, including a second location that stays
there, because Square cannot delete locations.

A run also writes `endpoints.txt` next to the test assembly: every endpoint of the client, marked as successful, as
refused by the sandbox or as not called, with the reason listed in `SandboxLimits.cs`. The pipeline fails on an endpoint
without a result or a reason.

## License

[MIT](https://git.lytvyn.org/payments/api/square/-/blob/main/LICENSE)
