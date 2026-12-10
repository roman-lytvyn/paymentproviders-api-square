using System.Net;
using PaymentProviders.Api.Square.Models;

namespace PaymentProviders.Api.Square.IntegrationTests;

public class CatalogTests : TestsBase
{
	[Test]
	public async Task Items_AreUpsertedReadSearchedAndDeleted()
	{
		var catalog = Client.Catalog;
		var (item, variation) = await Sandbox.CreateItemAsync();

		Ok(await catalog.InfoAsync());
		Ok(await catalog.ListAsync());
		Ok(await catalog.RetrieveObjectAsync(item));
		Ok(await catalog.SearchObjectsAsync(Body<SearchCatalogObjectsRequest>(new { object_types = new[] { CatalogObjectType.Item }, limit = 5 })));
		Ok(await catalog.SearchItemsAsync(Body<SearchCatalogItemsRequest>(new { limit = 5 })));
		Ok(await catalog.BatchRetrieveObjectsAsync(Body<BatchRetrieveCatalogObjectsRequest>(new { object_ids = new[] { item, variation } })));

		var tax = Created(await catalog.BatchUpsertObjectsAsync(Body<BatchUpsertCatalogObjectsRequest>(new
		{
			idempotency_key = Key(),
			batches = new[]
			{
				new
				{
					objects = new object[]
					{
						new { type = CatalogObjectType.Tax, id = "#tax", tax_data = new { name = Unique("tax"), percentage = "5.0", calculation_phase = TaxCalculationPhase.TaxSubtotalPhase, inclusion_type = TaxInclusionType.Additive } }
					}
				}
			}
		})));
		var modifiers = Get(await catalog.UpsertObjectAsync(Body<UpsertCatalogObjectRequest>(new
		{
			idempotency_key = Key(),
			@object = new { type = CatalogObjectType.ModifierList, id = "#modifiers", modifier_list_data = new { name = Unique("modifiers"), modifiers = new[] { new { type = CatalogObjectType.Modifier, id = "#modifier", modifier_data = new { name = "Extra" } } } } }
		})), "catalog_object.id");

		Ok(await catalog.UpdateItemTaxesAsync(Body<UpdateItemTaxesRequest>(new { item_ids = new[] { item }, taxes_to_enable = new[] { tax } })));
		Ok(await catalog.UpdateItemModifierListsAsync(Body<UpdateItemModifierListsRequest>(new { item_ids = new[] { item }, modifier_lists_to_enable = new[] { modifiers } })));
		Ok(await catalog.DeleteObjectAsync(modifiers));
		Ok(await catalog.BatchDeleteObjectsAsync(Body<BatchDeleteCatalogObjectsRequest>(new { object_ids = new[] { tax } })));
	}

	private string Created(SquareResponse<BatchUpsertCatalogObjectsResponse> response) => Get(response, "objects[0].id");

	[Test]
	public async Task Image_IsUploadedAndReplaced()
	{
		var catalog = Client.Catalog;
		var image = Get(await catalog.CreateImageAsync(Body<CreateCatalogImageRequest>(new
		{
			idempotency_key = Key(),
			image = new { type = CatalogObjectType.Image, id = "#image", image_data = new { name = Unique("image") } }
		}), Png()), "image.id");

		try
		{
			Ok(await catalog.UpdateImageAsync(image, Body<UpdateCatalogImageRequest>(new { idempotency_key = Key() }), Png()));
		}
		finally
		{
			Ok(await catalog.DeleteObjectAsync(image));
		}
	}

	[Test]
	public async Task Inventory_IsCountedAndItsChangesAreRead()
	{
		var inventory = Client.Inventory;
		var variation = await Sandbox.VariationAsync();
		var location = await Sandbox.LocationAsync();
		var now = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ssZ");

		var changed = Json(await inventory.BatchChangeAsync(Body<BatchChangeInventoryRequest>(new
		{
			idempotency_key = Key(),
			changes = new object[]
			{
				new { type = InventoryChangeType.Adjustment, adjustment = new { catalog_object_id = variation, from_location_id = location, to_location_id = location, from_state = InventoryState.None, to_state = InventoryState.InStock, quantity = "10", occurred_at = now } },
				new { type = InventoryChangeType.PhysicalCount, physical_count = new { catalog_object_id = variation, location_id = location, state = InventoryState.InStock, quantity = "9", occurred_at = now } }
			}
		})));
		Ok(await inventory.RetrieveCountAsync(variation));
		Ok(await inventory.BatchRetrieveCountsAsync(Body<BatchRetrieveInventoryCountsRequest>(new { catalog_object_ids = new[] { variation } })));
		var changes = Json(await inventory.BatchRetrieveChangesAsync(Body<BatchRetrieveInventoryChangesRequest>(new { catalog_object_ids = new[] { variation } })));

		var adjustment = (string)changes.SelectTokens("changes[?(@.type == 'ADJUSTMENT')].adjustment.id").First()!;
		var count = (string)changes.SelectTokens("changes[?(@.type == 'PHYSICAL_COUNT')].physical_count.id").First()!;
		Ok(await inventory.RetrieveAdjustmentAsync(adjustment));
		Ok(await inventory.RetrievePhysicalCountAsync(count));
		// Changing a recorded adjustment needs a paid Square subscription, which the sandbox account has not.
		Refused(await inventory.UpdateAdjustmentAsync(Body<UpdateInventoryAdjustmentRequest>(new
		{
			idempotency_key = Key(),
			adjustment = new { id = adjustment, reference_id = "order-1001" }
		})), HttpStatusCode.Forbidden);
	}

	[Test]
	public async Task AdjustmentReason_IsCreatedChangedDeletedAndRestored()
	{
		var inventory = Client.Inventory;
		var listed = Json(Ok(await inventory.ListAdjustmentReasonsAsync(new InventoryListAdjustmentReasonsOptions { IncludeDeleted = true })));
		var existing = listed.SelectTokens("adjustment_reasons[?(@.id.type == 'CUSTOM')]").FirstOrDefault();
		var request = Body<CreateInventoryAdjustmentReasonRequest>(new
		{
			idempotency_key = Key(),
			adjustment_reason = new { id = new { type = InventoryAdjustmentReasonIdType.Custom }, name = Unique("reason"), direction = InventoryAdjustmentReasonDirection.Decrease }
		});
		var id = existing == null
			? Json(Ok(await inventory.CreateAdjustmentReasonAsync(request))).SelectToken("adjustment_reason.id")!.ToObject<Dictionary<string, string>>()!
			: existing["id"]!.ToObject<Dictionary<string, string>>()!;
		if (existing != null)
		{
			var created = await inventory.CreateAdjustmentReasonAsync(request);
			Assert.That(created.IsSuccess || created.StatusCode == HttpStatusCode.BadRequest, Describe(created));
			if ((bool?)existing["is_deleted"] == true)
				Ok(await inventory.RestoreAdjustmentReasonAsync(Body<RestoreInventoryAdjustmentReasonRequest>(new { reason_id = id })));
		}

		Ok(await inventory.RetrieveAdjustmentReasonAsync(Body<RetrieveInventoryAdjustmentReasonRequest>(new { reason_id = id })));
		Ok(await inventory.UpdateAdjustmentReasonAsync(Body<UpdateInventoryAdjustmentReasonRequest>(new { reason_id = id, adjustment_reason = new { id, name = Unique("renamed"), direction = InventoryAdjustmentReasonDirection.Decrease } })));
		Ok(await inventory.DeleteAdjustmentReasonAsync(Body<DeleteInventoryAdjustmentReasonRequest>(new { reason_id = id })));
		Ok(await inventory.RestoreAdjustmentReasonAsync(Body<RestoreInventoryAdjustmentReasonRequest>(new { reason_id = id })));
		Ok(await inventory.DeleteAdjustmentReasonAsync(Body<DeleteInventoryAdjustmentReasonRequest>(new { reason_id = id })));
	}
}
