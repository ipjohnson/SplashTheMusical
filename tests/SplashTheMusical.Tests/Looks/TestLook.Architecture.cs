namespace SplashTheMusical.Tests.Looks;

public sealed partial class TestLook
{
	// The base theme gives the architecture diagram fixed colours that no other variable changes.
	static partial void AddArchitectureThemeVariables(OrderedDictionary<string, MermaidValue> variables) =>
		variables["archGroupBorderColor"] = MermaidValue.FromString(PrimaryColor);
}
