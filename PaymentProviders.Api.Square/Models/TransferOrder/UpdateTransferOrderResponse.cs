using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Response for updating a transfer order</summary>
public class UpdateTransferOrderResponse
{
    /// <summary>The updated transfer order</summary>
    [JsonProperty("transfer_order")]
    public TransferOrder? TransferOrder { get; set; }

    /// <summary>Any errors that occurred during the request</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }
}
