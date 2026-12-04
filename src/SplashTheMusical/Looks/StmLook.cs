using System.Globalization;
using SplashTheMusical.Config;
using SplashTheMusical.Rendering;
using SplashTheMusical.Themes;

namespace SplashTheMusical.Looks;

/// <summary>
/// STM's own looks, each in a light and a dark palette: <c>calm</c>, <c>paper</c> and <c>soft</c>, and
/// <c>calm-dark</c>, <c>paper-dark</c> and <c>soft-dark</c>. Every <see cref="Mermaid"/> knows them, so
/// <see cref="MermaidOptions.Look"/> or <see cref="RenderOptions.Look"/> names one.
/// </summary>
/// <remarks>
/// Each look has its own theme, of the look's name, and gives a colour to the classes <c>idle</c>, <c>active</c>,
/// <c>done</c> and <c>blocked</c>, which a diagram's <c>class</c> statement puts on a node: <c>idle</c> is grey with a
/// thin outline, <c>active</c> has a heavy outline, <c>done</c> a solid tint and <c>blocked</c> a dashed outline. A
/// <c>classDef</c> of the same name wins. Each draws edge labels on an opaque box, moves an edge label off the labels
/// and nodes it overlaps, rounds square outlines, and writes the compact output of
/// <see cref="LookOptions.CompactOutput"/>. A look draws no filter and no gradient, so the attribute output
/// draws it as the stylesheet output does. The SVG has no background of its own: a host paints
/// <see cref="Background"/> behind it.
/// </remarks>
public sealed class StmLook : IDiagramLook, ILookRules
{
	private readonly StmLookPalette _palette;
	private readonly StmLookShape _shape;
	private readonly LookTheme _theme;

	private StmLook(string name, StmLookShape shape, StmLookPalette palette)
	{
		Name = name;
		_shape = shape;
		_palette = palette;
		_theme = new LookTheme(name, ThemeVariables(shape, palette));
		ConfigDefaults = Defaults(name, shape);
		Classes =
		[
			Class("idle", palette.Idle, 1, null),
			Class("active", palette.Active, shape.StrokeWidth + 1.5, null),
			Class("done", palette.Done, Math.Max(2, shape.StrokeWidth), null),
			Class("blocked", palette.Blocked, Math.Max(2, shape.StrokeWidth), "6 4"),
		];
		Options = new LookOptions
		{
			OpaqueEdgeLabels = true,
			SeparateEdgeLabels = true,
			CornerRadius = shape.CornerRadius,
			LayeredSpacing = shape.Spacing,
			CompactOutput = true,
		};
	}

	/// <summary>
	/// <c>calm</c>: white nodes with slate outlines on a cool grey, medium round corners and roomy spacing. The look
	/// STM recommends for an app.
	/// </summary>
	public static StmLook Calm { get; } = new("calm", StmLooks.CalmShape, StmLooks.CalmLight);

	/// <summary><c>calm-dark</c>: <see cref="Calm"/> on slate.</summary>
	public static StmLook CalmDark { get; } = new("calm-dark", StmLooks.CalmShape, StmLooks.CalmDark);

	/// <summary><c>paper</c>: ink outlines on warm cream, thin lines, nearly square corners, dashed groups and tight spacing.</summary>
	public static StmLook Paper { get; } = new("paper", StmLooks.PaperShape, StmLooks.PaperLight);

	/// <summary><c>paper-dark</c>: <see cref="Paper"/> in light ink on warm charcoal.</summary>
	public static StmLook PaperDark { get; } = new("paper-dark", StmLooks.PaperShape, StmLooks.PaperDark);

	/// <summary><c>soft</c>: lavender nodes with heavier outlines, very round corners and the widest spacing.</summary>
	public static StmLook Soft { get; } = new("soft", StmLooks.SoftShape, StmLooks.SoftLight);

	/// <summary><c>soft-dark</c>: <see cref="Soft"/> on deep violet.</summary>
	public static StmLook SoftDark { get; } = new("soft-dark", StmLooks.SoftShape, StmLooks.SoftDark);

	/// <summary>The six looks, each light look before its dark one.</summary>
	public static IReadOnlyList<StmLook> All { get; } = [Calm, CalmDark, Paper, PaperDark, Soft, SoftDark];

	public string Name { get; }

	/// <summary>Whether the look is drawn on a dark <see cref="Background"/>.</summary>
	public bool Dark => _palette.Dark;

	/// <summary>The colour a host paints behind the SVG, as hex, which the look's text is readable on.</summary>
	public string Background => _palette.Background;

	/// <summary>
	/// The theme of the look's name, mermaid's <c>classic</c> look, whose shapes draw no shadow, and spacing:
	/// <c>flowchart</c> and <c>state</c>'s <c>nodeSpacing</c> and
	/// <c>rankSpacing</c>, <c>er</c>'s, <c>sequence.actorMargin</c> and <c>block.padding</c>.
	/// </summary>
	public MermaidValue? ConfigDefaults { get; }

	/// <summary>The look's theme, which answers to its <see cref="Name"/>.</summary>
	public IThemeProvider? Themes => _theme;

	/// <summary><c>idle</c>, <c>active</c>, <c>done</c> and <c>blocked</c>.</summary>
	public IReadOnlyList<LookClass> Classes { get; }

	public LookOptions Options { get; }

	IReadOnlyList<CssRule> ILookRules.TypeRules(string diagramType, MermaidConfig config)
	{
		// A group's frame is lighter than a node's outline, and an ER relation's circle is hollow on the background, where
		// mermaid.js fills it white.
		return
		[
			Rule(".cluster rect", ("stroke-width", Px(_shape.GroupStrokeWidth)), ("stroke-dasharray", _shape.GroupDash ?? "0")),
			Rule(".cluster-label text", ("fill", _palette.GroupTitle)),
			Rule(".marker.er circle", ("fill", _palette.Background)),
		];
	}

	private static LookClass Class(string name, StmPaint paint, double width, string? dash)
	{
		List<string> styles = ["fill:" + paint.Fill, "stroke:" + paint.Stroke, "stroke-width:" + Px(width)];
		if (dash is not null)
		{
			styles.Add("stroke-dasharray:" + dash);
		}

		return new LookClass(name, styles);
	}

	private static CssStyleRule Rule(string selector, params (string Property, string Value)[] declarations) =>
		new(CssSelector.Parse(selector), [.. declarations.Select(d => CssDeclaration.FromTheme(d.Property, d.Value))]);

	private static string Px(double value) => value.ToString(CultureInfo.InvariantCulture) + "px";

	private static MermaidValue Defaults(string theme, StmLookShape shape)
	{
		var f = shape.Spacing;
		var spacing = Mapping(("nodeSpacing", Number(50 * f)), ("rankSpacing", Number(50 * f)));
		return Mapping(
			("theme", MermaidValue.FromString(theme)),
			("look", MermaidValue.FromString("classic")),
			("flowchart", spacing),
			("state", spacing),
			("er", Mapping(("nodeSpacing", Number(140 * f)), ("rankSpacing", Number(80 * f)))),
			("sequence", Mapping(("actorMargin", Number(50 * f)))),
			("block", Mapping(("padding", Number(8 * f)))));
	}

	private static OrderedDictionary<string, MermaidValue> ThemeVariables(StmLookShape shape, StmLookPalette p)
	{
		var variables = new OrderedDictionary<string, MermaidValue>(StringComparer.Ordinal);
		void Set(string name, string value) => variables[name] = MermaidValue.FromString(value);
		variables["darkMode"] = p.Dark ? MermaidValue.True : MermaidValue.False;
		variables["useGradient"] = MermaidValue.False;
		Set("dropShadow", "none");
		variables["radius"] = Number(shape.RoundRadius);
		variables["strokeWidth"] = Number(shape.StrokeWidth);
		Set("background", p.Background);
		Set("primaryColor", p.Node.Fill);
		Set("primaryBorderColor", p.Node.Stroke);
		Set("primaryTextColor", p.NodeText);
		Set("secondaryColor", p.Group.Fill);
		Set("secondaryBorderColor", p.Group.Stroke);
		Set("secondaryTextColor", p.Text);
		Set("tertiaryColor", p.Group.Fill);
		Set("tertiaryBorderColor", p.Group.Stroke);
		Set("tertiaryTextColor", p.Text);
		Set("mainBkg", p.Node.Fill);
		Set("nodeBkg", p.Node.Fill);
		Set("nodeBorder", p.Node.Stroke);
		Set("nodeTextColor", p.NodeText);
		Set("textColor", p.Text);
		Set("lineColor", p.Line);
		Set("arrowheadColor", p.Line);
		Set("defaultLinkColor", p.Line);
		Set("clusterBkg", p.Group.Fill);
		Set("clusterBorder", p.Group.Stroke);
		Set("titleColor", p.GroupTitle);
		Set("edgeLabelBackground", p.Background);
		Set("noteBkgColor", p.Note.Fill);
		Set("noteBorderColor", p.Note.Stroke);
		Set("noteTextColor", p.NoteText);
		Set("actorBkg", p.Node.Fill);
		Set("actorBorder", p.Node.Stroke);
		Set("actorTextColor", p.NodeText);
		Set("actorLineColor", p.Lifeline);
		Set("signalColor", p.Line);
		Set("signalTextColor", p.Text);
		Set("labelBoxBkgColor", p.Group.Fill);
		Set("labelBoxBorderColor", p.Group.Stroke);
		Set("labelTextColor", p.Text);
		Set("loopTextColor", p.Text);
		Set("activationBkgColor", p.Activation);
		Set("activationBorderColor", p.Node.Stroke);
		Set("sequenceNumberColor", p.Background);
		Set("stateBkg", p.Node.Fill);
		Set("stateBorder", p.Node.Stroke);
		Set("stateLabelColor", p.NodeText);
		Set("labelBackgroundColor", p.Background);
		Set("compositeBackground", p.Group.Fill);
		Set("compositeTitleBackground", p.Node.Fill);
		Set("compositeBorder", p.Node.Stroke);
		Set("altBackground", p.Group.Fill);
		Set("transitionColor", p.Line);
		Set("transitionLabelColor", p.Text);
		Set("rowOdd", p.Node.Fill);
		Set("rowEven", p.RowEven);
		Set("attributeBackgroundColorOdd", p.Node.Fill);
		Set("attributeBackgroundColorEven", p.RowEven);
		Set("classText", p.NodeText);
		Set("requirementBackground", p.Node.Fill);
		Set("requirementBorderColor", p.Node.Stroke);
		Set("requirementTextColor", p.NodeText);
		Set("relationColor", p.Line);
		Set("relationLabelBackground", p.Background);
		Set("relationLabelColor", p.Text);
		Set("personBkg", p.Node.Fill);
		Set("personBorder", p.Node.Stroke);
		variables["packet"] = Mapping(
			("startByteColor", MermaidValue.FromString(p.Text)),
			("endByteColor", MermaidValue.FromString(p.Text)),
			("labelColor", MermaidValue.FromString(p.NodeText)),
			("titleColor", MermaidValue.FromString(p.Text)),
			("blockStrokeColor", MermaidValue.FromString(p.Node.Stroke)),
			("blockFillColor", MermaidValue.FromString(p.Node.Fill)));
		variables["cynefin"] = Mapping(
			("boundaryColor", MermaidValue.FromString(p.Line)),
			("cliffColor", MermaidValue.FromString(p.Blocked.Stroke)),
			("arrowColor", MermaidValue.FromString(p.Line)),
			("complexBg", MermaidValue.FromString(p.Done.Fill)),
			("complicatedBg", MermaidValue.FromString(p.Active.Fill)),
			("chaoticBg", MermaidValue.FromString(p.Blocked.Fill)),
			("clearBg", MermaidValue.FromString(p.Note.Fill)),
			("confusionBg", MermaidValue.FromString(p.Idle.Fill)),
			("textColor", MermaidValue.FromString(p.Text)),
			("labelColor", MermaidValue.FromString(p.Text)));
		return variables;
	}

	private static MermaidValue Number(double value) => MermaidValue.FromNumber(value);

	private static MermaidValue Mapping(params (string Key, MermaidValue Value)[] entries)
	{
		var mapping = new OrderedDictionary<string, MermaidValue>(StringComparer.Ordinal);
		foreach (var (key, value) in entries)
		{
			mapping[key] = value;
		}

		return MermaidValue.FromEntries(mapping);
	}

	/// <summary>
	/// The look's theme: mermaid's <c>base</c> theme with the look's variables under the config's
	/// <c>themeVariables</c>.
	/// </summary>
	private sealed class LookTheme(string name, OrderedDictionary<string, MermaidValue> variables) : IThemeProvider
	{
		public bool HasTheme(string theme) => theme == name;

		public MermaidValue GetThemeVariables(string theme, MermaidValue? overrides)
		{
			if (theme != name)
			{
				throw new ArgumentException($"No theme is named '{theme}'.", nameof(theme));
			}

			var merged = new OrderedDictionary<string, MermaidValue>(variables, StringComparer.Ordinal);
			if (overrides is { Kind: MermaidValueKind.Mapping })
			{
				foreach (var (key, value) in overrides.Entries)
				{
					merged[key] = value;
				}
			}

			return MermaidThemes.Default.GetThemeVariables("base", MermaidValue.FromEntries(merged));
		}
	}
}
