namespace SplashTheMusical.Tests.Looks;

public static partial class LookCases
{
	/// <summary>
	/// A sankey diagram with outlined labels. Its largest node is in the last column, so every label is outside the
	/// links, because the attribute output cannot blend a link onto a label as the stylesheet's <c>mix-blend-mode</c>
	/// does. It is wide, because the attribute output draws the nodes' edges without <c>shape-rendering: crispEdges</c>
	/// (#434).
	/// </summary>
	public const string Sankey = "---\nconfig:\n  sankey:\n    labelStyle: outlined\n    width: 1000\n---\nsankey\n  Solar,Grid,30\n  Wind,Grid,20\n  Wind,Storage,10\n";

	static partial void AddSankey(List<(string Name, string Source)> cases) => cases.Add(("sankey", Sankey));
}
