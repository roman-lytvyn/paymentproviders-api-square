using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Query parameters for searching transfer orders</summary>
public class TransferOrderQuery
{
    /// <summary>Filter criteria</summary>
    [JsonProperty("filter")]
    public TransferOrderFilter? Filter { get; set; }

    /// <summary>Sort configuration</summary>
    [JsonProperty("sort")]
    public TransferOrderSort? Sort { get; set; }
}
