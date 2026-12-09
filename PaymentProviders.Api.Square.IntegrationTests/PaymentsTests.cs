using PaymentProviders.Api.Square.Models;

namespace PaymentProviders.Api.Square.IntegrationTests;

/// <summary>Orders, card payments with the sandbox nonces, refunds and cards on file.</summary>
public class PaymentsTests : TestsBase
{
	[Test]
	public async Task Order_IsCalculatedCreatedChangedClonedAndPaid()
	{
		var orders = Client.Orders;
		var location = await Sandbox.LocationAsync();
		var draft = new { location_id = location, state = OrderState.Draft, line_items = new[] { new { name = "Test line", quantity = "1", base_price_money = Usd(500) } } };

		Ok(await orders.CalculateAsync(Body<CalculateOrderRequest>(new { order = draft })));
		var source = Get(await orders.CreateAsync(Body<CreateOrderRequest>(new { idempotency_key = Key(), order = draft })), "order.id");
		Ok(await orders.CloneAsync(Body<CloneOrderRequest>(new { order_id = source, idempotency_key = Key() })));

		var created = await Sandbox.CreateOrderAsync();
		var id = (string)created.SelectToken("order.id")!;
		Ok(await orders.RetrieveAsync(id));
		Ok(await orders.BatchRetrieveAsync(Body<BatchRetrieveOrdersRequest>(new { location_id = location, order_ids = new[] { id } })));
		Ok(await orders.SearchAsync(Body<SearchOrdersRequest>(new { location_ids = new[] { location }, limit = 5 })));
		var version = (int)Json(await orders.UpdateAsync(id, Body<UpdateOrderRequest>(new
		{
			idempotency_key = Key(),
			order = new { location_id = location, version = (int)created.SelectToken("order.version")!, reference_id = "order-1001" }
		}))).SelectToken("order.version")!;

		var payment = Get(await Client.Payments.CreateAsync(Body<CreatePaymentRequest>(new
		{
			idempotency_key = Key(),
			source_id = "cnon:card-nonce-ok",
			amount_money = Usd(500),
			order_id = id,
			location_id = location,
			autocomplete = false
		})), "payment.id");
		Ok(await orders.PayAsync(id, Body<PayOrderRequest>(new { idempotency_key = Key(), payment_ids = new[] { payment } })));
	}

	[Test]
	public async Task Payment_IsReadChangedCompletedAndRefunded()
	{
		var payments = Client.Payments;
		var id = await Sandbox.PayAsync(complete: false);

		Ok(await payments.GetAsync(id));
		Ok(await payments.UpdateAsync(id, Body<UpdatePaymentRequest>(new { idempotency_key = Key(), payment = new { tip_money = Usd(50) } })));
		Ok(await payments.CompleteAsync(id, Body<CompletePaymentRequest>(new { })));
		Ok(await payments.ListAsync());

		var refund = Get(await Client.Refunds.RefundPaymentAsync(Body<RefundPaymentRequest>(new { idempotency_key = Key(), payment_id = id, amount_money = Usd(100) })), "refund.id");
		Ok(await Client.Refunds.GetAsync(refund));
		Ok(await Client.Refunds.ListAsync());
	}

	[Test]
	public async Task Payment_IsCancelledByIdAndByIdempotencyKey()
	{
		Ok(await Client.Payments.CancelAsync(await Sandbox.PayAsync(complete: false)));

		var key = Key();
		Ok(await Client.Payments.CreateAsync(Body<CreatePaymentRequest>(new
		{
			idempotency_key = key,
			source_id = "cnon:card-nonce-ok",
			amount_money = Usd(300),
			autocomplete = false
		})));
		Ok(await Client.Payments.CancelByIdempotencyKeyAsync(Body<CancelPaymentByIdempotencyKeyRequest>(new { idempotency_key = key })));
	}

	[Test]
	public async Task CardOnFile_IsSavedReadListedAndDisabled()
	{
		var cards = Client.Cards;
		var id = Get(await cards.CreateAsync(Body<CreateCardRequest>(new
		{
			idempotency_key = Key(),
			source_id = "cnon:card-nonce-ok",
			card = new { customer_id = await Sandbox.CustomerAsync() }
		})), "card.id");

		Ok(await cards.RetrieveAsync(id));
		Ok(await cards.ListAsync());
		Ok(await cards.DisableAsync(id));
	}

	[Test]
	public async Task PaymentLink_IsCreatedReadChangedAndDeleted()
	{
		var checkout = Client.Checkout;
		var location = await Sandbox.LocationAsync();
		var created = Json(await checkout.CreatePaymentLinkAsync(Body<CreatePaymentLinkRequest>(new
		{
			idempotency_key = Key(),
			quick_pay = new { name = "Test", price_money = Usd(500), location_id = location }
		})));
		var id = (string)created.SelectToken("payment_link.id")!;

		Ok(await checkout.RetrievePaymentLinkAsync(id));
		Ok(await checkout.ListPaymentLinksAsync());
		Ok(await checkout.UpdatePaymentLinkAsync(id, Body<UpdatePaymentLinkRequest>(new
		{
			payment_link = new { version = (int)created.SelectToken("payment_link.version")!, payment_note = "Changed" }
		})));
		Ok(await checkout.DeletePaymentLinkAsync(id));
	}

	[Test]
	public async Task CheckoutSettings_AreReadAndWritten()
	{
		var checkout = Client.Checkout;
		var location = await Sandbox.LocationAsync();

		Ok(await checkout.RetrieveLocationSettingsAsync(location));
		Ok(await checkout.UpdateLocationSettingsAsync(location, Body<UpdateLocationSettingsRequest>(new { location_settings = new { customer_notes_enabled = false } })));
		Ok(await checkout.RetrieveMerchantSettingsAsync());
		Ok(await checkout.UpdateMerchantSettingsAsync(Body<UpdateMerchantSettingsRequest>(new { merchant_settings = new { payment_methods = new { apple_pay = new { enabled = true } } } })));
	}
}
