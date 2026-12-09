namespace PaymentProviders.Api.Square.Webhooks;

/// <summary>The types of events Square sends in a webhook, as in <see cref="SquareEvent.Type"/>.</summary>
public static class SquareEventType
{
	public const string BankAccountCreated = "bank_account.created";

	public const string BankAccountDisabled = "bank_account.disabled";

	public const string BankAccountVerified = "bank_account.verified";

	public const string BookingCreated = "booking.created";

	public const string BookingCustomAttributeOwnedDeleted = "booking.custom_attribute.owned.deleted";

	public const string BookingCustomAttributeOwnedUpdated = "booking.custom_attribute.owned.updated";

	public const string BookingCustomAttributeVisibleDeleted = "booking.custom_attribute.visible.deleted";

	public const string BookingCustomAttributeVisibleUpdated = "booking.custom_attribute.visible.updated";

	public const string BookingCustomAttributeDefinitionOwnedCreated = "booking.custom_attribute_definition.owned.created";

	public const string BookingCustomAttributeDefinitionOwnedDeleted = "booking.custom_attribute_definition.owned.deleted";

	public const string BookingCustomAttributeDefinitionOwnedUpdated = "booking.custom_attribute_definition.owned.updated";

	public const string BookingCustomAttributeDefinitionVisibleCreated = "booking.custom_attribute_definition.visible.created";

	public const string BookingCustomAttributeDefinitionVisibleDeleted = "booking.custom_attribute_definition.visible.deleted";

	public const string BookingCustomAttributeDefinitionVisibleUpdated = "booking.custom_attribute_definition.visible.updated";

	public const string BookingUpdated = "booking.updated";

	public const string CardAutomaticallyUpdated = "card.automatically_updated";

	public const string CardCreated = "card.created";

	public const string CardDisabled = "card.disabled";

	public const string CardForgotten = "card.forgotten";

	public const string CardUpdated = "card.updated";

	public const string CatalogVersionUpdated = "catalog.version.updated";

	public const string CustomerCreated = "customer.created";

	public const string CustomerCustomAttributeDeleted = "customer.custom_attribute.deleted";

	public const string CustomerCustomAttributeOwnedDeleted = "customer.custom_attribute.owned.deleted";

	public const string CustomerCustomAttributeOwnedUpdated = "customer.custom_attribute.owned.updated";

	public const string CustomerCustomAttributePublicDeleted = "customer.custom_attribute.public.deleted";

	public const string CustomerCustomAttributePublicUpdated = "customer.custom_attribute.public.updated";

	public const string CustomerCustomAttributeUpdated = "customer.custom_attribute.updated";

	public const string CustomerCustomAttributeVisibleDeleted = "customer.custom_attribute.visible.deleted";

	public const string CustomerCustomAttributeVisibleUpdated = "customer.custom_attribute.visible.updated";

	public const string CustomerCustomAttributeDefinitionCreated = "customer.custom_attribute_definition.created";

	public const string CustomerCustomAttributeDefinitionDeleted = "customer.custom_attribute_definition.deleted";

	public const string CustomerCustomAttributeDefinitionOwnedCreated = "customer.custom_attribute_definition.owned.created";

	public const string CustomerCustomAttributeDefinitionOwnedDeleted = "customer.custom_attribute_definition.owned.deleted";

	public const string CustomerCustomAttributeDefinitionOwnedUpdated = "customer.custom_attribute_definition.owned.updated";

	public const string CustomerCustomAttributeDefinitionPublicCreated = "customer.custom_attribute_definition.public.created";

	public const string CustomerCustomAttributeDefinitionPublicDeleted = "customer.custom_attribute_definition.public.deleted";

	public const string CustomerCustomAttributeDefinitionPublicUpdated = "customer.custom_attribute_definition.public.updated";

	public const string CustomerCustomAttributeDefinitionUpdated = "customer.custom_attribute_definition.updated";

	public const string CustomerCustomAttributeDefinitionVisibleCreated = "customer.custom_attribute_definition.visible.created";

	public const string CustomerCustomAttributeDefinitionVisibleDeleted = "customer.custom_attribute_definition.visible.deleted";

	public const string CustomerCustomAttributeDefinitionVisibleUpdated = "customer.custom_attribute_definition.visible.updated";

	public const string CustomerDeleted = "customer.deleted";

	public const string CustomerUpdated = "customer.updated";

	public const string DeviceCodePaired = "device.code.paired";

	public const string DeviceCreated = "device.created";

	public const string DisputeCreated = "dispute.created";

	public const string DisputeEvidenceAdded = "dispute.evidence.added";

	public const string DisputeEvidenceCreated = "dispute.evidence.created";

	public const string DisputeEvidenceDeleted = "dispute.evidence.deleted";

	public const string DisputeEvidenceRemoved = "dispute.evidence.removed";

	public const string DisputeStateChanged = "dispute.state.changed";

	public const string DisputeStateUpdated = "dispute.state.updated";

	public const string GiftCardActivityCreated = "gift_card.activity.created";

	public const string GiftCardActivityUpdated = "gift_card.activity.updated";

	public const string GiftCardCreated = "gift_card.created";

	public const string GiftCardCustomerLinked = "gift_card.customer_linked";

	public const string GiftCardCustomerUnlinked = "gift_card.customer_unlinked";

	public const string GiftCardUpdated = "gift_card.updated";

	public const string InventoryCountUpdated = "inventory.count.updated";

	public const string InvoiceCanceled = "invoice.canceled";

	public const string InvoiceCreated = "invoice.created";

	public const string InvoiceDeleted = "invoice.deleted";

	public const string InvoicePaymentMade = "invoice.payment_made";

	public const string InvoicePublished = "invoice.published";

	public const string InvoiceRefunded = "invoice.refunded";

	public const string InvoiceScheduledChargeFailed = "invoice.scheduled_charge_failed";

	public const string InvoiceUpdated = "invoice.updated";

	public const string JobCreated = "job.created";

	public const string JobUpdated = "job.updated";

	public const string LaborScheduledShiftCreated = "labor.scheduled_shift.created";

	public const string LaborScheduledShiftDeleted = "labor.scheduled_shift.deleted";

	public const string LaborScheduledShiftPublished = "labor.scheduled_shift.published";

	public const string LaborScheduledShiftUpdated = "labor.scheduled_shift.updated";

	public const string LaborShiftCreated = "labor.shift.created";

	public const string LaborShiftDeleted = "labor.shift.deleted";

	public const string LaborShiftUpdated = "labor.shift.updated";

	public const string LaborTimecardCreated = "labor.timecard.created";

	public const string LaborTimecardDeleted = "labor.timecard.deleted";

	public const string LaborTimecardUpdated = "labor.timecard.updated";

	public const string LocationCreated = "location.created";

	public const string LocationCustomAttributeOwnedDeleted = "location.custom_attribute.owned.deleted";

	public const string LocationCustomAttributeOwnedUpdated = "location.custom_attribute.owned.updated";

	public const string LocationCustomAttributeVisibleDeleted = "location.custom_attribute.visible.deleted";

	public const string LocationCustomAttributeVisibleUpdated = "location.custom_attribute.visible.updated";

	public const string LocationCustomAttributeDefinitionOwnedCreated = "location.custom_attribute_definition.owned.created";

	public const string LocationCustomAttributeDefinitionOwnedDeleted = "location.custom_attribute_definition.owned.deleted";

	public const string LocationCustomAttributeDefinitionOwnedUpdated = "location.custom_attribute_definition.owned.updated";

	public const string LocationCustomAttributeDefinitionVisibleCreated = "location.custom_attribute_definition.visible.created";

	public const string LocationCustomAttributeDefinitionVisibleDeleted = "location.custom_attribute_definition.visible.deleted";

	public const string LocationCustomAttributeDefinitionVisibleUpdated = "location.custom_attribute_definition.visible.updated";

	public const string LocationUpdated = "location.updated";

	public const string LoyaltyAccountCreated = "loyalty.account.created";

	public const string LoyaltyAccountDeleted = "loyalty.account.deleted";

	public const string LoyaltyAccountUpdated = "loyalty.account.updated";

	public const string LoyaltyEventCreated = "loyalty.event.created";

	public const string LoyaltyProgramCreated = "loyalty.program.created";

	public const string LoyaltyProgramUpdated = "loyalty.program.updated";

	public const string LoyaltyPromotionCreated = "loyalty.promotion.created";

	public const string LoyaltyPromotionUpdated = "loyalty.promotion.updated";

	public const string MerchantCustomAttributeOwnedDeleted = "merchant.custom_attribute.owned.deleted";

	public const string MerchantCustomAttributeOwnedUpdated = "merchant.custom_attribute.owned.updated";

	public const string MerchantCustomAttributeVisibleDeleted = "merchant.custom_attribute.visible.deleted";

	public const string MerchantCustomAttributeVisibleUpdated = "merchant.custom_attribute.visible.updated";

	public const string MerchantCustomAttributeDefinitionOwnedCreated = "merchant.custom_attribute_definition.owned.created";

	public const string MerchantCustomAttributeDefinitionOwnedDeleted = "merchant.custom_attribute_definition.owned.deleted";

	public const string MerchantCustomAttributeDefinitionOwnedUpdated = "merchant.custom_attribute_definition.owned.updated";

	public const string MerchantCustomAttributeDefinitionVisibleCreated = "merchant.custom_attribute_definition.visible.created";

	public const string MerchantCustomAttributeDefinitionVisibleDeleted = "merchant.custom_attribute_definition.visible.deleted";

	public const string MerchantCustomAttributeDefinitionVisibleUpdated = "merchant.custom_attribute_definition.visible.updated";

	public const string OauthAuthorizationRevoked = "oauth.authorization.revoked";

	public const string OnlineCheckoutLocationSettingsUpdated = "online_checkout.location_settings.updated";

	public const string OnlineCheckoutMerchantSettingsUpdated = "online_checkout.merchant_settings.updated";

	public const string OrderCreated = "order.created";

	public const string OrderCustomAttributeOwnedDeleted = "order.custom_attribute.owned.deleted";

	public const string OrderCustomAttributeOwnedUpdated = "order.custom_attribute.owned.updated";

	public const string OrderCustomAttributeVisibleDeleted = "order.custom_attribute.visible.deleted";

	public const string OrderCustomAttributeVisibleUpdated = "order.custom_attribute.visible.updated";

	public const string OrderCustomAttributeDefinitionOwnedCreated = "order.custom_attribute_definition.owned.created";

	public const string OrderCustomAttributeDefinitionOwnedDeleted = "order.custom_attribute_definition.owned.deleted";

	public const string OrderCustomAttributeDefinitionOwnedUpdated = "order.custom_attribute_definition.owned.updated";

	public const string OrderCustomAttributeDefinitionVisibleCreated = "order.custom_attribute_definition.visible.created";

	public const string OrderCustomAttributeDefinitionVisibleDeleted = "order.custom_attribute_definition.visible.deleted";

	public const string OrderCustomAttributeDefinitionVisibleUpdated = "order.custom_attribute_definition.visible.updated";

	public const string OrderFulfillmentUpdated = "order.fulfillment.updated";

	public const string OrderUpdated = "order.updated";

	public const string PaymentCreated = "payment.created";

	public const string PaymentUpdated = "payment.updated";

	public const string PayoutFailed = "payout.failed";

	public const string PayoutPaid = "payout.paid";

	public const string PayoutSent = "payout.sent";

	public const string RefundCreated = "refund.created";

	public const string RefundUpdated = "refund.updated";

	public const string SubscriptionCreated = "subscription.created";

	public const string SubscriptionUpdated = "subscription.updated";

	public const string TeamMemberCreated = "team_member.created";

	public const string TeamMemberUpdated = "team_member.updated";

	public const string TeamMemberWageSettingUpdated = "team_member.wage_setting.updated";

	public const string TerminalActionCreated = "terminal.action.created";

	public const string TerminalActionUpdated = "terminal.action.updated";

	public const string TerminalCheckoutCreated = "terminal.checkout.created";

	public const string TerminalCheckoutUpdated = "terminal.checkout.updated";

	public const string TerminalRefundCreated = "terminal.refund.created";

	public const string TerminalRefundUpdated = "terminal.refund.updated";

	public const string TransferOrderCreated = "transfer_order.created";

	public const string TransferOrderDeleted = "transfer_order.deleted";

	public const string TransferOrderUpdated = "transfer_order.updated";

	public const string VendorCreated = "vendor.created";

	public const string VendorUpdated = "vendor.updated";
}
