using PaymentProviders.Api.Square.Services;
using PaymentProviders.Api.Square.Transport;

namespace PaymentProviders.Api.Square;

public sealed partial class SquareApiClient
{
    public OAuthService OAuth { get; private set; } = null!;

    public ApplePayService ApplePay { get; private set; } = null!;

    public BankAccountsService BankAccounts { get; private set; } = null!;

    public BookingsService Bookings { get; private set; } = null!;

    public BookingCustomAttributesService BookingCustomAttributes { get; private set; } = null!;

    public CardsService Cards { get; private set; } = null!;

    public CashDrawersService CashDrawers { get; private set; } = null!;

    public CatalogService Catalog { get; private set; } = null!;

    public ChannelsService Channels { get; private set; } = null!;

    public CustomersService Customers { get; private set; } = null!;

    public CustomerCustomAttributesService CustomerCustomAttributes { get; private set; } = null!;

    public CustomerGroupsService CustomerGroups { get; private set; } = null!;

    public CustomerSegmentsService CustomerSegments { get; private set; } = null!;

    public DevicesService Devices { get; private set; } = null!;

    public DisputesService Disputes { get; private set; } = null!;

    public EventsService Events { get; private set; } = null!;

    public GiftCardsService GiftCards { get; private set; } = null!;

    public GiftCardActivitiesService GiftCardActivities { get; private set; } = null!;

    public InventoryService Inventory { get; private set; } = null!;

    public InvoicesService Invoices { get; private set; } = null!;

    public LaborService Labor { get; private set; } = null!;

    public LocationsService Locations { get; private set; } = null!;

    public LocationCustomAttributesService LocationCustomAttributes { get; private set; } = null!;

    public LoyaltyService Loyalty { get; private set; } = null!;

    public MerchantsService Merchants { get; private set; } = null!;

    public MerchantCustomAttributesService MerchantCustomAttributes { get; private set; } = null!;

    public CheckoutService Checkout { get; private set; } = null!;

    public OrdersService Orders { get; private set; } = null!;

    public OrderCustomAttributesService OrderCustomAttributes { get; private set; } = null!;

    public PaymentsService Payments { get; private set; } = null!;

    public PayoutsService Payouts { get; private set; } = null!;

    public RefundsService Refunds { get; private set; } = null!;

    public SitesService Sites { get; private set; } = null!;

    public SnippetsService Snippets { get; private set; } = null!;

    public SubscriptionsService Subscriptions { get; private set; } = null!;

    public TeamService Team { get; private set; } = null!;

    public TerminalService Terminal { get; private set; } = null!;

    public TransferOrderService TransferOrder { get; private set; } = null!;

    public VendorsService Vendors { get; private set; } = null!;

    public WebhookSubscriptionsService WebhookSubscriptions { get; private set; } = null!;

    private void CreateServices(SquareTransport transport)
    {
        OAuth = new OAuthService(transport);
        ApplePay = new ApplePayService(transport);
        BankAccounts = new BankAccountsService(transport);
        Bookings = new BookingsService(transport);
        BookingCustomAttributes = new BookingCustomAttributesService(transport);
        Cards = new CardsService(transport);
        CashDrawers = new CashDrawersService(transport);
        Catalog = new CatalogService(transport);
        Channels = new ChannelsService(transport);
        Customers = new CustomersService(transport);
        CustomerCustomAttributes = new CustomerCustomAttributesService(transport);
        CustomerGroups = new CustomerGroupsService(transport);
        CustomerSegments = new CustomerSegmentsService(transport);
        Devices = new DevicesService(transport);
        Disputes = new DisputesService(transport);
        Events = new EventsService(transport);
        GiftCards = new GiftCardsService(transport);
        GiftCardActivities = new GiftCardActivitiesService(transport);
        Inventory = new InventoryService(transport);
        Invoices = new InvoicesService(transport);
        Labor = new LaborService(transport);
        Locations = new LocationsService(transport);
        LocationCustomAttributes = new LocationCustomAttributesService(transport);
        Loyalty = new LoyaltyService(transport);
        Merchants = new MerchantsService(transport);
        MerchantCustomAttributes = new MerchantCustomAttributesService(transport);
        Checkout = new CheckoutService(transport);
        Orders = new OrdersService(transport);
        OrderCustomAttributes = new OrderCustomAttributesService(transport);
        Payments = new PaymentsService(transport);
        Payouts = new PayoutsService(transport);
        Refunds = new RefundsService(transport);
        Sites = new SitesService(transport);
        Snippets = new SnippetsService(transport);
        Subscriptions = new SubscriptionsService(transport);
        Team = new TeamService(transport);
        Terminal = new TerminalService(transport);
        TransferOrder = new TransferOrderService(transport);
        Vendors = new VendorsService(transport);
        WebhookSubscriptions = new WebhookSubscriptionsService(transport);
    }
}
