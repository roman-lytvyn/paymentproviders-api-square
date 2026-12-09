using System.Collections.Generic;
using PaymentProviders.Api.Square.Transport;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Optional query parameters of <c>Devices.ListDeviceCodesAsync</c>.</summary>
public class DevicesListDeviceCodesOptions
{
    /// <summary>A pagination cursor returned by a previous call to this endpoint. Provide this to retrieve the next set of results for your original query. See Paginating results for more information.</summary>
    public string? Cursor { get; set; }

    /// <summary>If specified, only returns DeviceCodes of the specified location. Returns DeviceCodes of all locations if empty.</summary>
    public string? LocationId { get; set; }

    /// <summary>If specified, only returns DeviceCodes targeting the specified product type. Returns DeviceCodes of all product types if empty.</summary>
    public string? ProductType { get; set; }

    /// <summary>If specified, returns DeviceCodes with the specified statuses. Returns DeviceCodes of status <c>PAIRED</c> and <c>UNPAIRED</c> if empty.</summary>
    /// <seealso cref="DeviceCodeStatus"/>
    public string? Status { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        SquareQuery.From(null)
            .Add("cursor", Cursor)
            .Add("location_id", LocationId)
            .Add("product_type", ProductType)
            .Add("status", Status)
            .Values;
}
