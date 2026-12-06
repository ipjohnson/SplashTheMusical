namespace SplashTheMusical.Tests.Looks;

public static partial class LookCases
{
	public const string Requirement =
		"requirementDiagram\n  requirement r {\n    id: 1\n    text: the label stays readable\n  }\n  element e {\n    type: sim\n  }\n  element f {\n    type: word doc\n  }\n  e - satisfies -> r\n  f - verifies -> r\n";

	static partial void AddRequirement(List<(string Name, string Source)> cases) => cases.Add(("requirement", Requirement));
}
