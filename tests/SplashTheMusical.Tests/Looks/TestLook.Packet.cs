namespace SplashTheMusical.Tests.Looks;

public sealed partial class TestLook
{
	static partial void AddPacketThemeVariables(OrderedDictionary<string, MermaidValue> variables) =>
		variables["packet"] = Mapping(
			("blockFillColor", MermaidValue.FromString(PrimaryColor)),
			("blockStrokeColor", MermaidValue.FromString(PrimaryBorderColor)));
}
