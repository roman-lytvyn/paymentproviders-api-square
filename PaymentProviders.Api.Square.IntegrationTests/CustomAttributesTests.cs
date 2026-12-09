using PaymentProviders.Api.Square.Models;

namespace PaymentProviders.Api.Square.IntegrationTests;

internal static class CustomAttributes
{
	public static object Definition(string key) => new
	{
		key,
		name = key,
		description = "Integration test",
		visibility = CustomAttributeDefinitionVisibility.VisibilityReadWriteValues,
		schema = new Dictionary<string, object> { ["$ref"] = "https://developer-production-s.squarecdn.com/schemas/v1/common.json#squareup.common.String" }
	};
}

/// <summary>Custom attributes of locations, merchants, orders and bookings.</summary>
public class CustomAttributesTests : TestsBase
{
	[Test]
	public async Task LocationAttributes_AreDefinedAndSet()
	{
		var attributes = Client.LocationCustomAttributes;
		var (location, key) = (await Sandbox.LocationAsync(), Unique("attribute"));

		Ok(await attributes.CreateDefinitionAsync(Body<CreateLocationCustomAttributeDefinitionRequest>(new { custom_attribute_definition = CustomAttributes.Definition(key) })));
		try
		{
			Ok(await attributes.ListDefinitionsAsync());
			Ok(await attributes.RetrieveDefinitionAsync(key));
			Ok(await attributes.UpdateDefinitionAsync(key, Body<UpdateLocationCustomAttributeDefinitionRequest>(new { custom_attribute_definition = new { key, description = "Changed", version = 1 } })));
			Ok(await attributes.UpsertAsync(location, key, Body<UpsertLocationCustomAttributeRequest>(new { custom_attribute = new { value = "one" } })));
			Ok(await attributes.ListAsync(location));
			Ok(await attributes.RetrieveAsync(location, key));
			Ok(await attributes.DeleteAsync(location, key));
			Ok(await attributes.BulkUpsertAsync(Body<BulkUpsertLocationCustomAttributesRequest>(new
			{
				values = new Dictionary<string, object> { ["one"] = new { location_id = location, custom_attribute = new { key, value = "two" } } }
			})));
			Ok(await attributes.BulkDeleteAsync(Body<BulkDeleteLocationCustomAttributesRequest>(new
			{
				values = new Dictionary<string, object> { ["one"] = new { location_id = location, key } }
			})));
		}
		finally
		{
			Ok(await attributes.DeleteDefinitionAsync(key));
		}
	}

	[Test]
	public async Task MerchantAttributes_AreDefinedAndSet()
	{
		var attributes = Client.MerchantCustomAttributes;
		var (merchant, key) = (await Sandbox.MerchantAsync(), Unique("attribute"));

		Ok(await attributes.CreateDefinitionAsync(Body<CreateMerchantCustomAttributeDefinitionRequest>(new { custom_attribute_definition = CustomAttributes.Definition(key) })));
		try
		{
			Ok(await attributes.ListDefinitionsAsync());
			Ok(await attributes.RetrieveDefinitionAsync(key));
			Ok(await attributes.UpdateDefinitionAsync(key, Body<UpdateMerchantCustomAttributeDefinitionRequest>(new { custom_attribute_definition = new { key, description = "Changed", version = 1 } })));
			Ok(await attributes.UpsertAsync(merchant, key, Body<UpsertMerchantCustomAttributeRequest>(new { custom_attribute = new { value = "one" } })));
			Ok(await attributes.ListAsync(merchant));
			Ok(await attributes.RetrieveAsync(merchant, key));
			Ok(await attributes.DeleteAsync(merchant, key));
			Ok(await attributes.BulkUpsertAsync(Body<BulkUpsertMerchantCustomAttributesRequest>(new
			{
				values = new Dictionary<string, object> { ["one"] = new { merchant_id = merchant, custom_attribute = new { key, value = "two" } } }
			})));
			Ok(await attributes.BulkDeleteAsync(Body<BulkDeleteMerchantCustomAttributesRequest>(new
			{
				values = new Dictionary<string, object> { ["one"] = new { merchant_id = merchant, key } }
			})));
		}
		finally
		{
			Ok(await attributes.DeleteDefinitionAsync(key));
		}
	}

	[Test]
	public async Task OrderAttributes_AreDefinedAndSet()
	{
		var attributes = Client.OrderCustomAttributes;
		var order = (string)(await Sandbox.CreateOrderAsync()).SelectToken("order.id")!;
		var key = Unique("attribute");

		Ok(await attributes.CreateDefinitionAsync(Body<CreateOrderCustomAttributeDefinitionRequest>(new { custom_attribute_definition = CustomAttributes.Definition(key) })));
		try
		{
			Ok(await attributes.ListDefinitionsAsync());
			Ok(await attributes.RetrieveDefinitionAsync(key));
			Ok(await attributes.UpdateDefinitionAsync(key, Body<UpdateOrderCustomAttributeDefinitionRequest>(new { custom_attribute_definition = new { key, description = "Changed", version = 1 } })));
			Ok(await attributes.UpsertAsync(order, key, Body<UpsertOrderCustomAttributeRequest>(new { custom_attribute = new { value = "one" } })));
			Ok(await attributes.ListAsync(order));
			Ok(await attributes.RetrieveAsync(order, key));
			Ok(await attributes.DeleteAsync(order, key));
			Ok(await attributes.BulkUpsertAsync(Body<BulkUpsertOrderCustomAttributesRequest>(new
			{
				values = new Dictionary<string, object> { ["one"] = new { order_id = order, custom_attribute = new { key, value = "two" } } }
			})));
			Ok(await attributes.BulkDeleteAsync(Body<BulkDeleteOrderCustomAttributesRequest>(new
			{
				values = new Dictionary<string, object> { ["one"] = new { order_id = order, key } }
			})));
		}
		finally
		{
			Ok(await attributes.DeleteDefinitionAsync(key));
		}
	}
}
