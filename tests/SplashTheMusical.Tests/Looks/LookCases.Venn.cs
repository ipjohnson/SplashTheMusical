namespace SplashTheMusical.Tests.Looks;

public static partial class LookCases
{
	/// <summary>Three sets with a title, labelled unions, text nodes and a style.</summary>
	public const string Venn =
		"venn-beta\n  title Skills\n  set Frontend\n    text React\n  set Backend\n    text \"Node.js and SQL\"\n  set DevOps\n"
		+ "  union Frontend, Backend[\"Fullstack\"]\n    text REST\n  union Backend, DevOps\n  union Frontend, Backend, DevOps[\"All\"]\n"
		+ "  style DevOps fill:#45b7d1\n";

	static partial void AddVenn(List<(string Name, string Source)> cases) => cases.Add(("venn", Venn));
}
