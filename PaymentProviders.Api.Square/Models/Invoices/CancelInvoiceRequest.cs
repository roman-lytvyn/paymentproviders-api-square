using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Describes a <c>CancelInvoice</c> request.</summary>
public class CancelInvoiceRequest
{
    /// <summary>The version of the invoice to cancel. If you do not know the version, you can call GetInvoice or ListInvoices.</summary>
    [JsonProperty("version")]
    public long? Version { get; set; }
}
