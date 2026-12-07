namespace SplashTheMusical.Tests.Looks;

public sealed partial class TestLook
{
	// The base theme gives the event modeling boxes and lanes fixed colours that no other variable changes.
	static partial void AddEventModelingThemeVariables(OrderedDictionary<string, MermaidValue> variables)
	{
		variables["emCommandFill"] = MermaidValue.FromString(PrimaryColor);
		variables["emCommandStroke"] = MermaidValue.FromString(PrimaryBorderColor);
		variables["emSwimlaneBackgroundStroke"] = MermaidValue.FromString(PrimaryBorderColor);
	}
}
