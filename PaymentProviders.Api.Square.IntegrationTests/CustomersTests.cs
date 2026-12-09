using PaymentProviders.Api.Square.Models;

namespace PaymentProviders.Api.Square.IntegrationTests;

public class CustomersTests : TestsBase
{
	[Test]
	public async Task Customer_IsCreatedReadChangedSearchedAndDeleted()
	{
		var customers = Client.Customers;
		var id = await Sandbox.CreateCustomerAsync();

		Assert.That(Get(await customers.RetrieveAsync(id), "customer.given_name"), Is.EqualTo("Jane"));
		Assert.That(Get(await customers.UpdateAsync(id, Body<UpdateCustomerRequest>(new { nickname = "jd" })), "customer.nickname"), Is.EqualTo("jd"));
		Ok(await customers.ListAsync());
		Ok(await customers.SearchAsync(Body<SearchCustomersRequest>(new { limit = 5 })));
		Ok(await customers.DeleteAsync(id));
	}

	[Test]
	public async Task Customers_AreHandledInBulk()
	{
		var customers = Client.Customers;
		var created = Json(await customers.BulkCreateAsync(Body<BulkCreateCustomersRequest>(new
		{
			customers = new Dictionary<string, object> { [Key()] = new { given_name = "Jane", email_address = Email() } }
		})));
		var id = (string)created.SelectToken("responses.*.customer.id")!;

		Ok(await customers.BulkRetrieveAsync(Body<BulkRetrieveCustomersRequest>(new { customer_ids = new[] { id } })));
		Ok(await customers.BulkUpdateAsync(Body<BulkUpdateCustomersRequest>(new
		{
			customers = new Dictionary<string, object> { [id] = new { nickname = "jd" } }
		})));
		Ok(await customers.BulkDeleteAsync(Body<BulkDeleteCustomersRequest>(new { customer_ids = new[] { id } })));
	}

	[Test]
	public async Task GroupsAndSegments_HoldCustomers()
	{
		var groups = Client.CustomerGroups;
		var customer = await Sandbox.CreateCustomerAsync();
		var group = Get(await groups.CreateAsync(Body<CreateCustomerGroupRequest>(new { idempotency_key = Key(), group = new { name = Unique("group") } })), "group.id");

		Ok(await groups.ListAsync());
		Ok(await groups.RetrieveAsync(group));
		Ok(await groups.UpdateAsync(group, Body<UpdateCustomerGroupRequest>(new { group = new { name = Unique("renamed") } })));
		Ok(await Client.Customers.AddGroupAsync(customer, group));
		Ok(await Client.Customers.RemoveGroupAsync(customer, group));
		Ok(await groups.DeleteAsync(group));

		var segment = Get(await Client.CustomerSegments.ListAsync(), "segments[0].id");
		Ok(await Client.CustomerSegments.RetrieveAsync(segment));
	}

	[Test]
	public async Task CustomAttributes_AreDefinedAndSet()
	{
		var attributes = Client.CustomerCustomAttributes;
		var customer = await Sandbox.CreateCustomerAsync();
		var key = Unique("attribute");

		Ok(await attributes.CreateDefinitionAsync(Body<CreateCustomerCustomAttributeDefinitionRequest>(new { idempotency_key = Key(), custom_attribute_definition = CustomAttributes.Definition(key) })));
		try
		{
			Ok(await attributes.ListDefinitionsAsync());
			Ok(await attributes.RetrieveDefinitionAsync(key));
			Ok(await attributes.UpdateDefinitionAsync(key, Body<UpdateCustomerCustomAttributeDefinitionRequest>(new { custom_attribute_definition = new { key, description = "Changed", version = 1 } })));
			Ok(await attributes.UpsertAsync(customer, key, Body<UpsertCustomerCustomAttributeRequest>(new { custom_attribute = new { value = "one" } })));
			Ok(await attributes.ListAsync(customer));
			Ok(await attributes.RetrieveAsync(customer, key));
			Ok(await attributes.DeleteAsync(customer, key));
			Ok(await attributes.BulkUpsertAsync(Body<BulkUpsertCustomerCustomAttributesRequest>(new
			{
				values = new Dictionary<string, object> { ["one"] = new { customer_id = customer, custom_attribute = new { key, value = "two" } } }
			})));
		}
		finally
		{
			Ok(await attributes.DeleteDefinitionAsync(key));
		}
	}
}
