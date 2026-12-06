namespace SplashTheMusical.Tests.Looks;

public static partial class LookCases
{
	/// <summary>A tree view with icons, a highlighted row and a descender in a directory's name. Its descriptions would be italic, which the attribute output draws upright.</summary>
	public const string TreeView = "---\nconfig:\n  treeView:\n    showIcons: true\n---\ntreeView-beta\n  my-project/\n    src/\n      index.ts\n      App.tsx :::highlight\n    package.json\n    README.md icon(none)\n";

	static partial void AddTreeView(List<(string Name, string Source)> cases) => cases.Add(("treeView", TreeView));
}
