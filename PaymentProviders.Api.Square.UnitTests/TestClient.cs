namespace PaymentProviders.Api.Square.UnitTests;

public static class TestClient
{
	public static SquareApiClient Client(this StubHandler stub) =>
		new(new SquareApiSettings { AccessToken = "test-token" }, innerHandler: stub);

	public static void AssertSignedIn(HttpRequestMessage request)
	{
		Assert.That(request.Headers.Authorization!.ToString(), Is.EqualTo("Bearer test-token"));
		Assert.That(request.Headers.GetValues("Square-Version"), Is.EqualTo(new[] { "2026-11-18" }));
		Assert.That(request.RequestUri!.Host, Is.EqualTo("connect.squareupsandbox.com"));
	}
}
