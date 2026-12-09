using System.Net;
using Newtonsoft.Json.Linq;
using PaymentProviders.Api.Square.Models;

namespace PaymentProviders.Api.Square.IntegrationTests;

/// <summary>The seller's own records: merchant, locations, sites, channels and money movement.</summary>
public class SellerTests : TestsBase
{
	[Test]
	public async Task Merchant_IsListedAndRead()
	{
		Ok(await Client.Merchants.ListAsync());
		Ok(await Client.Merchants.RetrieveAsync(await Sandbox.MerchantAsync()));
		Ok(await Client.OAuth.RetrieveTokenStatusAsync());
	}

	[Test]
	public async Task Location_IsListedCreatedReadAndChanged()
	{
		var id = await Sandbox.SecondLocationAsync();

		// Location names are unique and a location cannot be deleted, so this asks for the existing one again.
		Refused(await Client.Locations.CreateAsync(Body<CreateLocationRequest>(new { location = new { name = "Integration test location" } })), HttpStatusCode.BadRequest);
		Ok(await Client.Locations.ListAsync());
		Ok(await Client.Locations.RetrieveAsync(id));
		Ok(await Client.Locations.UpdateAsync(id, Body<UpdateLocationRequest>(new { location = new { description = "Used by integration tests" } })));
	}

	/// <summary>The sandbox does not serve channels.</summary>
	[Test]
	public async Task Channels_AreUnavailable()
	{
		Refused(await Client.Channels.ListAsync(), HttpStatusCode.ServiceUnavailable);
		Refused(await Client.Channels.RetrieveAsync("CH_missing"), HttpStatusCode.ServiceUnavailable, HttpStatusCode.NotFound);
		Refused(await Client.Channels.BulkRetrieveAsync(Body<BulkRetrieveChannelsRequest>(new { channel_ids = new[] { "CH_missing" } })), HttpStatusCode.ServiceUnavailable, HttpStatusCode.NotFound);
	}

	/// <summary>A sandbox seller has no Square Online sites.</summary>
	[Test]
	public async Task Sites_AreNotFound()
	{
		Refused(await Client.Sites.ListAsync(), HttpStatusCode.NotFound);
		Refused(await Client.Snippets.UpsertAsync("site_missing", Body<UpsertSnippetRequest>(new { snippet = new { content = "<script></script>" } })), HttpStatusCode.NotFound, HttpStatusCode.BadRequest);
		Refused(await Client.Snippets.RetrieveAsync("site_missing"), HttpStatusCode.NotFound, HttpStatusCode.BadRequest);
		Refused(await Client.Snippets.DeleteAsync("site_missing"), HttpStatusCode.NotFound, HttpStatusCode.BadRequest);
	}

	[Test]
	public async Task Payouts_AreListed()
	{
		var payouts = Json(await Client.Payouts.ListAsync());
		var payout = (string?)payouts.SelectToken("payouts[0].id");
		var id = payout ?? "po_missing";

		Found(await Client.Payouts.GetAsync(id), payout != null);
		Found(await Client.Payouts.ListEntriesAsync(id), payout != null);
	}

	[Test]
	public async Task BankAccounts_AreListedAndRead()
	{
		var accounts = Json(await Client.BankAccounts.ListAsync());
		var account = (string?)accounts.SelectToken("bank_accounts[0].id");
		var id = account ?? "bact:missing";

		Found(await Client.BankAccounts.GetAsync(id), account != null);
		Found(await Client.BankAccounts.GetByV1IdAsync("missing"), false);
		Found(await Client.BankAccounts.DisableAsync("bact:missing"), false);
		Refused(await Client.BankAccounts.CreateAsync(Body<CreateBankAccountRequest>(new { idempotency_key = Key(), source_id = "bnon:missing" })), HttpStatusCode.BadRequest, HttpStatusCode.NotFound);
	}

	[Test]
	public async Task CashDrawerShifts_AreListed()
	{
		var location = await Sandbox.LocationAsync();
		var shifts = Json(await Client.CashDrawers.ListShiftsAsync(location));
		var shift = (string?)shifts.SelectToken("cash_drawer_shifts[0].id");
		var id = shift ?? "missing";

		Answered(await Client.CashDrawers.RetrieveShiftAsync(id, location));
		Answered(await Client.CashDrawers.ListShiftEventsAsync(id, location));
	}

	[Test]
	public async Task Events_AreEnabledSearchedAndDisabled()
	{
		Ok(await Client.Events.ListEventTypesAsync());
		Ok(await Client.Events.EnableEventsAsync());
		Ok(await Client.Events.SearchEventsAsync(Body<SearchEventsRequest>(new { limit = 5 })));
		Ok(await Client.Events.DisableEventsAsync());
		Ok(await Client.Events.EnableEventsAsync());
	}

	[Test]
	public async Task ApplePayDomain_WithoutTheVerificationFileIsNotRegistered()
	{
		var response = await Client.ApplePay.RegisterDomainAsync(Body<RegisterDomainRequest>(new { domain_name = "example.com" }));

		Assert.That(response.IsSuccess, Is.False, Describe(response));
	}

	[Test]
	public async Task UnknownOAuthCredentials_AreRefused()
	{
		Refused(await Client.OAuth.ObtainTokenAsync(Body<ObtainTokenRequest>(new { client_id = "sandbox-sq0idb-missing", client_secret = "missing", grant_type = ObtainTokenRequestGrantType.AuthorizationCode, code = "missing" })), HttpStatusCode.BadRequest, HttpStatusCode.Unauthorized, HttpStatusCode.NotFound);
		Refused(await Client.OAuth.RevokeTokenAsync(Body<RevokeTokenRequest>(new { client_id = "sandbox-sq0idb-missing", access_token = "missing" }),
			requestOptions: new SquareRequestOptions { Authorization = "Client missing" }), HttpStatusCode.BadRequest, HttpStatusCode.Unauthorized, HttpStatusCode.NotFound);
	}
}
