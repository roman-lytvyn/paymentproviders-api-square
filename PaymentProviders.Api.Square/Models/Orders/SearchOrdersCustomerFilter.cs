using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>A filter based on the order <c>customer_id</c> and any tender <c>customer_id</c> associated with the order. It does not filter based on the FulfillmentRecipient <c>customer_id</c>.</summary>
public class SearchOrdersCustomerFilter
{
    /// <summary>A list of customer IDs to filter by. Max: 10 customer ids.</summary>
    [JsonProperty("customer_ids")]
    public List<string>? CustomerIds { get; set; }
}
