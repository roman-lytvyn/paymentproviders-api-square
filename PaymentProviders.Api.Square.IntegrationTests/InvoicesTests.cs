using Newtonsoft.Json.Linq;
using PaymentProviders.Api.Square.Models;

namespace PaymentProviders.Api.Square.IntegrationTests;

public class InvoicesTests : TestsBase
{
	private static async Task<JObject> DraftAsync()
	{
		var customer = await Sandbox.CustomerAsync();
		var order = (string)(await Sandbox.CreateOrderAsync(customer)).SelectToken("order.id")!;
		return Json(await Client.Invoices.CreateAsync(Body<CreateInvoiceRequest>(new
		{
			idempotency_key = Key(),
			invoice = new
			{
				location_id = await Sandbox.LocationAsync(),
				order_id = order,
				primary_recipient = new { customer_id = customer },
				delivery_method = InvoiceDeliveryMethod.ShareManually,
				payment_requests = new[] { new { request_type = InvoiceRequestType.Balance, due_date = DateTime.UtcNow.AddDays(14).ToString("yyyy-MM-dd") } },
				accepted_payment_methods = new { card = true }
			}
		})));
	}

	[Test]
	public async Task Invoice_IsDraftedAttachedToPublishedAndCancelled()
	{
		var invoices = Client.Invoices;
		var draft = await DraftAsync();
		var id = (string)draft.SelectToken("invoice.id")!;

		Ok(await invoices.GetAsync(id));
		Ok(await invoices.ListAsync(await Sandbox.LocationAsync()));
		Ok(await invoices.SearchAsync(Body<SearchInvoicesRequest>(new { query = new { filter = new { location_ids = new[] { await Sandbox.LocationAsync() } } } })));
		var attachment = Get(await invoices.CreateAttachmentAsync(id, Body<CreateInvoiceAttachmentRequest>(new { idempotency_key = Key(), description = "Receipt" }), Png()), "attachment.id");
		Ok(await invoices.DeleteAttachmentAsync(id, attachment));

		var current = Json(await invoices.GetAsync(id));
		var updated = Json(await invoices.UpdateAsync(id, Body<UpdateInvoiceRequest>(new
		{
			idempotency_key = Key(),
			invoice = new { version = (int)current.SelectToken("invoice.version")!, title = "Changed" }
		})));
		var published = Json(await invoices.PublishAsync(id, Body<PublishInvoiceRequest>(new { idempotency_key = Key(), version = (int)updated.SelectToken("invoice.version")! })));
		Ok(await invoices.CancelAsync(id, Body<CancelInvoiceRequest>(new { version = (int)published.SelectToken("invoice.version")! })));
	}

	[Test]
	public async Task DraftInvoice_IsDeleted() => Ok(await Client.Invoices.DeleteAsync((string)(await DraftAsync()).SelectToken("invoice.id")!));
}
