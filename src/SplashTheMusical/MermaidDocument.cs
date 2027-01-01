using SplashTheMusical.Animations;

namespace SplashTheMusical;

/// <summary>
/// The base of every diagram's document. It holds what all diagram types share: the front matter, the directives,
/// the annotations of the whole diagram and the accessibility text. The model keeps what the source said, so the writer
/// can write it back.
/// </summary>
public abstract class MermaidDocument
{
	// What few documents have, in one object, because each field here adds 8 bytes to both documents of every parse.
	private RareParts? _rare;

	/// <summary>
	/// The id of mermaid.js's detector for the diagram, such as <c>info</c> or <c>flowchart-v2</c>. The config is resolved
	/// for it, and the <see cref="Diagrams.IDiagramModule"/> of the same <see cref="Diagrams.IDiagramModule.DiagramType"/>
	/// writes and renders the document.
	/// </summary>
	public abstract string DiagramType { get; }

	/// <summary>
	/// Whether the type is drawn one level at a time, so <see cref="RenderOptions.Focus"/> names the level drawn and the
	/// config block that <see cref="DiagramType"/> names sets its focus and its frame.
	/// </summary>
	internal virtual bool DrawnInLevels => false;

	/// <summary>
	/// The <c>title</c> of the front matter, as mermaid.js reads it: the value's string form, or <c>null</c> when the value
	/// is missing, <c>false</c>, <c>0</c> or empty.
	/// </summary>
	public string? Title { get; set; }

	/// <summary>The <c>displayMode</c> of the front matter, read as <see cref="Title"/> is. mermaid.js sets it as <c>gantt.displayMode</c>.</summary>
	public string? DisplayMode { get; set; }

	/// <summary>The <c>config</c> mapping of the front matter, or <c>null</c> when there is none.</summary>
	public MermaidValue? FrontMatterConfig { get; set; }

	/// <summary>
	/// The <c>animation</c> value of the front matter as the source wrote it, or <c>null</c> when there is none or it is
	/// null. mermaid.js ignores it. The writer writes it back.
	/// </summary>
	public MermaidValue? FrontMatterAnimation
	{
		get => _rare?.FrontMatterAnimation;
		set
		{
			if (value is not null || _rare is not null)
			{
				Rare().FrontMatterAnimation = value;
			}
		}
	}

	/// <summary>
	/// The animation <see cref="FrontMatterAnimation"/> resolves to for this diagram, with the problems found in it, or
	/// <c>null</c> without one. <see cref="IMermaidParser.Parse"/> sets it.
	/// </summary>
	public DiagramAnimation? Animation
	{
		get => _rare?.Animation;
		set
		{
			if (value is not null || _rare is not null)
			{
				Rare().Animation = value;
			}
		}
	}

	/// <summary>
	/// Every <c>%%{ }%%</c> directive in the source, in source order. mermaid.js reads directives anywhere in the text
	/// after the front matter, and the writer puts them before the diagram.
	/// </summary>
	public List<MermaidDirective> Directives { get; init; } = [];

	/// <summary>
	/// The annotations of the whole diagram, such as <c>%% @subtitle text</c>, in source order. A write puts them above the
	/// keyword line. A parse sets it for each of Mermaid's types, and not for STM's own.
	/// </summary>
	public IReadOnlyList<MermaidAnnotation> DiagramAnnotations
	{
		get => _rare is { } rare ? rare.Annotations : [];
		set
		{
			if (value.Count > 0 || _rare is not null)
			{
				Rare().Annotations = value;
			}
		}
	}

	/// <summary>The text of the <c>accTitle</c> statement.</summary>
	public string? AccessibilityTitle { get; set; }

	/// <summary>The text of the <c>accDescr</c> statement, which may span lines.</summary>
	public string? AccessibilityDescription { get; set; }

	/// <summary>The text of the SVG's <c>title</c> element, or <c>null</c> for none.</summary>
	internal virtual string? ReadTitle => AccessibilityTitle;

	/// <summary>The text of the SVG's <c>desc</c> element, or <c>null</c> for none.</summary>
	internal virtual string? ReadDescription => AccessibilityDescription;

	/// <summary>Gives <paramref name="target"/> this document's front matter, directives, annotations and accessibility text.</summary>
	internal T CopyPreambleTo<T>(T target)
		where T : MermaidDocument
	{
		target.Title = Title;
		target.DisplayMode = DisplayMode;
		target.FrontMatterConfig = FrontMatterConfig;
		target.FrontMatterAnimation = FrontMatterAnimation;
		target.Animation = Animation;
		target.Directives.AddRange(Directives);
		target.DiagramAnnotations = DiagramAnnotations;
		target.AccessibilityTitle = AccessibilityTitle;
		target.AccessibilityDescription = AccessibilityDescription;
		return target;
	}

	private RareParts Rare() => _rare ??= new RareParts();

	private sealed class RareParts
	{
		public MermaidValue? FrontMatterAnimation { get; set; }

		public DiagramAnimation? Animation { get; set; }

		public IReadOnlyList<MermaidAnnotation> Annotations { get; set; } = [];
	}
}
