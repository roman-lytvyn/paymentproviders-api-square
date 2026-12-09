using System;
using System.Net.Http;
using PaymentProviders.Api.Square.Services.Api;
using Refit;

namespace PaymentProviders.Api.Square.Transport;

internal sealed partial class SquareTransport
{
    internal ISquareOAuthApi OAuthApi { get; private set; } = null!;
    internal ISquareApplePayApi ApplePayApi { get; private set; } = null!;
    internal ISquareBankAccountsApi BankAccountsApi { get; private set; } = null!;
    internal ISquareBookingsApi BookingsApi { get; private set; } = null!;
    internal ISquareBookingCustomAttributesApi BookingCustomAttributesApi { get; private set; } = null!;
    internal ISquareCardsApi CardsApi { get; private set; } = null!;
    internal ISquareCashDrawersApi CashDrawersApi { get; private set; } = null!;
    internal ISquareCatalogApi CatalogApi { get; private set; } = null!;
    internal ISquareChannelsApi ChannelsApi { get; private set; } = null!;
    internal ISquareCustomersApi CustomersApi { get; private set; } = null!;
    internal ISquareCustomerCustomAttributesApi CustomerCustomAttributesApi { get; private set; } = null!;
    internal ISquareCustomerGroupsApi CustomerGroupsApi { get; private set; } = null!;
    internal ISquareCustomerSegmentsApi CustomerSegmentsApi { get; private set; } = null!;
    internal ISquareDevicesApi DevicesApi { get; private set; } = null!;
    internal ISquareDisputesApi DisputesApi { get; private set; } = null!;
    internal ISquareEventsApi EventsApi { get; private set; } = null!;
    internal ISquareGiftCardsApi GiftCardsApi { get; private set; } = null!;
    internal ISquareGiftCardActivitiesApi GiftCardActivitiesApi { get; private set; } = null!;
    internal ISquareInventoryApi InventoryApi { get; private set; } = null!;
    internal ISquareInvoicesApi InvoicesApi { get; private set; } = null!;
    internal ISquareLaborApi LaborApi { get; private set; } = null!;
    internal ISquareLocationsApi LocationsApi { get; private set; } = null!;
    internal ISquareLocationCustomAttributesApi LocationCustomAttributesApi { get; private set; } = null!;
    internal ISquareLoyaltyApi LoyaltyApi { get; private set; } = null!;
    internal ISquareMerchantsApi MerchantsApi { get; private set; } = null!;
    internal ISquareMerchantCustomAttributesApi MerchantCustomAttributesApi { get; private set; } = null!;
    internal ISquareCheckoutApi CheckoutApi { get; private set; } = null!;
    internal ISquareOrdersApi OrdersApi { get; private set; } = null!;
    internal ISquareOrderCustomAttributesApi OrderCustomAttributesApi { get; private set; } = null!;
    internal ISquarePaymentsApi PaymentsApi { get; private set; } = null!;
    internal ISquarePayoutsApi PayoutsApi { get; private set; } = null!;
    internal ISquareRefundsApi RefundsApi { get; private set; } = null!;
    internal ISquareSitesApi SitesApi { get; private set; } = null!;
    internal ISquareSnippetsApi SnippetsApi { get; private set; } = null!;
    internal ISquareSubscriptionsApi SubscriptionsApi { get; private set; } = null!;
    internal ISquareTeamApi TeamApi { get; private set; } = null!;
    internal ISquareTerminalApi TerminalApi { get; private set; } = null!;
    internal ISquareTransferOrderApi TransferOrderApi { get; private set; } = null!;
    internal ISquareVendorsApi VendorsApi { get; private set; } = null!;
    internal ISquareWebhookSubscriptionsApi WebhookSubscriptionsApi { get; private set; } = null!;

    private void CreateApis(Func<string, HttpClient> client, RefitSettings refitSettings)
    {
        OAuthApi = RestService.For<ISquareOAuthApi>(client("default"), refitSettings);
        ApplePayApi = RestService.For<ISquareApplePayApi>(client("default"), refitSettings);
        BankAccountsApi = RestService.For<ISquareBankAccountsApi>(client("default"), refitSettings);
        BookingsApi = RestService.For<ISquareBookingsApi>(client("default"), refitSettings);
        BookingCustomAttributesApi = RestService.For<ISquareBookingCustomAttributesApi>(client("default"), refitSettings);
        CardsApi = RestService.For<ISquareCardsApi>(client("default"), refitSettings);
        CashDrawersApi = RestService.For<ISquareCashDrawersApi>(client("default"), refitSettings);
        CatalogApi = RestService.For<ISquareCatalogApi>(client("default"), refitSettings);
        ChannelsApi = RestService.For<ISquareChannelsApi>(client("default"), refitSettings);
        CustomersApi = RestService.For<ISquareCustomersApi>(client("default"), refitSettings);
        CustomerCustomAttributesApi = RestService.For<ISquareCustomerCustomAttributesApi>(client("default"), refitSettings);
        CustomerGroupsApi = RestService.For<ISquareCustomerGroupsApi>(client("default"), refitSettings);
        CustomerSegmentsApi = RestService.For<ISquareCustomerSegmentsApi>(client("default"), refitSettings);
        DevicesApi = RestService.For<ISquareDevicesApi>(client("default"), refitSettings);
        DisputesApi = RestService.For<ISquareDisputesApi>(client("default"), refitSettings);
        EventsApi = RestService.For<ISquareEventsApi>(client("default"), refitSettings);
        GiftCardsApi = RestService.For<ISquareGiftCardsApi>(client("default"), refitSettings);
        GiftCardActivitiesApi = RestService.For<ISquareGiftCardActivitiesApi>(client("default"), refitSettings);
        InventoryApi = RestService.For<ISquareInventoryApi>(client("default"), refitSettings);
        InvoicesApi = RestService.For<ISquareInvoicesApi>(client("default"), refitSettings);
        LaborApi = RestService.For<ISquareLaborApi>(client("default"), refitSettings);
        LocationsApi = RestService.For<ISquareLocationsApi>(client("default"), refitSettings);
        LocationCustomAttributesApi = RestService.For<ISquareLocationCustomAttributesApi>(client("default"), refitSettings);
        LoyaltyApi = RestService.For<ISquareLoyaltyApi>(client("default"), refitSettings);
        MerchantsApi = RestService.For<ISquareMerchantsApi>(client("default"), refitSettings);
        MerchantCustomAttributesApi = RestService.For<ISquareMerchantCustomAttributesApi>(client("default"), refitSettings);
        CheckoutApi = RestService.For<ISquareCheckoutApi>(client("default"), refitSettings);
        OrdersApi = RestService.For<ISquareOrdersApi>(client("default"), refitSettings);
        OrderCustomAttributesApi = RestService.For<ISquareOrderCustomAttributesApi>(client("default"), refitSettings);
        PaymentsApi = RestService.For<ISquarePaymentsApi>(client("default"), refitSettings);
        PayoutsApi = RestService.For<ISquarePayoutsApi>(client("default"), refitSettings);
        RefundsApi = RestService.For<ISquareRefundsApi>(client("default"), refitSettings);
        SitesApi = RestService.For<ISquareSitesApi>(client("default"), refitSettings);
        SnippetsApi = RestService.For<ISquareSnippetsApi>(client("default"), refitSettings);
        SubscriptionsApi = RestService.For<ISquareSubscriptionsApi>(client("default"), refitSettings);
        TeamApi = RestService.For<ISquareTeamApi>(client("default"), refitSettings);
        TerminalApi = RestService.For<ISquareTerminalApi>(client("default"), refitSettings);
        TransferOrderApi = RestService.For<ISquareTransferOrderApi>(client("default"), refitSettings);
        VendorsApi = RestService.For<ISquareVendorsApi>(client("default"), refitSettings);
        WebhookSubscriptionsApi = RestService.For<ISquareWebhookSubscriptionsApi>(client("default"), refitSettings);
    }
}
