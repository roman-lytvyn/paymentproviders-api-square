using System.Net;
using System.Text;
using PaymentProviders.Api.Square.Models;

namespace PaymentProviders.Api.Square.UnitTests;

public class RequestTests
{
	[Test]
	public async Task CallsProductionWhenAsked()
	{
		var stub = new StubHandler();
		var square = new SquareApiClient(
			new SquareApiSettings { AccessToken = "test-token", Environment = SquareEnvironment.Production }, innerHandler: stub);

		await square.Payments.GetAsync("pay_1");

		Assert.That(stub.Requests[0].RequestUri!.AbsoluteUri, Is.EqualTo("https://connect.squareup.com/v2/payments/pay_1"));
	}

	[Test]
	public async Task SendsTheBodyUnderSquareNames()
	{
		var stub = new StubHandler();

		await stub.Client().Customers.CreateAsync(new CreateCustomerRequest { EmailAddress = "jane.doe@example.com" });

		Assert.That(stub.Bodies[0], Is.EqualTo("""{"email_address":"jane.doe@example.com"}"""));
	}

	[Test]
	public async Task ReplacesTheAuthorizationOfASingleCall()
	{
		var stub = new StubHandler();

		await stub.Client().OAuth.RevokeTokenAsync(new RevokeTokenRequest { ClientId = "app" },
			new SquareRequestOptions { Authorization = "Client app-secret" });

		Assert.That(stub.Requests[0].Headers.GetValues("Authorization"), Is.EqualTo(new[] { "Client app-secret" }));
	}

	[Test]
	public async Task UploadsAFileWithItsDescription()
	{
		var stub = new StubHandler(_ => StubHandler.Json(HttpStatusCode.OK, "{}"));
		using var content = new MemoryStream(Encoding.UTF8.GetBytes("file"));

		var response = await stub.Client().Disputes.CreateEvidenceFileAsync("dsp_1",
			new CreateDisputeEvidenceFileRequest { IdempotencyKey = "key-1" }, new SquareFile(content, "receipt.pdf"));

		Assert.That(response.IsSuccess, Is.True);
		TestClient.AssertSignedIn(stub.Requests[0]);
		Assert.That(stub.Requests[0].RequestUri!.AbsolutePath, Is.EqualTo("/v2/disputes/dsp_1/evidence-files"));
		Assert.That(stub.ContentTypes[0], Does.StartWith("multipart/form-data"));
		Assert.That(stub.Bodies[0], Does.Contain("name=request"));
		Assert.That(stub.Bodies[0], Does.Contain("""{"idempotency_key":"key-1"}"""));
		Assert.That(stub.Bodies[0], Does.Contain("name=image_file; filename=receipt.pdf"));
		Assert.That(stub.Bodies[0], Does.Contain("Content-Type: application/pdf"));
	}
}
