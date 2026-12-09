using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Response for starting a transfer order.</summary>
public class StartTransferOrderResponse
{
    /// <summary>The updated transfer order with status changed to STARTED</summary>
    [JsonProperty("transfer_order")]
    public TransferOrder? TransferOrder { get; set; }

    /// <summary>Any errors that occurred during the request</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }
}
