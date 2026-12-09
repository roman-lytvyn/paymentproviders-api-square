using System.Net;
using Newtonsoft.Json.Linq;
using PaymentProviders.Api.Square.Models;

namespace PaymentProviders.Api.Square.IntegrationTests;

/// <summary>Needs a loyalty program, which a seller sets up in the Square Dashboard; skipped without one.</summary>
public class LoyaltyTests : TestsBase
{
	[Test]
	public async Task Account_CollectsAndSpendsPoints()
	{
		var loyalty = Client.Loyalty;
		var found = await loyalty.RetrieveLoyaltyProgramAsync("main");
		if (found.StatusCode == HttpStatusCode.NotFound)
			Assert.Ignore("The account has no loyalty program.");
		var program = (JObject)Json(found)["program"]!;
		var id = (string)program["id"]!;
		var location = await Sandbox.LocationAsync();
		var phone = $"+1425555{Random.Shared.Next(1000, 9999)}";

		var account = Get(await loyalty.CreateLoyaltyAccountAsync(Body<CreateLoyaltyAccountRequest>(new { idempotency_key = Key(), loyalty_account = new { program_id = id, mapping = new { phone_number = phone } } })), "loyalty_account.id");
		Ok(await loyalty.RetrieveLoyaltyAccountAsync(account));
		Ok(await loyalty.SearchLoyaltyAccountsAsync(Body<SearchLoyaltyAccountsRequest>(new { limit = 5 })));
		Ok(await loyalty.AdjustLoyaltyPointsAsync(account, Body<AdjustLoyaltyPointsRequest>(new { idempotency_key = Key(), adjust_points = new { points = 1000, reason = "Test" } })));
		var order = (string)(await Sandbox.CreateOrderAsync()).SelectToken("order.id")!;
		Ok(await loyalty.CalculateLoyaltyPointsAsync(id, Body<CalculateLoyaltyPointsRequest>(new { order_id = order, loyalty_account_id = account })));
		Answered(await loyalty.AccumulateLoyaltyPointsAsync(account, Body<AccumulateLoyaltyPointsRequest>(new { idempotency_key = Key(), location_id = location, accumulate_points = new { order_id = order } })));
		Ok(await loyalty.SearchLoyaltyEventsAsync(Body<SearchLoyaltyEventsRequest>(new { limit = 5 })));

		var tier = (string)program.SelectToken("reward_tiers[0].id")!;
		async Task<string> Reward() => Get(await loyalty.CreateLoyaltyRewardAsync(Body<CreateLoyaltyRewardRequest>(new { idempotency_key = Key(), reward = new { loyalty_account_id = account, reward_tier_id = tier } })), "reward.id");

		var reward = await Reward();
		Ok(await loyalty.RetrieveLoyaltyRewardAsync(reward));
		Ok(await loyalty.SearchLoyaltyRewardsAsync(Body<SearchLoyaltyRewardsRequest>(new { limit = 5 })));
		Ok(await loyalty.RedeemLoyaltyRewardAsync(reward, Body<RedeemLoyaltyRewardRequest>(new { idempotency_key = Key(), location_id = location })));
		Ok(await loyalty.DeleteLoyaltyRewardAsync(await Reward()));

		var promotion = Get(await loyalty.CreateLoyaltyPromotionAsync(id, Body<CreateLoyaltyPromotionRequest>(new
		{
			idempotency_key = Key(),
			loyalty_promotion = new { name = "Test", incentive = new { type = LoyaltyPromotionIncentiveType.PointsAddition, points_addition_data = new { points_addition = 1 } }, available_time = new { time_periods = new[] { "BEGIN:VEVENT\nDTSTART:20300101T000000\nDURATION:PT1H\nRRULE:FREQ=WEEKLY\nEND:VEVENT" } } }
		})), "loyalty_promotion.id");
		Ok(await loyalty.ListLoyaltyPromotionsAsync(id));
		Ok(await loyalty.RetrieveLoyaltyPromotionAsync(id, promotion));
		Ok(await loyalty.CancelLoyaltyPromotionAsync(id, promotion));
	}
}
