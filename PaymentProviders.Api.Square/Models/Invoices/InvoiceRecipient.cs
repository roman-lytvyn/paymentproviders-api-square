using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents a snapshot of customer data. This object stores customer data that is displayed on the invoice and that Square uses to deliver the invoice. When you provide a customer ID for a draft invoice, Square retrieves the associated customer profile and populates the remaining <c>InvoiceRecipient</c> fields. You cannot update these fields after the invoice is published. Square updates the customer ID in response to a merge operation, but does not update other fields.</summary>
public class InvoiceRecipient
{
    /// <summary>The ID of the customer. This is the customer profile ID that you provide when creating a draft invoice.</summary>
    [JsonProperty("customer_id")]
    public string? CustomerId { get; set; }

    /// <summary>The recipient's given (that is, first) name.</summary>
    [JsonProperty("given_name")]
    public string? GivenName { get; set; }

    /// <summary>The recipient's family (that is, last) name.</summary>
    [JsonProperty("family_name")]
    public string? FamilyName { get; set; }

    /// <summary>The recipient's email address.</summary>
    [JsonProperty("email_address")]
    public string? EmailAddress { get; set; }

    /// <summary>The recipient's physical address.</summary>
    [JsonProperty("address")]
    public Address? Address { get; set; }

    /// <summary>The recipient's phone number.</summary>
    [JsonProperty("phone_number")]
    public string? PhoneNumber { get; set; }

    /// <summary>The name of the recipient's company.</summary>
    [JsonProperty("company_name")]
    public string? CompanyName { get; set; }

    /// <summary>The recipient's tax IDs. The country of the seller account determines whether this field is available for the customer. For more information, see Invoice recipient tax IDs.</summary>
    [JsonProperty("tax_ids")]
    public InvoiceRecipientTaxIds? TaxIds { get; set; }
}
