using Newtonsoft.Json.Linq;
using PaymentProviders.Api.Square.Models;
using static PaymentProviders.Api.Square.IntegrationTests.TestsBase;

namespace PaymentProviders.Api.Square.IntegrationTests;

/// <summary>Entities several tests build on, created once per run, and the clean up at its end.</summary>
public static class Sandbox
{
	private static readonly Dictionary<string, Task<string>> Cache = new();
	private static readonly Stack<Func<Task>> Cleanups = new();

	private static Task<string> Once(string key, Func<Task<string>> create) =>
		Cache.TryGetValue(key, out var existing) ? existing : Cache[key] = create();

	public static void CleanUpLater(Func<Task> cleanUp) => Cleanups.Push(cleanUp);

	public static async Task CleanUpAsync()
	{
		while (Cleanups.Count > 0)
			await Cleanups.Pop()();
	}

	public static Task<string> LocationAsync() => Once("location", async () =>
		(string)Json(await Client.Locations.ListAsync()).SelectTokens("locations[*]").First(l => (string?)l["status"] == LocationStatus.Active)["id"]!);

	/// <summary>A second active location, kept between runs because Square cannot delete locations.</summary>
	public static Task<string> SecondLocationAsync() => Once("second-location", async () =>
	{
		const string name = "Integration test location";
		var existing = Json(await Client.Locations.ListAsync()).SelectTokens("locations[*]").FirstOrDefault(l => (string?)l["name"] == name);
		return (string?)existing?["id"] ?? Get(await Client.Locations.CreateAsync(Body<CreateLocationRequest>(new
		{
			location = new { name, address = new { address_line_1 = "1 Example Street", locality = "New York", administrative_district_level_1 = "NY", postal_code = "10001", country = Country.Us } }
		})), "location.id");
	});

	public static Task<string> MerchantAsync() => Once("merchant", async () => Get(await Client.Merchants.ListAsync(), "merchant[0].id"));

	public static Task<string> CustomerAsync() => Once("customer", CreateCustomerAsync);

	public static async Task<string> CreateCustomerAsync()
	{
		var id = Get(await Client.Customers.CreateAsync(Body<CreateCustomerRequest>(new
		{
			idempotency_key = Key(),
			given_name = "Jane",
			family_name = "Doe",
			email_address = Email(),
			address = new { address_line_1 = "1 Example Street", locality = "New York", administrative_district_level_1 = "NY", postal_code = "10001", country = Country.Us }
		})), "customer.id");
		CleanUpLater(() => Client.Customers.DeleteAsync(id));
		return id;
	}

	/// <summary>A card on file of <see cref="CustomerAsync"/>, made from the sandbox card nonce.</summary>
	public static Task<string> CardAsync() => Once("card", async () =>
	{
		var id = Get(await Client.Cards.CreateAsync(Body<CreateCardRequest>(new
		{
			idempotency_key = Key(),
			source_id = "cnon:card-nonce-ok",
			card = new { customer_id = await CustomerAsync() }
		})), "card.id");
		CleanUpLater(() => Client.Cards.DisableAsync(id));
		return id;
	});

	/// <summary>An item with one variation, and the ID of each.</summary>
	public static async Task<(string Item, string Variation)> CreateItemAsync(long cents = 500, bool trackInventory = true)
	{
		var response = Json(await Client.Catalog.UpsertObjectAsync(Body<UpsertCatalogObjectRequest>(new
		{
			idempotency_key = Key(),
			@object = new
			{
				type = CatalogObjectType.Item,
				id = "#item",
				item_data = new
				{
					name = Unique("item"),
					variations = new[]
					{
						new
						{
							type = CatalogObjectType.ItemVariation,
							id = "#variation",
							item_variation_data = new { item_id = "#item", name = "Regular", pricing_type = CatalogPricingType.FixedPricing, price_money = Usd(cents), track_inventory = trackInventory }
						}
					}
				}
			}
		})));
		var item = (string)response.SelectToken("catalog_object.id")!;
		CleanUpLater(() => Client.Catalog.DeleteObjectAsync(item));
		return (item, (string)response.SelectToken("catalog_object.item_data.variations[0].id")!);
	}

	public static Task<string> VariationAsync() => Once("variation", async () => (await CreateItemAsync()).Variation);

	public static async Task<JObject> CreateOrderAsync(string? customer = null, long cents = 500) =>
		Json(await Client.Orders.CreateAsync(Body<CreateOrderRequest>(new
		{
			idempotency_key = Key(),
			order = new
			{
				location_id = await LocationAsync(),
				customer_id = customer,
				line_items = new[] { new { name = "Test line", quantity = "1", base_price_money = Usd(cents) } }
			}
		})));

	/// <summary>A card payment with the sandbox nonce, completed unless asked otherwise.</summary>
	public static async Task<string> PayAsync(long cents = 500, bool complete = true) =>
		Get(await Client.Payments.CreateAsync(Body<CreatePaymentRequest>(new
		{
			idempotency_key = Key(),
			source_id = "cnon:card-nonce-ok",
			amount_money = Usd(cents),
			location_id = await LocationAsync(),
			autocomplete = complete
		})), "payment.id");

	public static Task<string> TeamMemberAsync() => Once("team-member", async () =>
	{
		var id = Get(await Client.Team.CreateTeamMemberAsync(Body<CreateTeamMemberRequest>(new
		{
			idempotency_key = Key(),
			team_member = new { given_name = "Jane", family_name = "Doe", email_address = Email(), assigned_locations = new { assignment_type = TeamMemberAssignedLocationsAssignmentType.AllCurrentAndFutureLocations } }
		})), "team_member.id");
		CleanUpLater(() => Client.Team.UpdateTeamMemberAsync(id, Body<UpdateTeamMemberRequest>(new { team_member = new { status = TeamMemberStatus.Inactive } })));
		return id;
	});
}

[SetUpFixture]
public class SandboxCleanUp
{
	[OneTimeTearDown]
	public Task CleanUp() => Sandbox.CleanUpAsync();
}
