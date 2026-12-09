using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents a tender (i.e., a method of payment) used in a Square transaction.</summary>
public class Tender
{
    /// <summary>The tender's unique ID. It is the associated payment ID.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>The ID of the transaction's associated location.</summary>
    [JsonProperty("location_id")]
    public string? LocationId { get; set; }

    /// <summary>The ID of the tender's associated transaction.</summary>
    [JsonProperty("transaction_id")]
    public string? TransactionId { get; set; }

    /// <summary>The timestamp for when the tender was created, in RFC 3339 format.</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>An optional note associated with the tender at the time of payment.</summary>
    [JsonProperty("note")]
    public string? Note { get; set; }

    /// <summary>The total amount of the tender, including <c>tip_money</c>. If the tender has a <c>payment_id</c>, the <c>total_money</c> of the corresponding Payment will be equal to the <c>amount_money</c> of the tender.</summary>
    [JsonProperty("amount_money")]
    public Money? AmountMoney { get; set; }

    /// <summary>The tip's amount of the tender.</summary>
    [JsonProperty("tip_money")]
    public Money? TipMoney { get; set; }

    /// <summary>The amount of any Square processing fees applied to the tender. This field is not immediately populated when a new transaction is created. It is usually available after about ten seconds.</summary>
    [JsonProperty("processing_fee_money")]
    public Money? ProcessingFeeMoney { get; set; }

    /// <summary>If the tender is associated with a customer or represents a customer's card on file, this is the ID of the associated customer.</summary>
    [JsonProperty("customer_id")]
    public string? CustomerId { get; set; }

    /// <summary>The type of tender, such as <c>CARD</c> or <c>CASH</c>. See TenderType for possible values</summary>
    /// <seealso cref="TenderType"/>
    [JsonProperty("type")]
    public string? Type { get; set; }

    /// <summary>The details of the card tender. This value is present only if the value of <c>type</c> is <c>CARD</c>.</summary>
    [JsonProperty("card_details")]
    public TenderCardDetails? CardDetails { get; set; }

    /// <summary>The details of the cash tender. This value is present only if the value of <c>type</c> is <c>CASH</c>.</summary>
    [JsonProperty("cash_details")]
    public TenderCashDetails? CashDetails { get; set; }

    /// <summary>The details of the bank account tender. This value is present only if the value of <c>type</c> is <c>BANK_ACCOUNT</c>.</summary>
    [JsonProperty("bank_account_details")]
    public TenderBankAccountDetails? BankAccountDetails { get; set; }

    /// <summary>The details of a Buy Now Pay Later tender. This value is present only if the value of <c>type</c> is <c>BUY_NOW_PAY_LATER</c>.</summary>
    [JsonProperty("buy_now_pay_later_details")]
    public TenderBuyNowPayLaterDetails? BuyNowPayLaterDetails { get; set; }

    /// <summary>The details of a Square Account tender. This value is present only if the value of <c>type</c> is <c>SQUARE_ACCOUNT</c>.</summary>
    [JsonProperty("square_account_details")]
    public TenderSquareAccountDetails? SquareAccountDetails { get; set; }

    /// <summary>Additional recipients (other than the merchant) receiving a portion of this tender. For example, fees assessed on the purchase by a third party integration.</summary>
    [JsonProperty("additional_recipients")]
    public List<AdditionalRecipient>? AdditionalRecipients { get; set; }

    /// <summary>The ID of the Payment that corresponds to this tender. This value is only present for payments created with the v2 Payments API.</summary>
    [JsonProperty("payment_id")]
    public string? PaymentId { get; set; }
}
