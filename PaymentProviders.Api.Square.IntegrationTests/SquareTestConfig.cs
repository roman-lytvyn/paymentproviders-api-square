namespace PaymentProviders.Api.Square.IntegrationTests;

/// <summary>The sandbox access token, from <c>SQUARE_ACCESS_TOKEN</c> or from <c>key.txt</c> next to the tests.</summary>
public static class SquareTestConfig
{
	public static string? AccessToken { get; } = Read();

	private static string? Read()
	{
		var value = Environment.GetEnvironmentVariable("SQUARE_ACCESS_TOKEN");
		var file = Path.Combine(AppContext.BaseDirectory, "key.txt");
		if (string.IsNullOrWhiteSpace(value) && File.Exists(file))
			value = File.ReadAllText(file);
		return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
	}
}
