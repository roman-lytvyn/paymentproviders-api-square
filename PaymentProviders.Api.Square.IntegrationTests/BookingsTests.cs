using Newtonsoft.Json.Linq;
using PaymentProviders.Api.Square.Models;

namespace PaymentProviders.Api.Square.IntegrationTests;

/// <summary>Booking profiles, appointments and their custom attributes.</summary>
public class BookingsTests : TestsBase
{
	[Test]
	public async Task Profiles_AreRead()
	{
		var bookings = Client.Bookings;
		var member = await Sandbox.TeamMemberAsync();
		var location = await Sandbox.LocationAsync();

		Answered(await bookings.RetrieveBusinessProfileAsync());
		Answered(await bookings.ListLocationProfilesAsync());
		Answered(await bookings.RetrieveLocationProfileAsync(location));
		Answered(await bookings.ListTeamMemberProfilesAsync());
		Answered(await bookings.RetrieveTeamMemberProfileAsync(member));
		Answered(await bookings.BulkRetrieveTeamMemberProfilesAsync(Body<BulkRetrieveTeamMemberBookingProfilesRequest>(new { team_member_ids = new[] { member } })));
	}

	[Test]
	public async Task Booking_IsMadeReadChangedAndCancelled()
	{
		var bookings = Client.Bookings;
		var location = await Sandbox.LocationAsync();
		var member = await Sandbox.TeamMemberAsync();
		var service = Json(await Client.Catalog.UpsertObjectAsync(Body<UpsertCatalogObjectRequest>(new
		{
			idempotency_key = Key(),
			@object = new
			{
				type = CatalogObjectType.Item,
				id = "#service",
				item_data = new
				{
					name = Unique("service"),
					product_type = CatalogItemProductType.AppointmentsService,
					variations = new[]
					{
						new
						{
							type = CatalogObjectType.ItemVariation,
							id = "#hour",
							item_variation_data = new { item_id = "#service", name = "Hour", pricing_type = CatalogPricingType.FixedPricing, price_money = Usd(5000), service_duration = 3600000, available_for_booking = true, team_member_ids = new[] { member } }
						}
					}
				}
			}
		})));
		Sandbox.CleanUpLater(() => Client.Catalog.DeleteObjectAsync((string)service.SelectToken("catalog_object.id")!));
		var variation = (string)service.SelectToken("catalog_object.item_data.variations[0].id")!;
		var version = (long)service.SelectToken("catalog_object.item_data.variations[0].version")!;
		var start = DateTime.UtcNow.Date.AddDays(3).AddHours(15).ToString("yyyy-MM-ddTHH:mm:ssZ");
		var segments = new[] { new { team_member_id = member, service_variation_id = variation, service_variation_version = version, duration_minutes = 60 } };

		Answered(await bookings.SearchAvailabilityAsync(Body<SearchAvailabilityRequest>(new
		{
			query = new
			{
				filter = new
				{
					start_at_range = new { start_at = start, end_at = DateTime.UtcNow.Date.AddDays(6).ToString("yyyy-MM-ddTHH:mm:ssZ") },
					location_id = location,
					segment_filters = new[] { new { service_variation_id = variation } }
				}
			}
		})));

		var created = await bookings.CreateAsync(Body<CreateBookingRequest>(new
		{
			idempotency_key = Key(),
			booking = new { location_id = location, customer_id = await Sandbox.CustomerAsync(), start_at = start, appointment_segments = segments }
		}));
		Answered(created);
		var booking = created.IsSuccess ? (JObject)Json(created)["booking"]! : null;
		var id = (string?)booking?["id"] ?? "missing";

		Answered(await bookings.ListAsync());
		Answered(await bookings.BulkRetrieveAsync(Body<BulkRetrieveBookingsRequest>(new { booking_ids = new[] { id } })));
		Found(await bookings.RetrieveAsync(id), booking != null);
		Answered(await bookings.UpdateAsync(id, Body<UpdateBookingRequest>(new { booking = new { version = (int?)booking?["version"] ?? 0, customer_note = "Changed" } })));
		await Attributes(id, booking != null);
		var current = booking != null ? (int)Json(await bookings.RetrieveAsync(id))["booking"]!["version"]! : 0;
		Answered(await bookings.CancelAsync(id, Body<CancelBookingRequest>(new { booking_version = current })));
	}

	private static async Task Attributes(string booking, bool exists)
	{
		var attributes = Client.BookingCustomAttributes;
		var key = Unique("attribute");
		var defined = await attributes.CreateDefinitionAsync(Body<CreateBookingCustomAttributeDefinitionRequest>(new { custom_attribute_definition = CustomAttributes.Definition(key) }));
		Answered(defined);
		try
		{
			Answered(await attributes.ListDefinitionsAsync());
			Answered(await attributes.RetrieveDefinitionAsync(key));
			Answered(await attributes.UpdateDefinitionAsync(key, Body<UpdateBookingCustomAttributeDefinitionRequest>(new { custom_attribute_definition = new { description = "Changed" } })));
			Answered(await attributes.UpsertAsync(booking, key, Body<UpsertBookingCustomAttributeRequest>(new { custom_attribute = new { value = "one" } })));
			Answered(await attributes.ListAsync(booking));
			Answered(await attributes.RetrieveAsync(booking, key));
			Answered(await attributes.DeleteAsync(booking, key));
			Answered(await attributes.BulkUpsertAsync(Body<BulkUpsertBookingCustomAttributesRequest>(new
			{
				values = new Dictionary<string, object> { ["one"] = new { booking_id = booking, custom_attribute = new { key, value = "two" } } }
			})));
			Answered(await attributes.BulkDeleteAsync(Body<BulkDeleteBookingCustomAttributesRequest>(new
			{
				values = new Dictionary<string, object> { ["one"] = new { booking_id = booking, key } }
			})));
		}
		finally
		{
			Answered(await attributes.DeleteDefinitionAsync(key));
		}
	}
}
