// Upstream: packages/mermaid/src/diagrams/treeView/icons.ts
using SplashTheMusical.Config;
using SplashTheMusical.Icons;

namespace SplashTheMusical.Diagrams.TreeView;

/// <summary>
/// The icons of <c>icons.ts</c>: the <c>mermaid-treeview</c> pack the renderer registers, and <c>getNodeIcon</c>, which
/// picks the icon of a node from its <c>icon(…)</c>, the config's <c>showIcons</c>, <c>filenameIcons</c>,
/// <c>extensionIcons</c> and <c>defaultIconPack</c>.
/// </summary>
internal static class TreeViewIcons
{
	public const string Prefix = "mermaid-treeview";
	private const string FolderName = "folder";
	private const string FileName = "file";

	private static MermaidIcon MakeFolder() => new(
		"""<path fill="currentColor" d="M10.59 4.59A2 2 0 0 0 9.17 4H4a2 2 0 0 0-2 2v12a2 2 0 0 0 2 2h16a2 2 0 0 0 2-2V8a2 2 0 0 0-2-2h-7.17z"/>""",
		24,
		24);

	private static MermaidIcon MakeFile() => new(
		"""<path fill="currentColor" fill-rule="evenodd" d="M6 2a2 2 0 0 0-2 2v16a2 2 0 0 0 2 2h12a2 2 0 0 0 2-2V8.83a2 2 0 0 0-.59-1.42l-4.82-4.82A2 2 0 0 0 13.17 2H6Zm7.5 1.9l4.6 4.6h-3.6a1 1 0 0 1-1-1V3.9Z" clip-rule="evenodd"/>""",
		24,
		24);

	/// <summary><c>treeViewIcons</c>: <c>folder</c> and <c>file</c>, 24 units square, painted in <c>currentColor</c>.</summary>
	public static IconPack Pack => IconPack.TreeView;

	/// <summary>Makes <see cref="Pack"/>.</summary>
	internal static IconPack MakePack() => new(Prefix, [new(FolderName, MakeFolder()), new(FileName, MakeFile())]);

	/// <summary>
	/// The box of what an icon draws, as a browser measures it, in its view box's units: the outline of the pack's
	/// <c>folder</c> and <c>file</c>, and the whole view box of any other icon.
	/// </summary>
	public static (double X, double Y, double Width, double Height) Outline(MermaidIcon icon)
	{
		ArgumentNullException.ThrowIfNull(icon);
		if (ReferenceEquals(icon, Pack.GetIcon(FolderName)))
		{
			return (2, 4, 20, 16);
		}

		if (ReferenceEquals(icon, Pack.GetIcon(FileName)))
		{
			return (4, 2, 16, 20);
		}

		var (left, top, width, height, _) = icon.Drawing();
		return (left, top, width, height);
	}

	/// <summary>
	/// <c>getNodeIcon</c>: the qualified icon name of a node, or <c>null</c> when it draws none. An <c>icon(…)</c> wins,
	/// and <c>none</c> hides the icon. Otherwise, with <c>showIcons</c>, a file takes the icon of its name in
	/// <c>filenameIcons</c>, then of its extension in <c>extensionIcons</c>, and a node falls back to the pack's
	/// <c>folder</c> or <c>file</c>.
	/// </summary>
	public static string? For(string? icon, string name, TreeViewNodeType nodeType, TreeViewDiagramConfig config)
	{
		var pack = config.DefaultIconPack ?? "";
		if (icon == "none")
		{
			return null;
		}

		if (!string.IsNullOrEmpty(icon))
		{
			return Qualify(icon, pack);
		}

		if (config.ShowIcons != true)
		{
			return null;
		}

		if (nodeType == TreeViewNodeType.File && Detect(name, config) is { Length: > 0 } detected)
		{
			return detected == "none" ? null : Qualify(detected, pack);
		}

		return Prefix + ":" + (nodeType == TreeViewNodeType.Directory ? FolderName : FileName);
	}

	/// <summary><c>detectIcon</c>: the non-empty icon of the name, then of the lower-case extension with its dot, then without it.</summary>
	private static string? Detect(string name, TreeViewDiagramConfig config)
	{
		if (config.FilenameIcons is { } names && names.TryGetValue(name, out var byName) && byName.Length > 0)
		{
			return byName;
		}

		var dot = name.LastIndexOf('.');
		if (dot <= 0 || config.ExtensionIcons is not { } extensions)
		{
			return null;
		}

		var extension = name[dot..].ToLowerInvariant();
		return extensions.TryGetValue(extension, out var withDot) ? withDot
			: extensions.TryGetValue(extension[1..], out var withoutDot) ? withoutDot
			: null;
	}

	/// <summary><c>qualifyIcon</c>: a name with a prefix as it is, one of the pack's names or any name without a default pack in the pack, and any other in the default pack.</summary>
	private static string Qualify(string icon, string defaultPack) =>
		icon.Contains(':', StringComparison.Ordinal) ? icon
			: Pack.GetIcon(icon) is not null || defaultPack.Length == 0 ? Prefix + ":" + icon
			: defaultPack + ":" + icon;
}
