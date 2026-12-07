namespace SplashTheMusical.Tests.Looks;

public sealed partial class TestLook
{
	static partial void AddTreeViewThemeVariables(OrderedDictionary<string, MermaidValue> variables) =>
		variables["treeView"] = Mapping(
			("lineColor", MermaidValue.FromString(LineColor)),
			("highlightBg", MermaidValue.FromString(PrimaryColor)),
			("highlightStroke", MermaidValue.FromString(PrimaryBorderColor)));
}
