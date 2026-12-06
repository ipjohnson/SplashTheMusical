namespace SplashTheMusical.Tests.Looks;

public static partial class LookCases
{
	/// <summary>Every entity type, a lane of a namespace, inline data, a data block, a frame with two sources and a reset frame.</summary>
	public const string EventModeling =
		"eventmodeling\ntf 01 ui CartScreen\ntf 02 cmd AddItem { \"sku\": \"A-1\", \"count\": 2 }\ntf 03 evt ItemAdded [[ItemAdded]]\n"
		+ "tf 04 rmo CartItems ->> 03\ntf 05 pcr Pricing ->> 04\ntf 06 evt Billing.InvoiceSent ->> 05 ->> 03\nrf 07 ui Receipt\n\n"
		+ "data ItemAdded {\n  sku: string\n  count: number\n}\n";

	static partial void AddEventModeling(List<(string Name, string Source)> cases) => cases.Add(("eventmodeling", EventModeling));
}
