using System.Collections.Immutable;
using System.Globalization;
using SplashTheMusical.Config;
using SplashTheMusical.Rendering;
using SplashTheMusical.Themes;

namespace SplashTheMusical.Looks;

/// <summary>
/// A look made from a <see cref="LookDesign"/> by <see cref="LookDesign.ToLook"/>, and STM's own looks, which every
/// <see cref="Mermaid"/> knows, so <see cref="MermaidOptions.Look"/> or <see cref="RenderOptions.Look"/> names one:
/// <c>calm</c>, <c>paper</c> and <c>soft</c>, each with a <c>-dark</c> look, and <c>lift</c>, <c>studio</c>,
/// <c>midnight</c> and <c>neon</c>, which draw shadows, glows and sheens.
/// </summary>
/// <remarks>
/// Each look has its own theme, of the look's name, and gives a colour to the classes <c>idle</c>, <c>active</c>,
/// <c>done</c> and <c>blocked</c>, which a diagram's <c>class</c> statement puts on a node: <c>idle</c> is grey with a
/// thin outline, <c>active</c> has a heavy outline, <c>done</c> a solid tint and <c>blocked</c> a dashed outline. A
/// <c>classDef</c> of the same name wins. Each draws edge labels on an opaque box, moves an edge label off the labels
/// and nodes it overlaps, rounds square outlines, and writes the compact output of
/// <see cref="LookOptions.CompactOutput"/>. A look draws no filter, and no gradient but the sheen of
/// <see cref="LookOptions.Sheen"/>, so the attribute output draws it as the stylesheet output does. The SVG has no
/// background of its own: a host paints <see cref="Background"/> behind it.
/// </remarks>
public sealed class StmLook : IDiagramLook
{
	private readonly LookTheme _theme;

	internal StmLook(LookDesign design)
	{
		ArgumentNullException.ThrowIfNull(design);
		ArgumentException.ThrowIfNullOrEmpty(design.Name, nameof(design));
		ArgumentNullException.ThrowIfNull(design.Palette, nameof(design));
		ArgumentNullException.ThrowIfNull(design.Shape, nameof(design));
		Check(design.Palette, design.Shape);
		Design = design;
		DesignHash = StringComparer.Ordinal.GetHashCode(design.Name);
		Rules = new LookRules(this);
		var (name, shape, palette) = (design.Name, design.Shape, design.Palette);
		_theme = new LookTheme(name, ThemeVariables(design));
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
			EnhancedTypes = EnhancedDiagrams.Types,
			OpaqueEdgeLabels = true,
			SeparateEdgeLabels = true,
			CornerRadius = shape.CornerRadius,
			LayeredSpacing = shape.Spacing,
			CompactOutput = true,
			Shadow = design.Shadow,
			Sheen = design.Sheen,
		};
	}

	/// <summary>
	/// <c>calm</c>: white nodes with slate outlines on a cool grey, medium round corners and roomy spacing. The look
	/// STM recommends for an app.
	/// </summary>
	public static StmLook Calm { get; } = Make("calm");

	/// <summary><c>calm-dark</c>: <see cref="Calm"/> on slate.</summary>
	public static StmLook CalmDark { get; } = Make("calm-dark");

	/// <summary><c>paper</c>: ink outlines on warm cream, thin lines, nearly square corners, dashed groups and tight spacing.</summary>
	public static StmLook Paper { get; } = Make("paper");

	/// <summary><c>paper-dark</c>: <see cref="Paper"/> in light ink on warm charcoal.</summary>
	public static StmLook PaperDark { get; } = Make("paper-dark");

	/// <summary><c>soft</c>: lavender nodes with heavier outlines, very round corners and the widest spacing.</summary>
	public static StmLook Soft { get; } = Make("soft");

	/// <summary><c>soft-dark</c>: <see cref="Soft"/> on deep violet.</summary>
	public static StmLook SoftDark { get; } = Make("soft-dark");

	/// <summary><c>lift</c>: white cards that float on a soft shadow over pale grey.</summary>
	public static StmLook Lift { get; } = Make("lift");

	/// <summary><c>studio</c>: indigo tinted cards with a glossy top and a coloured shadow.</summary>
	public static StmLook Studio { get; } = Make("studio");

	/// <summary><c>midnight</c>: deep navy cards with a heavy shadow and a faint top light.</summary>
	public static StmLook Midnight { get; } = Make("midnight");

	/// <summary><c>neon</c>: violet outlines and cyan lines that glow on black.</summary>
	public static StmLook Neon { get; } = Make("neon");

	/// <summary>
	/// STM's own looks: <c>calm</c>, <c>paper</c> and <c>soft</c>, each light look before its dark one, and then
	/// <c>lift</c>, <c>studio</c>, <c>midnight</c> and <c>neon</c>.
	/// </summary>
	public static IReadOnlyList<StmLook> All => Looks;

	private static ImmutableArray<StmLook> Looks { get; } = [Calm, CalmDark, Paper, PaperDark, Soft, SoftDark, Lift, Studio, Midnight, Neon];

	/// <summary>STM's own look of the name <paramref name="name"/>.</summary>
	private static StmLook Make(string name) => DesignOf(name).ToLook();

	private static LookDesign DesignOf(string name)
	{
		switch (name)
		{
			case "calm":
				return new LookDesign(name, StmLooks.CalmLight, StmLooks.CalmShape);
			case "calm-dark":
				return new LookDesign(name, StmLooks.CalmDark, StmLooks.CalmShape) { Dark = true };
			case "paper":
				return new LookDesign(name, StmLooks.PaperLight, StmLooks.PaperShape);
			case "paper-dark":
				return new LookDesign(name, StmLooks.PaperDark, StmLooks.PaperShape) { Dark = true };
			case "soft":
				return new LookDesign(name, StmLooks.SoftLight, StmLooks.SoftShape);
			case "soft-dark":
				return new LookDesign(name, StmLooks.SoftDark, StmLooks.SoftShape) { Dark = true };
			case "lift":
				{
					var shadow = new LookShadow(0, 3, 8, "#1e293b", 0.12) { ActiveColor = "#3b82f6", ActiveOpacity = 0.35, ActiveBlur = 9 };
					return new LookDesign(name, StmLooks.LiftLight, StmLooks.LiftShape) { Shadow = shadow };
				}
			case "studio":
				{
					var shadow = new LookShadow(0, 5, 10, "#4338ca", 0.2) { ActiveColor = "#6366f1", ActiveOpacity = 0.55, ActiveBlur = 12 };
					var sheen = new LookSheen(0.85, 0) { Color = "#ffffff" };
					return new LookDesign(name, StmLooks.StudioLight, StmLooks.StudioShape) { Shadow = shadow, Sheen = sheen };
				}
			case "midnight":
				{
					var shadow = new LookShadow(0, 6, 12, "#000000", 0.55) { ActiveColor = "#60a5fa", ActiveOpacity = 0.5, ActiveBlur = 12 };
					var sheen = new LookSheen(0.1, 0) { Color = "#ffffff" };
					return new LookDesign(name, StmLooks.MidnightDark, StmLooks.MidnightShape) { Dark = true, Shadow = shadow, Sheen = sheen };
				}
			case "neon":
				{
					var shadow = new LookShadow(0, 0, 12, "#a855f7", 0.4) { ActiveColor = "#22d3ee", ActiveOpacity = 0.75, ActiveBlur = 16 };
					var sheen = new LookSheen(0.3, 0.04) { Color = "#c084fc", BottomColor = "#22d3ee" };
					return new LookDesign(name, StmLooks.NeonDark, StmLooks.NeonShape) { Dark = true, Shadow = shadow, Sheen = sheen };
				}
			default:
				throw new ArgumentOutOfRangeException(nameof(name));
		}
	}

	/// <summary>The design the look was made from.</summary>
	public LookDesign Design { get; }

	/// <summary>The hash of the name of <see cref="Design"/>, which equal designs share.</summary>
	internal int DesignHash { get; }

	public string Name => Design.Name;

	/// <summary>Whether the look is drawn on a dark <see cref="Background"/>.</summary>
	public bool Dark => Design.Dark;

	/// <summary>The outlines of <c>done</c>, <c>blocked</c> and <c>active</c> for ok, fail and info.</summary>
	internal Animations.RoleColors Roles => RolesOf(Design);

	private static Animations.RoleColors RolesOf(LookDesign design) => new(
		design.Palette.Done.Stroke,
		design.Palette.Blocked.Stroke,
		Animations.AnimationRoles.Warn(design.Dark),
		design.Palette.Active.Stroke);

	/// <summary>The colour a host paints behind the SVG, which the look's text is readable on.</summary>
	public string Background => Design.Palette.Background;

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

	/// <summary>The look's <see cref="TypeRules"/> as a <see cref="ILookRules"/>, one instance for the look.</summary>
	internal ILookRules Rules { get; }

	/// <inheritdoc cref="ILookRules.TypeRules"/>
	internal IReadOnlyList<CssRule> TypeRules(string diagramType, MermaidConfig config)
	{
		// A group's frame is lighter than a node's outline, and an ER relation's circle is hollow on the background, where
		// mermaid.js fills it white.
		var (shape, palette) = (Design.Shape, Design.Palette);
		return
		[
			Rule(".cluster rect", ("stroke-width", Px(shape.GroupStrokeWidth)), ("stroke-dasharray", shape.GroupDash ?? "0")),
			Rule(".cluster-label text", ("fill", palette.GroupTitle)),
			Rule(".marker.er circle", ("fill", palette.Background)),
		];
	}

	private static void Check(LookPalette palette, LookShape shape)
	{
		foreach (var (name, color) in palette.Colors())
		{
			ArgumentNullException.ThrowIfNull(color, name);
			SchemeColor.Parse(color, name);
		}

		LookChecks.Length(shape.StrokeWidth, nameof(shape.StrokeWidth));
		LookChecks.Length(shape.GroupStrokeWidth, nameof(shape.GroupStrokeWidth));
		LookChecks.Length(shape.CornerRadius, nameof(shape.CornerRadius));
		LookChecks.Length(shape.RoundRadius, nameof(shape.RoundRadius));
		if (!double.IsFinite(shape.Spacing) || shape.Spacing <= 0)
		{
			throw new ArgumentOutOfRangeException(nameof(shape.Spacing), shape.Spacing, "The spacing is a finite factor over 0.");
		}

		if (shape.GroupDash is { } dash && CssDeclaration.FromTheme("stroke-dasharray", dash) is null)
		{
			throw new ArgumentException($"The group dash '{dash}' is not a stroke-dasharray STM reads.", nameof(shape.GroupDash));
		}
	}

	private static LookClass Class(string name, LookPaint paint, double width, string? dash)
	{
		List<string> styles = ["fill:" + paint.Fill, "stroke:" + paint.Stroke, "stroke-width:" + Px(width)];
		if (dash is not null)
		{
			styles.Add("stroke-dasharray:" + dash);
		}

		return new LookClass(name, styles);
	}

	private static CssStyleRule Rule(string selector, params (string Property, string Value)[] declarations)
	{
		var parsed = new CssDeclaration?[declarations.Length];
		for (var i = 0; i < parsed.Length; i++)
		{
			var declaration = declarations[i];
			parsed[i] = CssDeclaration.FromTheme(declaration.Property, declaration.Value);
		}

		return new(CssSelector.Parse(selector), parsed);
	}

	private static string Px(double value) => value.ToString(CultureInfo.InvariantCulture) + "px";

	private static MermaidValue Defaults(string theme, LookShape shape)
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

	private static OrderedDictionary<string, MermaidValue> ThemeVariables(LookDesign design)
	{
		var (shape, p) = (design.Shape, design.Palette);
		var variables = new OrderedDictionary<string, MermaidValue>(StringComparer.Ordinal);
		void Set(string name, string value) => variables[name] = MermaidValue.FromString(value);
		variables["darkMode"] = design.Dark ? MermaidValue.True : MermaidValue.False;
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
		SetChartColors(variables, design);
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

	/// <summary>
	/// The colours of a gantt chart and an XY chart, which <c>base</c> sets to colours of a light page. A task is
	/// <see cref="DiagramTone.Plain"/>, an active one <see cref="DiagramTone.Active"/>, a done one
	/// <see cref="DiagramTone.Muted"/> and a critical one <see cref="DiagramTone.Fail"/>.
	/// </summary>
	private static void SetChartColors(OrderedDictionary<string, MermaidValue> variables, LookDesign design)
	{
		void Set(string name, string value) => variables[name] = MermaidValue.FromString(value);
		static SchemeColor Color(string value) => SchemeColor.Parse(value, nameof(LookDesign.Palette));
		var p = design.Palette;
		var background = Color(p.Background);
		var tones = DiagramTones.From(background, Color(p.NodeText), Color(p.Line), Color(p.Node.Fill), Color(p.Node.Stroke), RolesOf(design));
		var (task, active, done, critical) = (tones[DiagramTone.Plain], tones[DiagramTone.Active], tones[DiagramTone.Muted], tones[DiagramTone.Fail]);
		ReadOnlySpan<SchemeColor> behind = [background, Color(p.Group.Fill), Color(task.Fill), Color(active.Fill), Color(done.Fill), Color(critical.Fill)];
		var text = SchemeColor.Readable(Color(p.Text), behind).Hex;
		Set("sectionBkgColor", p.Group.Fill);
		Set("altSectionBkgColor", p.Background);
		Set("sectionBkgColor2", p.Node.Fill);
		Set("excludeBkgColor", p.Group.Fill);
		Set("gridColor", p.Group.Stroke);
		Set("taskBkgColor", task.Fill);
		Set("taskBorderColor", task.Outline);
		Set("activeTaskBkgColor", active.Fill);
		Set("activeTaskBorderColor", active.Outline);
		Set("doneTaskBkgColor", done.Fill);
		Set("doneTaskBorderColor", done.Outline);
		Set("critBkgColor", critical.Fill);
		Set("critBorderColor", critical.Outline);
		Set("todayLineColor", critical.Outline);
		Set("vertLineColor", active.Label);
		Set("taskTextColor", text);
		Set("taskTextOutsideColor", text);
		Set("taskTextLightColor", text);
		Set("taskTextDarkColor", text);
		Set("taskTextClickableColor", SchemeColor.Readable(Color(active.Label), behind).Hex);
		variables["xyChart"] = Mapping(
			("plotColorPalette", MermaidValue.FromString(string.Join(',', tones.Series))),
			("dataLabelColor", MermaidValue.FromString(DiagramTones.SeriesText(Color(p.Text), tones.Series))),
			(ColorSchemeTheme.OutsideLabel, MermaidValue.FromString(p.Text)));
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
					ColorSchemeTheme.Merge(merged, key, value);
				}
			}

			return MermaidThemes.Default.GetThemeVariables("base", MermaidValue.FromEntries(merged));
		}
	}

	/// <summary>The <see cref="ILookRules"/> of a look, which <see cref="ConfigSite"/> compares by reference.</summary>
	private sealed class LookRules(StmLook look) : ILookRules
	{
		public IReadOnlyList<CssRule> TypeRules(string diagramType, MermaidConfig config) => look.TypeRules(diagramType, config);
	}
}
