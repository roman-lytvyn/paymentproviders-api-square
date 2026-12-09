using PaymentProviders.Api.Square.Models;

namespace PaymentProviders.Api.Square.IntegrationTests;

public class GiftCardsTests : TestsBase
{
	[Test]
	public async Task GiftCard_IsIssuedActivatedAndLinkedToACustomer()
	{
		var cards = Client.GiftCards;
		var location = await Sandbox.LocationAsync();
		var created = Json(await cards.CreateAsync(Body<CreateGiftCardRequest>(new { idempotency_key = Key(), location_id = location, gift_card = new { type = GiftCardType.Digital } })));
		var id = (string)created.SelectToken("gift_card.id")!;
		var gan = (string)created.SelectToken("gift_card.gan")!;

		Ok(await Client.GiftCardActivities.CreateAsync(Body<CreateGiftCardActivityRequest>(new
		{
			idempotency_key = Key(),
			gift_card_activity = new
			{
				type = GiftCardActivityType.Activate,
				location_id = location,
				gift_card_id = id,
				activate_activity_details = new { amount_money = Usd(1000), buyer_payment_instrument_ids = new[] { "cnon:card-nonce-ok" } }
			}
		})));
		Ok(await Client.GiftCardActivities.ListAsync());
		Ok(await cards.ListAsync());
		Ok(await cards.RetrieveAsync(id));
		Ok(await cards.RetrieveFromGanAsync(Body<RetrieveGiftCardFromGANRequest>(new { gan })));
		Answered(await cards.RetrieveFromNonceAsync(Body<RetrieveGiftCardFromNonceRequest>(new { nonce = "cnon:gift-card-nonce-ok" })));

		var customer = await Sandbox.CustomerAsync();
		Ok(await cards.LinkCustomerAsync(id, Body<LinkCustomerToGiftCardRequest>(new { customer_id = customer })));
		Ok(await cards.UnlinkCustomerAsync(id, Body<UnlinkCustomerFromGiftCardRequest>(new { customer_id = customer })));
	}
}
