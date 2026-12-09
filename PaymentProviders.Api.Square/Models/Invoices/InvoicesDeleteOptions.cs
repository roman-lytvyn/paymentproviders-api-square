using System.Collections.Generic;
using PaymentProviders.Api.Square.Transport;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Optional query parameters of <c>Invoices.DeleteAsync</c>.</summary>
public class InvoicesDeleteOptions
{
    /// <summary>The version of the invoice to delete. If you do not know the version, you can call GetInvoice or ListInvoices.</summary>
    public long? Version { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        SquareQuery.From(null)
            .Add("version", Version)
            .Values;
}
