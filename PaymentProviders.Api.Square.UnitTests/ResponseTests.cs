using PaymentProviders.Api.Square.Models;
using System.Net;

namespace PaymentProviders.Api.Square.UnitTests;

public class ResponseTests
{
	[Test]
	public async Task ReadsTheResult()
	{
		var stub = new StubHandler(_ => StubHandler.Json(HttpStatusCode.OK,
			"""{"payment":{"id":"pay_1","created_at":"2026-01-02T03:04:05.123Z","amount_money":{"amount":100,"currency":"USD"}}}"""));

		var response = await stub.Client().Payments.GetAsync("pay_1");

		Assert.That(response.IsSuccess, Is.True);
		Assert.That(response.Value!.Payment!.Id, Is.EqualTo("pay_1"));
		Assert.That(response.Value.Payment.AmountMoney!.Amount, Is.EqualTo(100));
		Assert.That(response.Value.Payment.CreatedAt, Is.EqualTo("2026-01-02T03:04:05.123Z"));
	}

	[Test]
	public async Task KeepsTheReferenceOfASchema()
	{
		var stub = new StubHandler(_ => StubHandler.Json(HttpStatusCode.OK,
			"""{"custom_attribute_definition":{"key":"color","schema":{"$ref":"https://example.com/schemas/String"}}}"""));

		var response = await stub.Client().CustomerCustomAttributes.RetrieveDefinitionAsync("color");

		Assert.That(response.Value!.CustomAttributeDefinition!.Schema!.Keys, Does.Contain("$ref"));
	}

	[Test]
	public async Task ReportsTheErrorWithoutThrowing()
	{
		var stub = new StubHandler(_ => StubHandler.Json(HttpStatusCode.NotFound,
			"""{"errors":[{"category":"INVALID_REQUEST_ERROR","code":"NOT_FOUND","detail":"Could not find payment.","field":"payment_id"}]}"""));

		var response = await stub.Client().Payments.GetAsync("pay_1");

		Assert.That(response.IsSuccess, Is.False);
		Assert.That(response.Value, Is.Null);
		Assert.That(response.Error!.Errors[0].Code, Is.EqualTo(ErrorCode.NotFound));
		Assert.That(response.Error.ToString(), Is.EqualTo("NOT_FOUND payment_id Could not find payment."));
	}

	[Test]
	public async Task KeepsTheTextOfAnUnexpectedError()
	{
		var stub = new StubHandler(_ => new HttpResponseMessage(HttpStatusCode.BadGateway) { Content = new StringContent("upstream") });

		var response = await stub.Client().Payments.GetAsync("pay_1");

		Assert.That(response.Error!.Errors[0].Detail, Is.EqualTo("upstream"));
	}
}
