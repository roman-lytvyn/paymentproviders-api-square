using System.Net;
using Newtonsoft.Json.Linq;
using PaymentProviders.Api.Square.Models;

namespace PaymentProviders.Api.Square.IntegrationTests;

public class SubscriptionsTests : TestsBase
{
	private static async Task<string> PlanVariationAsync()
	{
		var plan = Get(await Client.Catalog.UpsertObjectAsync(Body<UpsertCatalogObjectRequest>(new
		{
			idempotency_key = Key(),
			@object = new { type = CatalogObjectType.SubscriptionPlan, id = "#plan", subscription_plan_data = new { name = Unique("plan"), all_items = false } }
		})), "catalog_object.id");
		Sandbox.CleanUpLater(() => Client.Catalog.DeleteObjectAsync(plan));

		return Get(await Client.Catalog.UpsertObjectAsync(Body<UpsertCatalogObjectRequest>(new
		{
			idempotency_key = Key(),
			@object = new
			{
				type = CatalogObjectType.SubscriptionPlanVariation,
				id = "#variation",
				subscription_plan_variation_data = new
				{
					name = Unique("monthly"),
					subscription_plan_id = plan,
					phases = new[] { new { cadence = SubscriptionCadence.Monthly, ordinal = 0, pricing = new { type = SubscriptionPricingType.Static, price_money = Usd(500) } } }
				}
			}
		})), "catalog_object.id");
	}

	[Test]
	public async Task Subscription_GoesThroughItsLifeCycle()
	{
		var subscriptions = Client.Subscriptions;
		var (first, second) = (await PlanVariationAsync(), await PlanVariationAsync());
		var location = await Sandbox.LocationAsync();
		var created = Json(await subscriptions.CreateAsync(Body<CreateSubscriptionRequest>(new
		{
			idempotency_key = Key(),
			location_id = location,
			plan_variation_id = first,
			customer_id = await Sandbox.CustomerAsync(),
			card_id = await Sandbox.CardAsync()
		})));
		var id = (string)created.SelectToken("subscription.id")!;

		Ok(await subscriptions.RetrieveAsync(id));
		Ok(await subscriptions.SearchAsync(Body<SearchSubscriptionsRequest>(new { limit = 5 })));
		Ok(await subscriptions.ListEventsAsync(id));
		Answered(await subscriptions.UpdateAsync(id, Body<UpdateSubscriptionRequest>(new { subscription = new { tax_percentage = "5" } })));

		// The sandbox deactivates the subscription within seconds, so these are refused.
		Answered(await subscriptions.ChangeBillingAnchorDateAsync(id, Body<ChangeBillingAnchorDateRequest>(new { monthly_billing_anchor_date = 15 })));
		Answered(await subscriptions.PauseAsync(id, Body<PauseSubscriptionRequest>(new { })));
		Answered(await subscriptions.ResumeAsync(id, Body<ResumeSubscriptionRequest>(new { })));
		Answered(await subscriptions.SwapPlanAsync(id, Body<SwapPlanRequest>(new { new_plan_variation_id = second })));
		var bulk = await subscriptions.BulkSwapPlanAsync(Body<BulkSwapPlanRequest>(new { new_plan_variation_id = second, old_plan_variation_id = first, location_id = location }));
		if (!bulk.IsSuccess)
			Refused(bulk, HttpStatusCode.InternalServerError, HttpStatusCode.BadRequest);

		var cancelled = await subscriptions.CancelAsync(id);
		var action = cancelled.IsSuccess ? (string?)Json(cancelled).SelectToken("actions[0].id") : null;
		Ok(cancelled);
		Answered(await subscriptions.DeleteActionAsync(id, action ?? "missing"));
	}
}
