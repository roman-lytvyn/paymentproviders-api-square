namespace PaymentProviders.Api.Square.Models;

/// <summary>The <c>line_item_application</c> describes what order line items this fulfillment applies to. It can be <c>ALL</c> or <c>ENTRY_LIST</c> with a supplied list of fulfillment entries.</summary>
public static class FulfillmentFulfillmentLineItemApplication
{
    public const string All = "ALL";

    public const string EntryList = "ENTRY_LIST";
}
