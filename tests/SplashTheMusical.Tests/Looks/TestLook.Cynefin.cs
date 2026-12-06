namespace SplashTheMusical.Tests.Looks;

public sealed partial class TestLook
{
	// The base theme gives the Cynefin domains fixed backgrounds that no other variable changes.
	static partial void AddCynefinThemeVariables(OrderedDictionary<string, MermaidValue> variables) =>
		variables["cynefin"] = Mapping(
			("complexBg", MermaidValue.FromString(PrimaryColor)),
			("confusionBg", MermaidValue.FromString(PrimaryColor)));
}
