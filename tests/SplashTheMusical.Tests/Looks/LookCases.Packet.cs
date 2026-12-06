namespace SplashTheMusical.Tests.Looks;

public static partial class LookCases
{
	/// <summary>A packet whose blocks cross a row's end, with single bits and a title, which the look's corners round.</summary>
	public const string Packet = "packet\n  title TCP header\n  0-15: \"Source Port\"\n  16-31: \"Destination Port\"\n  32-63: \"Sequence Number\"\n  64-67: \"Offset\"\n  68-73: \"Reserved\"\n  74: \"URG\"\n  75: \"ACK\"\n  76-95: \"Window\"\n";

	static partial void AddPacket(List<(string Name, string Source)> cases) => cases.Add(("packet", Packet));
}
