using Newtonsoft.Json.Linq;
using PaymentProviders.Api.Square.Models;

namespace PaymentProviders.Api.Square.IntegrationTests;

/// <summary>Vendors and stock moved between locations.</summary>
public class GoodsTests : TestsBase
{
	[Test]
	public async Task Vendors_AreCreatedSearchedAndChanged()
	{
		var vendors = Client.Vendors;
		var id = Get(await vendors.CreateAsync(Body<CreateVendorRequest>(new { idempotency_key = Key(), vendor = new { name = Unique("vendor") } })), "vendor.id");
		var version = int.Parse(Get(await vendors.RetrieveAsync(id), "vendor.version"));

		Ok(await vendors.RetrieveAsync(id));
		Ok(await vendors.SearchAsync(Body<SearchVendorsRequest>(new { filter = new { status = new[] { VendorStatus.Active } } })));
		Ok(await vendors.UpdateAsync(id, Body<UpdateVendorRequest>(new { idempotency_key = Key(), vendor = new { id, version, name = Unique("renamed") } })));

		var created = Json(await vendors.BulkCreateAsync(Body<BulkCreateVendorsRequest>(new
		{
			vendors = new Dictionary<string, object> { [Key()] = new { name = Unique("vendor") } }
		})));
		var bulk = (string)created.SelectToken("responses.*.vendor.id")!;
		Ok(await vendors.BulkRetrieveAsync(Body<BulkRetrieveVendorsRequest>(new { vendor_ids = new[] { id, bulk } })));
		Ok(await vendors.BulkUpdateAsync(Body<BulkUpdateVendorsRequest>(new
		{
			vendors = new Dictionary<string, object> { [bulk] = new { idempotency_key = Key(), vendor_id = bulk, vendor = new { id = bulk, version = (int)created.SelectToken("responses.*.vendor.version")!, status = VendorStatus.Inactive } } }
		})));
	}

	[Test]
	public async Task TransferOrder_IsDraftedStartedAndReceived()
	{
		var transfers = Client.TransferOrder;
		var source = await Sandbox.LocationAsync();
		var destination = await Sandbox.SecondLocationAsync();
		var variation = await Sandbox.VariationAsync();
		Ok(await Client.Inventory.BatchChangeAsync(Body<BatchChangeInventoryRequest>(new
		{
			idempotency_key = Key(),
			changes = new[] { new { type = InventoryChangeType.PhysicalCount, physical_count = new { catalog_object_id = variation, location_id = source, state = InventoryState.InStock, quantity = "20", occurred_at = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ssZ") } } }
		})));

		async Task<JObject> Draft() => Json(await transfers.CreateAsync(Body<CreateTransferOrderRequest>(new
		{
			idempotency_key = Key(),
			transfer_order = new { source_location_id = source, destination_location_id = destination, line_items = new[] { new { item_variation_id = variation, quantity_ordered = "1" } } }
		})));

		var order = await Draft();
		var id = (string)order.SelectToken("transfer_order.id")!;
		Ok(await transfers.RetrieveAsync(id));
		Ok(await transfers.SearchAsync(Body<SearchTransferOrdersRequest>(new { limit = 5 })));
		var updated = Json(await transfers.UpdateAsync(id, Body<UpdateTransferOrderRequest>(new
		{
			idempotency_key = Key(),
			transfer_order = new { notes = "Changed" },
			version = (long)order.SelectToken("transfer_order.version")!
		})));
		var started = Json(await transfers.StartAsync(id, Body<StartTransferOrderRequest>(new { idempotency_key = Key(), version = (long)updated.SelectToken("transfer_order.version")! })));
		Ok(await transfers.ReceiveAsync(id, Body<ReceiveTransferOrderRequest>(new
		{
			idempotency_key = Key(),
			version = (long)started.SelectToken("transfer_order.version")!,
			receipt = new { line_items = new[] { new { transfer_order_line_uid = (string)started.SelectToken("transfer_order.line_items[0].uid")!, quantity_received = "1" } } }
		})));

		var cancelled = await Draft();
		var second = (string)cancelled.SelectToken("transfer_order.id")!;
		var secondStarted = Json(await transfers.StartAsync(second, Body<StartTransferOrderRequest>(new { idempotency_key = Key(), version = (long)cancelled.SelectToken("transfer_order.version")! })));
		Ok(await transfers.CancelAsync(second, Body<CancelTransferOrderRequest>(new { idempotency_key = Key(), version = (long)secondStarted.SelectToken("transfer_order.version")! })));

		Ok(await transfers.DeleteAsync((string)(await Draft()).SelectToken("transfer_order.id")!));
	}
}
