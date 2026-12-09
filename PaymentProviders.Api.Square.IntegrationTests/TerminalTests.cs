using PaymentProviders.Api.Square.Models;

namespace PaymentProviders.Api.Square.IntegrationTests;

/// <summary>Terminal requests against the sandbox test devices, which answer in place of hardware.</summary>
public class TerminalTests : TestsBase
{
	/// <summary>A test device whose buyer pays.</summary>
	private const string PayingDevice = "9fa747a2-25ff-48ee-b078-04381f7c828f";

	private static async Task<string> CheckoutAsync(string device) =>
		Get(await Client.Terminal.CreateTerminalCheckoutAsync(Body<CreateTerminalCheckoutRequest>(new
		{
			idempotency_key = Key(),
			checkout = new { amount_money = Usd(500), device_options = new { device_id = device } }
		})), "checkout.id");

	[Test]
	public async Task Checkout_IsCreatedReadSearchedCancelledAndDismissed()
	{
		var terminal = Client.Terminal;
		var paid = await CheckoutAsync(PayingDevice);

		Ok(await terminal.GetTerminalCheckoutAsync(paid));
		Ok(await terminal.SearchTerminalCheckoutsAsync(Body<SearchTerminalCheckoutsRequest>(new { limit = 5 })));
		Answered(await terminal.CancelTerminalCheckoutAsync(await CheckoutAsync("0a956d49-619a-4530-8e5e-8eac603ffc5e")));
		Answered(await terminal.DismissTerminalCheckoutAsync(paid));
	}

	[Test]
	public async Task Action_IsCreatedReadSearchedCancelledAndDismissed()
	{
		var terminal = Client.Terminal;
		var id = Get(await terminal.CreateTerminalActionAsync(Body<CreateTerminalActionRequest>(new
		{
			idempotency_key = Key(),
			action = new { type = TerminalActionActionType.Ping, device_id = PayingDevice }
		})), "action.id");

		Ok(await terminal.GetTerminalActionAsync(id));
		Ok(await terminal.SearchTerminalActionsAsync(Body<SearchTerminalActionsRequest>(new { limit = 5 })));
		Answered(await terminal.CancelTerminalActionAsync(id));
		Answered(await terminal.DismissTerminalActionAsync(id));
	}

	[Test]
	public async Task Refund_OfACardPaymentIsAnswered()
	{
		var terminal = Client.Terminal;
		var created = await terminal.CreateTerminalRefundAsync(Body<CreateTerminalRefundRequest>(new
		{
			idempotency_key = Key(),
			refund = new { payment_id = await Sandbox.PayAsync(), amount_money = Usd(100), reason = "Returned item", device_id = PayingDevice }
		}));
		var id = created.IsSuccess ? Get(created, "refund.id") : "missing";

		Answered(created);
		Ok(await terminal.SearchTerminalRefundsAsync(Body<SearchTerminalRefundsRequest>(new { limit = 5 })));
		Found(await terminal.GetTerminalRefundAsync(id), created.IsSuccess);
		Answered(await terminal.CancelTerminalRefundAsync(id));
		Answered(await terminal.DismissTerminalRefundAsync(id));
	}

	[Test]
	public async Task Devices_AreAnswered()
	{
		var devices = Client.Devices;
		var code = await devices.CreateDeviceCodeAsync(Body<CreateDeviceCodeRequest>(new
		{
			idempotency_key = Key(),
			device_code = new { product_type = ApplicationDetailsExternalSquareProduct.TerminalApi, name = Unique("device") }
		}));
		var id = code.IsSuccess ? Get(code, "device_code.id") : "missing";

		Answered(code);
		Answered(await devices.ListDeviceCodesAsync());
		Found(await devices.GetDeviceCodeAsync(id), code.IsSuccess);
		Answered(await devices.ListAsync());
		Found(await devices.GetAsync("device:missing"), false);
	}
}
