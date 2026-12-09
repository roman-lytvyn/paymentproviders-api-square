using PaymentProviders.Api.Square.Models;

namespace PaymentProviders.Api.Square.IntegrationTests;

/// <summary>A card payment of $88.xx makes the sandbox open a dispute against it.</summary>
public class DisputesTests : TestsBase
{
	private static async Task<string> OpenDisputeAsync(long cents)
	{
		var payment = await Sandbox.PayAsync(cents);
		string? dispute = null;
		await Settled(async () =>
		{
			var disputes = Json(await Client.Disputes.ListAsync());
			dispute = (string?)disputes.SelectTokens("disputes[*]").FirstOrDefault(d => (string?)d.SelectToken("disputed_payment.payment_id") == payment)?["id"];
			return dispute != null;
		}, "the dispute of the payment");
		return dispute!;
	}

	[Test]
	public async Task Dispute_TakesEvidenceAndIsSubmitted()
	{
		var disputes = Client.Disputes;
		var id = await OpenDisputeAsync(8803);

		Ok(await disputes.RetrieveAsync(id));
		var text = Get(await disputes.CreateEvidenceTextAsync(id, Body<CreateDisputeEvidenceTextRequest>(new { idempotency_key = Key(), evidence_type = DisputeEvidenceType.GenericEvidence, evidence_text = "evidence_won" })), "evidence.id");
		var file = Get(await disputes.CreateEvidenceFileAsync(id, Body<CreateDisputeEvidenceFileRequest>(new { idempotency_key = Key(), evidence_type = DisputeEvidenceType.GenericEvidence, content_type = "image/png" }), Png()), "evidence.id");

		Ok(await disputes.ListEvidenceAsync(id));
		Ok(await disputes.RetrieveEvidenceAsync(id, text));
		Ok(await disputes.DeleteEvidenceAsync(id, file));
		Ok(await disputes.SubmitEvidenceAsync(id));
	}

	[Test]
	public async Task Dispute_IsAccepted() => Ok(await Client.Disputes.AcceptAsync(await OpenDisputeAsync(8801)));
}
