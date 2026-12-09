using System.Collections.Generic;
using PaymentProviders.Api.Square.Transport;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Optional query parameters of <c>Inventory.ListAdjustmentReasonsAsync</c>.</summary>
public class InventoryListAdjustmentReasonsOptions
{
    /// <summary>Indicates whether the response should include deleted custom inventory adjustment reasons. The default value is <c>false</c>.</summary>
    public bool? IncludeDeleted { get; set; }

    /// <summary>Indicates whether the response should include Square-generated system inventory adjustment reason codes that cannot be used to write adjustments from the Connect API, such as <c>SALE</c>, <c>RECOUNT</c>, <c>TRANSFER</c>, <c>IN_TRANSIT</c>, and <c>CANCELED_SALE</c>. The default value is <c>false</c>.</summary>
    public bool? IncludeSystemCodes { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        SquareQuery.From(null)
            .Add("include_deleted", IncludeDeleted)
            .Add("include_system_codes", IncludeSystemCodes)
            .Values;
}
