using System.Buffers;
using System.Collections.Frozen;
using System.Collections.ObjectModel;
using System.Text;
using InauguralSwim;
using SplashTheMusical.Animations;
using SplashTheMusical.Config;
using SplashTheMusical.Diagrams.Agentflow;
using SplashTheMusical.Diagrams.Architecture;
using SplashTheMusical.Diagrams.AsyncApi;
using SplashTheMusical.Diagrams.Block;
using SplashTheMusical.Diagrams.C4;
using SplashTheMusical.Diagrams.Class;
using SplashTheMusical.Diagrams.Cynefin;
using SplashTheMusical.Diagrams.Data;
using SplashTheMusical.Diagrams.Er;
using SplashTheMusical.Diagrams.EventModeling;
using SplashTheMusical.Diagrams.Figure;
using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Diagrams.Gantt;
using SplashTheMusical.Diagrams.Git;
using SplashTheMusical.Diagrams.Info;
using SplashTheMusical.Diagrams.Ishikawa;
using SplashTheMusical.Diagrams.Journey;
using SplashTheMusical.Diagrams.JsonSchema;
using SplashTheMusical.Diagrams.Kanban;
using SplashTheMusical.Diagrams.Mindmap;
using SplashTheMusical.Diagrams.OpenApi;
using SplashTheMusical.Diagrams.Packet;
using SplashTheMusical.Diagrams.Pie;
using SplashTheMusical.Diagrams.Quadrant;
using SplashTheMusical.Diagrams.Radar;
using SplashTheMusical.Diagrams.Railroad;
using SplashTheMusical.Diagrams.Requirement;
using SplashTheMusical.Diagrams.Sankey;
using SplashTheMusical.Diagrams.Sequence;
using SplashTheMusical.Diagrams.State;
using SplashTheMusical.Diagrams.Timeline;
using SplashTheMusical.Diagrams.TreeView;
using SplashTheMusical.Diagrams.Treemap;
using SplashTheMusical.Diagrams.Usecase;
using SplashTheMusical.Diagrams.Venn;
using SplashTheMusical.Diagrams.Wardley;
using SplashTheMusical.Diagrams.XyChart;
using SplashTheMusical.Diagrams.ZenUml;
using SplashTheMusical.Diagrams;
using SplashTheMusical.Icons;
using SplashTheMusical.Layout.Elk;
using SplashTheMusical.Looks;
using SplashTheMusical.Parsing;
using SplashTheMusical.Rendering;
using SplashTheMusical.Schemas;
using SplashTheMusical.Text;
using SplashTheMusical.Themes;
using SplashTheMusical.Writing;

namespace SplashTheMusical;

/// <summary>
/// Parses, writes and draws Mermaid diagrams with a fixed set of diagram modules and extension points. An instance
/// holds no state that a call changes besides its <see cref="IMermaidStyleCache"/> and its <see cref="MermaidBufferPool"/>,
/// which serve many threads at once, so one instance serves any number of threads.
/// </summary>
public sealed partial class Mermaid : IMermaid
{
	private const string DefaultSvgId = "mermaid";

	private static Func<MermaidStyleKey, MermaidStyles> CreateStyles => MermaidStyles.Resolve;

	private readonly MermaidOptions _options;
	private readonly FrozenDictionary<string, ResolvedLook> _looks;
	private readonly ResolvedLook _look;
	private readonly ResolvedLook?[] _schemes;
	private readonly ResolvedLookCache _passedLooks;
	private readonly MermaidValue? _siteConfig;
	private readonly FrozenDictionary<string, IDiagramModule> _modules;
	private readonly IDiagramModule[] _addedModules;
	private readonly ITextMeasurer _textMeasurer;
	private readonly IIconProvider _icons;
	private readonly IReadOnlyList<ILayoutEngine> _layoutEngines;
	private readonly IThemeProvider _themes;
	private readonly IMermaidStyleCache _styleCache;
	private readonly MermaidBufferPool _bufferPool;

	/// <param name="options">The options of every call. Default: <see cref="MermaidOptions.Default"/>.</param>
	/// <param name="modules">
	/// Diagram modules besides <see cref="CoreModules"/>. A module of a type a core module has replaces it.
	/// <see cref="SchemaModules"/> gives the modules of STM's own that the core list leaves out.
	/// </param>
	/// <param name="textMeasurer">Measures label text. Default: <see cref="TextMeasurer.Default"/>.</param>
	/// <param name="icons">The icons diagrams can name. Default: <see cref="IconRegistry.Default"/>.</param>
	/// <param name="layoutEngines">The graph layouts a <c>layout</c> config can name. Default: none.</param>
	/// <param name="themes">The themes a <c>theme</c> config can name. Default: <see cref="MermaidThemes.Default"/>.</param>
	/// <param name="styleCache">
	/// Keeps the styles of the renders, which may be shared with other instances. Default: a
	/// <see cref="MermaidStyleCache"/> of this instance's own.
	/// </param>
	/// <param name="bufferPool">
	/// The buffers renders reuse. Default: a new <see cref="MermaidBufferPool"/> of this instance's own.
	/// <see cref="MermaidBufferPool.None"/> reuses nothing.
	/// </param>
	/// <param name="looks">
	/// The looks <see cref="MermaidOptions.Look"/> and <see cref="RenderOptions.Look"/> can name, besides
	/// <see cref="CoreLooks"/> and <see cref="ColorSchemeLook.BuiltIn"/>. A look of the same name as an earlier one or
	/// a built-in scheme replaces it.
	/// </param>
	/// <param name="elkEngine">
	/// The engine the graph diagrams lay out the layouts <c>elk</c> and <c>elk.box</c> with, such as ReindeerRenderingKernel's.
	/// Default: none, and those layouts, <c>elk</c> being the default, are laid out with dagre.
	/// </param>
	/// <exception cref="ArgumentException">
	/// No look answers to <see cref="MermaidOptions.Look"/>, or it and <see cref="MermaidOptions.DiagramLook"/> are both set.
	/// </exception>
	public Mermaid(
		MermaidOptions? options = null,
		IEnumerable<IDiagramModule>? modules = null,
		ITextMeasurer? textMeasurer = null,
		IIconProvider? icons = null,
		IEnumerable<ILayoutEngine>? layoutEngines = null,
		IThemeProvider? themes = null,
		IMermaidStyleCache? styleCache = null,
		MermaidBufferPool? bufferPool = null,
		IEnumerable<IDiagramLook>? looks = null,
		IElkLayoutEngine? elkEngine = null)
	{
		_bufferPool = bufferPool ?? new MermaidBufferPool();
		_options = options ?? MermaidOptions.Default;
		_addedModules = modules is null ? [] : [.. modules];
		var byType = new Dictionary<string, IDiagramModule>(StringComparer.Ordinal);
		foreach (var module in (IDiagramModule[])[.. CoreModules, .. _addedModules])
		{
			ArgumentNullException.ThrowIfNull(module, nameof(modules));
			byType[module.DiagramType] = module;
		}

		_modules = byType.ToFrozenDictionary(StringComparer.Ordinal);
		_textMeasurer = textMeasurer ?? TextMeasurer.Default;
		_icons = icons ?? IconRegistry.Default;
		_layoutEngines = new LayoutEngines(layoutEngines is null ? [] : [.. layoutEngines], elkEngine, _options.DagreForElk);
		_themes = themes ?? MermaidThemes.Default;
		_siteConfig = WithLockedKeys(_options.SiteConfig, _options.LockedKeys);
		var byName = new Dictionary<string, ResolvedLook>(StringComparer.Ordinal);
		foreach (var look in looks is null ? CoreLooks : (IDiagramLook[])[.. CoreLooks, .. looks])
		{
			ArgumentNullException.ThrowIfNull(look, nameof(looks));
			byName[look.Name] = new ResolvedLook(look, _themes, _siteConfig);
		}

		_looks = byName.ToFrozenDictionary(StringComparer.Ordinal);
		_schemes = new ResolvedLook?[ColorSchemeLook.BuiltInCount];
		_passedLooks = new ResolvedLookCache(_themes, _siteConfig);
		_look = _options.DiagramLook is { } given
			? _options.Look is null
				? Known(given) ?? new ResolvedLook(given, _themes, _siteConfig)
				: throw BothLooks(nameof(options))
			: LookFor(_options.Look, nameof(options));
		_styleCache = styleCache ?? new MermaidStyleCache();
	}

	/// <summary>
	/// The looks every instance knows: <see cref="StmDefaultLook"/>, which draws when no look is named,
	/// <see cref="MermaidJsLook.Default"/>, and the looks of <see cref="StmLook.All"/>.
	/// </summary>
	public static IReadOnlyList<IDiagramLook> CoreLooks => new ReadOnlyCollection<IDiagramLook>([StmDefaultLook.Instance, MermaidJsLook.Default, .. StmLook.All]);

	/// <summary>The diagram modules of the core, one per diagram type STM supports.</summary>
	public static IReadOnlyList<IDiagramModule> CoreModules => BuildCoreModules();

	private static ReadOnlyCollection<IDiagramModule> BuildCoreModules()
	{
		List<IDiagramModule> modules =
		[
			InfoModule.Instance,
			FlowchartModule.V2Instance,
			FlowchartModule.ElkInstance,
			StateModule.Instance,
			ClassModule.Instance,
			ErModule.Instance,
			RequirementModule.Instance,
			BlockModule.Instance,
			C4Module.Instance,
			SequenceModule.Instance,
			ZenUmlModule.Instance,
			PieModule.Instance,
			XyChartModule.Instance,
			GanttModule.Instance,
			QuadrantModule.Instance,
			FlowchartModule.SwimlaneInstance,
			TreemapModule.Instance,
			SankeyModule.Instance,
			MindmapModule.Instance,
			PacketModule.Instance,
			ArchitectureModule.Instance,
			VennModule.Instance,
			RadarModule.Instance,
			JourneyModule.Instance,
			TimelineModule.Instance,
			KanbanModule.Instance,
			TreeViewModule.Instance,
			UsecaseModule.Instance,
			AgentflowModule.Instance,
			GitModule.Instance,
			IshikawaModule.Instance,
			RailroadModule.RailroadInstance,
			RailroadModule.EbnfInstance,
			RailroadModule.AbnfInstance,
			RailroadModule.PegInstance,
			WardleyModule.Instance,
			CynefinModule.Instance,
			EventModelingModule.Instance,
			OpenApiModule.Instance,
			AsyncApiModule.Instance,
			JsonSchemaModule.Instance,
			DataModule.Instance,
			Mockups.MockupModule.Instance,
			FigureModule.Instance,
		];
		return modules.AsReadOnly();
	}

	/// <summary>
	/// An instance with the default options, <see cref="CoreModules"/>, the default extension points and a
	/// <see cref="MermaidBufferPool"/> of its own.
	/// </summary>
	public static Mermaid Default { get; } = MakeDefault();

	/// <summary>The start of mermaid.js's message of a source that no detector matches.</summary>
	internal const string NoTypeDetected = "No diagram type detected matching given configuration for text: ";

	private static Mermaid MakeDefault() => new();

	/// <summary>The pool the renders of this instance rent their buffers from.</summary>
	internal MermaidBufferPool BufferPool => _bufferPool;

	public MermaidDocument Parse(ReadOnlySpan<char> source, ParseOptions? options = null, CancellationToken cancellationToken = default)
	{
		var limits = options?.Limits ?? _options.Limits;
		return Parse(source, limits, _options.Animation, Checkpoint.Start(limits, cancellationToken), MockupFilesOf(options));
	}

	private MermaidDocument Parse(ReadOnlySpan<char> source, ResourceLimits limits, AnimationOptions animation, Checkpoint checkpoint, Mockups.MockupFiles? mockups = null)
	{
		var diagnostics = new List<MermaidDiagnostic>();
		return TryParseCore(source, limits, animation, diagnostics, checkpoint, mockups) ?? throw new MermaidParseException(diagnostics);
	}

	public bool TryParse(
		ReadOnlySpan<char> source,
		out MermaidDocument? document,
		out IReadOnlyList<MermaidDiagnostic> diagnostics,
		ParseOptions? options = null,
		CancellationToken cancellationToken = default)
	{
		var list = new List<MermaidDiagnostic>();
		diagnostics = list;
		try
		{
			var limits = options?.Limits ?? _options.Limits;
			document = TryParseCore(source, limits, _options.Animation, list, Checkpoint.Start(limits, cancellationToken), MockupFilesOf(options));
		}
		catch (MermaidParseException exception)
		{
			list.AddRange(exception.Diagnostics);
			document = null;
		}

		return document is not null;
	}

	/// <remarks>The parse and the render share one <see cref="ResourceLimits.RenderDeadline"/>.</remarks>
	public string RenderSvg(ReadOnlySpan<char> source, RenderOptions? options = null, CancellationToken cancellationToken = default)
	{
		var limits = options?.Limits ?? _options.Limits;
		var checkpoint = Checkpoint.Start(limits, cancellationToken);
		return RenderSvg(Parse(source, limits, options?.Animation ?? _options.Animation, checkpoint, MockupFilesOf(options)), options, limits, checkpoint);
	}

	public string RenderSvg(MermaidDocument document, RenderOptions? options = null, CancellationToken cancellationToken = default)
	{
		var limits = options?.Limits ?? _options.Limits;
		return RenderSvg(document, options, limits, Checkpoint.Start(limits, cancellationToken));
	}

	/// <remarks>A render that throws keeps its scratch from the pool, as <see cref="MermaidBufferPool"/> says.</remarks>
	private string RenderSvg(MermaidDocument document, RenderOptions? options, ResourceLimits limits, Checkpoint checkpoint)
	{
		document = WithData(document, ref options, limits, checkpoint);
		var scratch = _bufferPool.Rent();
		Draw(document, scratch.Output, options, limits, checkpoint, scratch);
		var svg = Encoding.UTF8.GetString(scratch.Output.WrittenSpan);
		ResourceGuard.OutputLength(svg.Length, limits);
		_bufferPool.Return(scratch);
		return svg;
	}

	/// <summary>Writes the SVG of <paramref name="document"/> to <paramref name="utf8Destination"/> as UTF-8.</summary>
	/// <inheritdoc cref="RenderSvg(MermaidDocument, RenderOptions?, CancellationToken)"/>
	[DotNetOnly]
	public void RenderSvg(
		MermaidDocument document,
		IBufferWriter<byte> utf8Destination,
		RenderOptions? options = null,
		CancellationToken cancellationToken = default)
	{
		ArgumentNullException.ThrowIfNull(utf8Destination);
		var limits = options?.Limits ?? _options.Limits;
		var checkpoint = Checkpoint.Start(limits, cancellationToken);
		document = WithData(document, ref options, limits, checkpoint);
		var scratch = _bufferPool.Rent();
		var sink = scratch.Sink as BufferWriterSink ?? new BufferWriterSink();
		scratch.Sink = sink;
		sink.Start(utf8Destination);
		scratch.Output.Sink = sink;
		Draw(document, scratch.Output, options, limits, checkpoint, scratch);
		scratch.Output.Flush();
		scratch.Output.Sink = null;
		ResourceGuard.OutputLength(sink.Written, limits);
		sink.Release();
		_bufferPool.Return(scratch);
	}

	public string Write(MermaidDocument document, WriteOptions? options = null)
	{
		ArgumentNullException.ThrowIfNull(document);
		var module = ModuleFor(document);
		var builder = new StringBuilder();
		PreambleWriter.Write(builder, document);
		module.WriteDocument(document, builder);
		var newLine = (options ?? WriteOptions.Default).NewLine;
		return newLine == "\n" ? builder.ToString() : builder.Replace("\n", newLine).ToString();
	}

	/// <summary>
	/// The type mermaid.js's detectors give the source, then the first added module's whose detector matches, or
	/// <c>null</c>. <paramref name="keyword"/> is the offset of the text the detectors see.
	/// </summary>
	internal string? DetectType(ReadOnlySpan<char> source, int bodyStart, out int keyword)
	{
		var type = DiagramDetector.Detect(source, bodyStart, out keyword);
		if (type is not null)
		{
			return type;
		}

		foreach (var module in _addedModules)
		{
			if (module.Detect(source[keyword..]))
			{
				return module.DiagramType;
			}
		}

		return null;
	}

	private MermaidDocument? TryParseCore(
		ReadOnlySpan<char> source,
		ResourceLimits limits,
		AnimationOptions animation,
		List<MermaidDiagnostic> diagnostics,
		Checkpoint checkpoint,
		Mockups.MockupFiles? mockups = null)
	{
		ResourceGuard.Start(source, limits, checkpoint);
		var preamble = new PreambleDocument();
		if (!PreambleParser.TryParse(source, preamble, diagnostics, limits, out var bodyStart, checkpoint))
		{
			return null;
		}

		var type = DetectType(source, bodyStart, out var keyword);
		if (type is null)
		{
			diagnostics.Add(Error(
				NoTypeDetected + DiagramDetector.DetectedText(source[keyword..]),
				source,
				keyword));
			return null;
		}

		if (type == "---")
		{
			var name = DocumentKey.StartsWithMarker(source[keyword..], OpenApiDocument.Type) ? "OpenAPI spec"
				: DocumentKey.StartsWithMarker(source[keyword..], AsyncApiDocument.Type) ? "AsyncAPI document" : null;
			diagnostics.Add(Error(
				name is not null
					? $"An {name} that starts with --- needs front matter before it, because a first --- starts the front matter. Put ---, {{}} and --- on three lines before the {name[(name.IndexOf(' ') + 1)..]}."
					: JsonSchemaDetector.StartsWithMarker(source[keyword..])
					? "A JSON Schema that starts with --- needs front matter or the keyword line jsonschema before it, because a first --- starts the front matter."
					: "Diagrams beginning with --- are not valid. If you were trying to use a YAML front-matter, please ensure that you've correctly opened and closed the YAML front-matter with un-indented `---` blocks",
				source,
				keyword));
			return null;
		}

		if (!_modules.TryGetValue(type, out var module))
		{
			diagnostics.Add(Error(AddedTypes.Missing(type) ?? $"STM does not support the {type} diagram yet.", source, keyword));
			return null;
		}

		checkpoint.Check();
		var context = new DiagramParseContext(type, keyword, limits, diagnostics, checkpoint);
		var document = mockups is not null && module is Mockups.MockupModule mockup ? mockup.Parse(source, context, mockups) : module.ParseDocument(source, context);
		if (document is null)
		{
			if (!diagnostics.Exists(d => d.Severity == DiagnosticSeverity.Error))
			{
				diagnostics.Add(Error($"The {type} diagram did not parse.", source, keyword));
			}

			return null;
		}

		SharedAnnotations.Read(source, context, document);
		document.Title = preamble.Title;
		document.DisplayMode = preamble.DisplayMode;
		document.FrontMatterConfig = preamble.FrontMatterConfig;
		document.Directives.InsertRange(0, preamble.Directives);
		if (UnknownLook(document) is { } unknown)
		{
			diagnostics.Add(unknown);
		}

		if (preamble.FrontMatterAnimation is { } block)
		{
			document.FrontMatterAnimation = block;
			document.Animation = ReadAnimation(source, block, document, module, LookFor(document, null).Options.Enhances(module.DiagramType), limits, checkpoint);
			if (animation is { Enabled: true, OnProblem: AnimationProblemMode.Refuse } && FirstError(document.Animation) is { } error)
			{
				diagnostics.Add(error.ToDiagnostic());
				return null;
			}
		}

		return document;
	}

	/// <summary>The animation <paramref name="block"/> gives <paramref name="document"/>, with its problems placed in <paramref name="source"/>.</summary>
	/// <param name="enhanced">Whether the look the document or the instance picks enhances the type. One that only a render's options name is not known here.</param>
	private static DiagramAnimation ReadAnimation(
		ReadOnlySpan<char> source,
		MermaidValue block,
		MermaidDocument document,
		IDiagramModule module,
		bool enhanced,
		ResourceLimits limits,
		Checkpoint checkpoint)
	{
		var scope = ScopeOf(module, document);
		scope.LinksAreCells &= enhanced;
		var order = OrderOf(module, document, scope, limits);
		return PreambleParser.ReadAnimation(source, limits, checkpoint) is var (value, span, spans)
			? AnimationReader.Read(value, span, spans, scope, order, limits, checkpoint)
			: AnimationReader.Read(block, default, null, scope, order, limits, checkpoint);
	}

	private static AnimationScope ScopeOf(IDiagramModule module, MermaidDocument document, IReadOnlyList<ScopeFollower>? followers = null)
	{
		var scope = module is DiagramModuleBase { Animated: true } animated ? animated.AnimationScope(document) : AnimationScope.None(document.DiagramType);
		scope.Title = document.Title;
		scope.Follow(followers ?? []);
		return scope;
	}

	private static DiagramOrder? OrderOf(IDiagramModule module, MermaidDocument document, AnimationScope scope, ResourceLimits? limits = null) =>
		module is DiagramModuleBase { Animated: true } ordered ? new DiagramOrder(ordered, document, scope, limits) : null;

	/// <summary>
	/// The source with the preset, the steps or the highlights of its front matter's <c>animation</c> block replaced by the tracks and
	/// marks they expand to, as <c>stm animate --expand</c> prints it. The block's own tracks follow the expanded ones,
	/// and its own marks replace theirs. The other lines of the source are kept. A source whose block has no preset, no highlights and
	/// no steps, or that has no block, is returned as it is. The same source always gives the same text, and
	/// <see cref="Parse"/> of the text gives the animation <see cref="Parse"/> of the source gives, without the problems
	/// the expansion dropped.
	/// </summary>
	/// <exception cref="MermaidParseException">The source does not parse.</exception>
	public string ExpandAnimation(ReadOnlySpan<char> source, ParseOptions? options = null, CancellationToken cancellationToken = default)
	{
		var limits = options?.Limits ?? _options.Limits;
		var checkpoint = Checkpoint.Start(limits, cancellationToken);
		var document = Parse(source, limits, AnimationOptions.Default, checkpoint, MockupFilesOf(options));
		if (document.FrontMatterAnimation is not { } block)
		{
			return source.ToString();
		}

		var module = ModuleFor(document);
		var scope = ScopeOf(module, document);
		return AnimationReader.Expand(block, scope, OrderOf(module, document, scope, limits), limits, checkpoint) is { } expanded
			? PreambleParser.ReplaceAnimation(source, expanded, limits, checkpoint)
			: source.ToString();
	}

	private static AnimationProblem? FirstError(DiagramAnimation animation)
	{
		foreach (var problem in animation.Problems)
		{
			if (problem.Severity == DiagnosticSeverity.Error)
			{
				return problem;
			}
		}

		return null;
	}

	/// <summary>
	/// Gives <paramref name="diagnostics"/> each problem of the document's animation, or throws on its first error when
	/// <paramref name="options"/> refuses them. A disabled animation reports nothing.
	/// </summary>
	private static void ReportAnimation(MermaidDocument document, AnimationOptions options, ICollection<MermaidDiagnostic>? diagnostics)
	{
		if (!options.Enabled || document.Animation is not { } animation)
		{
			return;
		}

		if (options.OnProblem == AnimationProblemMode.Refuse && FirstError(animation) is { } error)
		{
			throw new MermaidParseException(error.ToDiagnostic());
		}

		if (diagnostics is null)
		{
			return;
		}

		foreach (var problem in animation.Problems)
		{
			diagnostics.Add(problem.ToDiagnostic());
		}
	}

	/// <summary>
	/// Draws the root <c>svg</c> as mermaid.js's <c>render</c> builds it: the size the module's layout gives, the
	/// accessibility title and description, the stylesheet, an empty group, then the module's drawing.
	/// </summary>
	/// <param name="capture">
	/// For the layers of <see cref="Render(MermaidDocument, RenderOptions?, CancellationToken)"/>, what the render gives
	/// them: the animation with its states and travels lowered, the placed callouts, groups and reasons, and the
	/// recording of its animated elements. The render is then in the attribute output, without
	/// <see cref="Looks.LookOptions.CompactOutput"/>.
	/// </param>
	private void Draw(MermaidDocument document, PooledBufferWriter output, RenderOptions? options, ResourceLimits limits, Checkpoint checkpoint, RenderScratch scratch, AnimatedCapture? capture = null)
	{
		ArgumentNullException.ThrowIfNull(document);
		var module = ModuleFor(document);
		checkpoint.Check();
		var id = options?.SvgId ?? DefaultSvgId;
		if (!CssText.IsIdentifier(id))
		{
			throw new ArgumentException($"The SVG id '{id}' is not a CSS identifier.", nameof(options));
		}

		var look = LookFor(document, options);
		ReportLook(document, options);
		var animationOptions = options?.Animation ?? _options.Animation;
		ReportAnimation(document, animationOptions, options?.Diagnostics);
		var chosen = AnimationEndings.Played(document.Animation, animationOptions, options?.Diagnostics);
		var documentConfig = PreambleConfig.Resolve(document, document.DiagramType);
		if ((options?.StrictStyling ?? _options.StrictStyling) is { } strict)
		{
			var styler = new StrictStyler(strict, options?.Diagnostics, report: true);
			if (LookAnnotation(document) is { } annotation)
			{
				styler.Drop($"@look {annotation.Value}");
			}

			documentConfig = styler.Config(documentConfig);
			if (module is DiagramModuleBase strippable)
			{
				document = strippable.Strip(document, styler);
			}
		}

		var styles = Styles(StyleKey(document.DiagramType, documentConfig, look, options), options);
		var config = styles.Config;
		var context = new DiagramRenderContext(styles, id, _textMeasurer, _icons, _layoutEngines, limits, options?.AllowRemoteImages ?? _options.AllowRemoteImages, options?.Diagnostics, checkpoint)
		{
			Now = options?.Now ?? limits.TimeProvider.GetUtcNow(),
			Scratch = scratch,
			Look = look.Options,
			MathRandomSeed = options?.MathRandomSeed ?? 0,
			State = options?.State,
			CollapsedGroups = options?.CollapsedGroups,
			Level = Levels.LevelChoice.Of(options),
			Played = animationOptions.Enabled && module is DiagramModuleBase { Animated: true, LaysOutPlayed: true } ? capture?.Source ?? chosen : null,
		};
		var frame = FramedPicture.FrameOf(document, module, context);
		context.TitleInFrame = !string.IsNullOrWhiteSpace(frame?.Title);
		var notes = FramedPicture.NotesOf(document, module, context);
		var layout = module.LayoutDocument(document, context);
		checkpoint.Check();

		var svgOutput = options?.Output ?? _options.Output;
		if (capture is not null && !svgOutput.PresentationAttributes)
		{
			svgOutput = SvgOutput.Attributes;
		}

		// The stylesheet output plays the animation, and the layers of Render's animation play the one it gives with the
		// edge animations of mermaid.js's own syntax, which the stylesheet output draws as mermaid.js does. A travel that
		// draws overlays is lowered only for an output that plays it, from the links the layout drew.
		var animated = module is DiagramModuleBase { Animated: true } animatedModule ? animatedModule : null;
		if (capture is not null)
		{
			capture.Model = animationOptions.Enabled ? Played(capture.Source, document, module, layout, limits, capture.Diagnostics) : null;
		}

		var cells = animated is not null && animated.DrawsLinksAsCells(layout);
		var played = capture is not null ? capture.Model : cells ? Played(chosen, document, module, layout, limits, options?.Diagnostics) : chosen;
		var model = animationOptions.Enabled && animated is not null ? played : null;
		var plays = capture is null ? !svgOutput.PresentationAttributes && model is not null : capture.Model is not null && animated is not null;
		var states = model is not null && AnimationStates.HasStates(model) ? AnimationStates.Lower(model, ScopeOf(module, document)) : null;
		var signs = notes.Count == 0 || states is null || animated is null
			? null
			: SignsOf(states, animated, layout, config);
		var marks = notes.Count == 0 ? null : PartMarks.Of(notes, (DiagramModuleBase)module, layout, context, signs);
		if (marks is not null)
		{
			frame = FramedPicture.FrameOf(document, module, context, marks);
		}

		var lowered = states?.Lowered ?? model;
		if (lowered is not null && animated is not null)
		{
			lowered = animated.LowerPlayed(document, lowered, states);
		}

		AnimationTarget Target(AnimationElement element) => element.Kind == AnimationElementKind.Overlay ? default : animated!.Target(layout, context, element);
		var overRows = plays && lowered is not null && animated is not null && animated.TravelsOverRows(layout);
		var messages = plays && lowered is not null && AnimationMessages.HasMessages(lowered, overRows, cells)
			? AnimationMessages.Lower(lowered, Target, (module as DiagramModuleBase)?.Sweep(layout, context), (module as DiagramModuleBase)?.Board(layout, context), (module as DiagramModuleBase)?.Bars(layout), overRows, cells)
			: null;
		lowered = messages?.Lowered ?? lowered;
		if (plays && lowered is not null && animated is not null && animated.FollowerNudge(layout) is { } toward)
		{
			lowered = AnimationFollowers.Lower(lowered, ScopeOf(module, document).Followers, toward);
		}

		var followers = plays && lowered is not null ? marks?.Followers(ScopeOf(module, document)) : null;
		if (followers is not null)
		{
			lowered = AnimationFollowers.Lower(lowered!, followers, (0, 0));
		}

		LayerRecording? layers = null;
		if (capture is not null)
		{
			capture.Animation = capture.Model is null ? null : animated is null ? capture.Model : lowered;
			capture.States = capture.Model is null ? null : states;
			capture.Messages = messages;
			capture.Followers = followers;
			capture.FontFamily = svgOutput.FontFamily;
			layers = capture.Recording = Record(capture.Animation, scratch.Output);
		}

		var svg = new SvgWriter(output, svgOutput, _textMeasurer, scratch, look.Options.CompactOutput && capture is null, layers);
		var writesAnimation = svg.WritesAnimation && model is not null && model.Steps.Count > 0 && model.Duration.Ticks > 0;

		// An output that plays the animation draws every state, and a still output the states of the final frame.
		var all = states is not null && (writesAnimation || (capture is not null && states.Lowered.Duration > TimeSpan.Zero));
		var roles = states is not null || messages is not null ? AnimationRoles.From(config.ThemeVariables, look.Look) : null;
		var room = states is null ? default : StatesRoom(states, animated, layout, config);
		var attention = states is not null && roles is not null && animated is not null && layout.ViewBox is { } diagram && AttentionDrawing.Draws(states)
			? new AttentionDrawing(states, ScopeOf(module, document), element => animated.Place(layout, element), diagram, roles, _textMeasurer, FontFamily(config), all, marks is null ? animated.Texts(layout, context) : [.. animated.Texts(layout, context), .. marks.Boxes], room)
			: null;
		var animation = svg.WritesAnimation && lowered is not null
			? AnimationStylesheet.Build(lowered, ScopeOf(module, document, followers), Target, id, animationOptions.Autoplay, states, messages, attention?.View)
			: null;
		context.Animation = animation;
		context.Scaled = (animation is not null || capture is not null) && lowered is not null
			? ScaledIds(lowered)
			: null;
		if (states is not null && roles is not null)
		{
			context.States = new StateDrawing(states, roles, _textMeasurer, FontFamily(config), all, animation);
		}

		if (messages is not null && roles is not null && (animation is not null || capture is not null))
		{
			context.Messages = new MessageDrawing(messages, roles, _textMeasurer, FontFamily(config), animation);
		}

		if (attention is not null)
		{
			attention.Sheet = animation;
		}

		if (capture is not null)
		{
			capture.Attention = attention;
		}

		var margin = attention?.Margin ?? room;
		if (messages is { Below: > 0 } && (animation is not null || capture is not null))
		{
			margin = (margin.Top, margin.Right, Math.Max(margin.Bottom, messages.Below), margin.Left);
		}

		// The frame stands around the picture and the overlays beside it, so none of them covers its words.
		FramedPicture? framed = null;
		if (frame is not null)
		{
			framed = new FramedPicture(frame, layout, margin, context, marks);
			margin = default;
		}

		if (capture is not null)
		{
			capture.Framed = framed;
		}

		var own = MermaidStylesheet.Own(config, look.Classes(layout.Classes), layout.ElementRules);
		WriteStart(svg, document, framed?.Root ?? layout, id, styles, animation is null ? own : [.. own, .. animation.Rules], animation, margin);
		checkpoint.Check();
		framed?.StartPicture(svg);
		var view = AnimationStylesheet.StartGroup(svg, animation?.ViewClass);
		module.RenderDocument(document, layout, svg, context);
		marks?.Write(svg, animation);
		attention?.Write(svg);
		AnimationStylesheet.EndGroup(svg, view);
		framed?.EndPicture(svg);
		checkpoint.Check();
		svg.EndElement();
		if (!svg.IsComplete)
		{
			throw new InvalidOperationException($"The {document.DiagramType} module left an element open.");
		}

		svg.GiveStacks(scratch);
	}

	/// <summary>The boxes of the signs of <paramref name="states"/>. It is a method of its own for the reason <see cref="StatesRoom"/> is.</summary>
	private List<Rendering.Shapes.ShapeBounds> SignsOf(AnimationStates states, DiagramModuleBase animated, DiagramLayout layout, Config.MermaidConfig config) =>
		StateDrawing.Signs(states, element => animated.Place(layout, element), text => StateDrawing.PillWidth(text, _textMeasurer, FontFamily(config)));

	/// <summary>
	/// How far the root grows past <paramref name="layout"/> for the badges, the counts and the rings of
	/// <paramref name="states"/>. It is not a part of <see cref="Draw"/>, because what its lambda captures would make
	/// the closure that every render allocates larger.
	/// </summary>
	private (double Top, double Right, double Bottom, double Left) StatesRoom(AnimationStates states, DiagramModuleBase? animated, DiagramLayout layout, Config.MermaidConfig config)
	{
		var room = states.HasElementOverlays ? StateDrawing.Margin : default;
		if (animated is null || layout.ViewBox is not { } box
			|| animated.StatesBox(layout, states, text => StateDrawing.PillWidth(text, _textMeasurer, FontFamily(config))) is not { IsEmpty: false } reach)
		{
			return room;
		}

		return (
			Math.Max(room.Top, Math.Ceiling(box.Y + 2 - reach.MinY)),
			Math.Max(room.Right, Math.Ceiling(reach.MaxX + 2 - box.X - box.Width)),
			Math.Max(room.Bottom, Math.Ceiling(reach.MaxY + 2 - box.Y - box.Height)),
			Math.Max(room.Left, Math.Ceiling(box.X + 2 - reach.MinX)));
	}

	/// <summary>
	/// Writes the root <c>svg</c> start tag with its accessibility title and description, the stylesheet and the empty
	/// <c>g</c> mermaid.js writes before the diagram. The stylesheet is the shared rules of <paramref name="styles"/>, then
	/// <paramref name="own"/>. With <paramref name="animation"/>, the description ends with its steps' labels, and its
	/// <c>metadata</c> element follows the stylesheet. The module's render follows, then the root's end.
	/// </summary>
	/// <param name="margin">How far the root's size and view box grow past the layout's, for the overlays of the animation's actions.</param>
	internal static void WriteStart(
		SvgWriter svg,
		MermaidDocument document,
		DiagramLayout layout,
		string id,
		MermaidStyles styles,
		IReadOnlyList<CssRule> own,
		AnimationStylesheet? animation = null,
		(double Top, double Right, double Bottom, double Left) margin = default)
	{
		var description = document.ReadDescription;
		if (animation?.Description(description) is { } story && (description is not null || story.Length > 0))
		{
			description = story;
		}

		var (top, right, bottom, left) = margin;
		svg.StartElement("svg");
		svg.WriteAttribute("id", id);
		svg.WriteAttribute("width", layout.Width + left + right);
		if (layout.Height is { } height)
		{
			svg.WriteAttribute("height", height + top + bottom);
		}

		if (layout.ViewBox is { } box)
		{
			svg.WriteAttribute("viewBox", $"{box.X - left} {box.Y - top} {box.Width + left + right} {box.Height + top + bottom}");
		}

		svg.WriteAttribute("role", "graphics-document document");
		svg.WriteAttribute("aria-roledescription", document.DiagramType);
		if (document.ReadTitle is not null)
		{
			svg.WriteAttribute("aria-labelledby", "chart-title-" + id);
		}

		if (description is not null)
		{
			svg.WriteAttribute("aria-describedby", "chart-desc-" + id);
		}

		WriteTextElement(svg, "title", "chart-title-" + id, document.ReadTitle);
		WriteTextElement(svg, "desc", "chart-desc-" + id, description);
		svg.WriteStyle(styles, own);
		if (animation is not null)
		{
			svg.StartElement("metadata");
			svg.WriteAttribute("class", AnimationStylesheet.MetadataClass);
			svg.WriteText(animation.Metadata);
			svg.EndElement();
		}

		svg.StartElement("g");
		svg.EndElement();
	}

	/// <summary>The theme's <c>fontFamily</c>, which the text of the state actions and of a <see cref="Rendering.FrameLayout"/> is measured in.</summary>
	internal static string FontFamily(Config.MermaidConfig config) =>
		config.ThemeVariables is { Kind: MermaidValueKind.Mapping } variables && variables["fontFamily"] is { Kind: MermaidValueKind.String } family
			? family.String
			: config.FontFamily ?? "\"trebuchet ms\", verdana, arial, sans-serif";

	private static void WriteTextElement(SvgWriter svg, string name, string id, string? text)
	{
		if (text is null)
		{
			return;
		}

		svg.StartElement(name);
		svg.WriteAttribute("id", id);
		svg.WriteText(text);
		svg.EndElement();
	}

	public MermaidStyles ResolveStyles(MermaidDocument document, RenderOptions? options = null)
	{
		ArgumentNullException.ThrowIfNull(document);
		ModuleFor(document.DiagramType);
		return Styles(StyleKey(document, options), options);
	}

	public MermaidStyles ResolveStyles(string diagramType, RenderOptions? options = null)
	{
		ArgumentNullException.ThrowIfNull(diagramType);
		ModuleFor(diagramType);
		return Styles(StyleKey(diagramType, PreambleConfig.None, LookFor(options), options), options);
	}

	/// <summary>The key of a render of <paramref name="document"/>, whose config is without the keys strict styling drops.</summary>
	private MermaidStyleKey StyleKey(MermaidDocument document, RenderOptions? options)
	{
		var documentConfig = PreambleConfig.Resolve(document, document.DiagramType);
		if ((options?.StrictStyling ?? _options.StrictStyling) is { } strict)
		{
			documentConfig = new StrictStyler(strict, null, report: false).Config(documentConfig);
		}

		return StyleKey(document.DiagramType, documentConfig, LookFor(document, options), options);
	}

	/// <summary>
	/// The key of a render. A site config of the call gets its own <see cref="ConfigSite"/>, so a call that passes a new
	/// one hashes it and, unless an equal key is cached, initializes it.
	/// </summary>
	private MermaidStyleKey StyleKey(string diagramType, MermaidValue documentConfig, ResolvedLook look, RenderOptions? options)
	{
		var site = options?.SiteConfig is { } siteConfig ? look.SiteOf(WithLockedKeys(siteConfig, _options.LockedKeys)) : look.Site;
		return new MermaidStyleKey(diagramType, _modules.GetValueOrDefault(diagramType) as IDiagramStyleRules, site, documentConfig, look.PerCall || !ReferenceEquals(site, look.Site) || documentConfig.Entries.Count > 0);
	}

	/// <summary>
	/// The look a render of <paramref name="document"/> draws in: the one its <c>@look</c> names when the instance has it,
	/// and otherwise the options' or the instance's. <see cref="MermaidOptions.LockLook"/> and strict styling keep the
	/// host's.
	/// </summary>
	/// <inheritdoc cref="LookFor(RenderOptions?)"/>
	private ResolvedLook LookFor(MermaidDocument document, RenderOptions? options)
	{
		var host = LookFor(options);
		return LookAnnotation(document) is { Value: { } name } && !_options.LockLook && (options?.StrictStyling ?? _options.StrictStyling) is null
			? FindLook(name) ?? host
			: host;
	}

	/// <summary>The last <c>@look</c> of the document that has a name, which is the one that counts, or <c>null</c>.</summary>
	private static MermaidAnnotation? LookAnnotation(MermaidDocument document)
	{
		var annotations = document.DiagramAnnotations;
		for (var i = annotations.Count - 1; i >= 0; i--)
		{
			if (annotations[i] is { Word: "look", Ignored: false, Value: not null } annotation)
			{
				return annotation;
			}
		}

		return null;
	}

	/// <summary>The warning that the document's <c>@look</c> names no look of this instance, or <c>null</c>.</summary>
	private MermaidDiagnostic? UnknownLook(MermaidDocument document) =>
		LookAnnotation(document) is { Value: { } name } annotation && FindLook(name) is null
			? new MermaidDiagnostic(DiagnosticSeverity.Warning, $"'@look' takes the name of a look, and no look is named '{name}'.", annotation.Line, annotation.ValueColumn) { Length = name.Length }
			: null;

	/// <summary>
	/// Gives the options' diagnostics the warning of <see cref="UnknownLook"/>, unless the host's look is kept whatever
	/// the document names, or the diagnostics have it from the parse.
	/// </summary>
	private void ReportLook(MermaidDocument document, RenderOptions? options)
	{
		if (options?.Diagnostics is not { } diagnostics || _options.LockLook || (options.StrictStyling ?? _options.StrictStyling) is not null
			|| UnknownLook(document) is not { } unknown)
		{
			return;
		}

		foreach (var given in diagnostics)
		{
			if (given.Line == unknown.Line && given.Column == unknown.Column && given.Message == unknown.Message)
			{
				return;
			}
		}

		diagnostics.Add(unknown);
	}

	/// <summary>The look the options name or give, or the instance's.</summary>
	/// <exception cref="ArgumentException">
	/// No look answers to <see cref="RenderOptions.Look"/>, it and <see cref="RenderOptions.DiagramLook"/> are both set,
	/// or the given look has no name.
	/// </exception>
	private ResolvedLook LookFor(RenderOptions? options)
	{
		if (options is null)
		{
			return _look;
		}

		if (options.DiagramLook is { } given)
		{
			if (options.Look is not null)
			{
				throw BothLooks(nameof(options));
			}

			return LookKey.Same(_look.Look, given) ? _look : Known(given) ?? _passedLooks.GetOrAdd(given);
		}

		return options.Look is { } name ? LookFor(name, nameof(options)) : _look;
	}

	/// <summary>
	/// The resolved look of the instance's look or built-in scheme of <paramref name="look"/>'s name when that look is
	/// <paramref name="look"/> or draws alike, else <c>null</c>.
	/// </summary>
	private ResolvedLook? Known(IDiagramLook look)
	{
		if (look.Name is not { } name)
		{
			return null;
		}

		if (_looks.TryGetValue(name, out var known))
		{
			return LookKey.Same(known.Look, look) ? known : null;
		}

		var index = ColorSchemeLook.BuiltInIndex(name);
		return index >= 0 && LookKey.Same(ColorSchemeLook.BuiltIn[index], look) ? LookFor(name, nameof(look)) : null;
	}

	/// <summary>The looks of <see cref="RenderOptions.DiagramLook"/> the instance keeps resolved.</summary>
	internal ResolvedLookCache PassedLooks => _passedLooks;

	private static ArgumentException BothLooks(string parameter) =>
		new("The options set both Look and DiagramLook. Set one of them.", parameter);

	/// <summary>The look of the instance named <paramref name="name"/>, else the built-in scheme, resolved on first use.</summary>
	/// <exception cref="ArgumentException">No look answers to <paramref name="name"/>.</exception>
	private ResolvedLook LookFor(string? name, string parameter) =>
		FindLook(name ?? StmDefaultLook.Instance.Name) ?? throw new ArgumentException($"No look is named '{name}'.", parameter);

	/// <summary>The look of the instance named <paramref name="name"/>, else the built-in scheme, resolved on first use, or <c>null</c>.</summary>
	private ResolvedLook? FindLook(string name)
	{
		if (_looks.TryGetValue(name, out var look))
		{
			return look;
		}

		var index = ColorSchemeLook.BuiltInIndex(name);
		if (index < 0)
		{
			return null;
		}

		if (Volatile.Read(ref _schemes[index]) is { } scheme)
		{
			return scheme;
		}

		var made = new ResolvedLook(ColorSchemeLook.BuiltIn[index], _themes, _siteConfig);
		return Interlocked.CompareExchange(ref _schemes[index], made, null) ?? made;
	}

	/// <summary>The styles the options pass in when their key is <paramref name="key"/>, or the cache's.</summary>
	private MermaidStyles Styles(MermaidStyleKey key, RenderOptions? options) =>
		options?.Styles is { } given && given.Key.Equals(key) ? given : _styleCache.GetOrAdd(key, CreateStyles);

	private IDiagramModule ModuleFor(MermaidDocument document) => ModuleFor(document.DiagramType);

	private IDiagramModule ModuleFor(string diagramType) =>
		_modules.TryGetValue(diagramType, out var module)
			? module
			: throw new NotSupportedException(AddedTypes.Missing(diagramType) ?? $"No diagram module handles the {diagramType} diagram.");

	/// <summary>
	/// The groups of the diagram in <paramref name="source"/> that a host can collapse and expand, in the order of the
	/// source, each with whether a render with <paramref name="options"/> draws it collapsed. A flowchart's subgraphs are
	/// such groups, and a diagram of another type has none.
	/// </summary>
	/// <exception cref="MermaidParseException">The source does not parse.</exception>
	public IReadOnlyList<DiagramGroup> Groups(string source, RenderOptions? options = null)
	{
		ArgumentNullException.ThrowIfNull(source);
		if (Parse(source) is not FlowchartDocument document)
		{
			return [];
		}

		var site = options?.SiteConfig is { } given ? WithLockedKeys(given, _options.LockedKeys) : _siteConfig;
		var config = MermaidConfig.Resolve(site, document, document.DiagramType);
		return FlowchartCollapse.Groups(document, config.Dread.Collapse, options?.CollapsedGroups);
	}

	/// <summary>The site config with <c>secure</c> set to <paramref name="lockedKeys"/>, when that is not <c>null</c>.</summary>
	private static MermaidValue? WithLockedKeys(MermaidValue? siteConfig, IReadOnlyList<string>? lockedKeys)
	{
		if (lockedKeys is null)
		{
			return siteConfig;
		}

		var entries = siteConfig is { Kind: MermaidValueKind.Mapping }
			? new OrderedDictionary<string, MermaidValue>(siteConfig.Entries, StringComparer.Ordinal)
			: new OrderedDictionary<string, MermaidValue>(StringComparer.Ordinal);
		var secure = new List<MermaidValue>(lockedKeys.Count);
		foreach (var key in lockedKeys)
		{
			secure.Add(MermaidValue.FromString(key));
		}

		entries["secure"] = MermaidValue.FromItems(secure);
		return MermaidValue.FromEntries(entries);
	}

	private static HashSet<string> ScaledIds(DiagramAnimation animation)
	{
		var ids = new HashSet<string>(StringComparer.Ordinal);
		foreach (var track in animation.Tracks)
		{
			if (track.Property == AnimationProperty.Scale)
			{
				foreach (var element in track.Elements)
				{
					ids.Add(element.Id);
				}
			}
		}

		return ids;
	}

	private static MermaidDiagnostic Error(string message, ReadOnlySpan<char> source, int offset)
	{
		var (line, column) = TextPosition.Of(source, offset);
		return new(DiagnosticSeverity.Error, message, line, column);
	}

	/// <summary>The front matter and directives, before the module's parser makes the document.</summary>
	private sealed class PreambleDocument : MermaidDocument
	{
		public override string DiagramType => "";
	}

	// Writes the render's buffer to an IBufferWriter each time it is full and at the end, and counts the bytes. A
	// RenderScratch keeps one for the next render.
	[DotNetOnly]
	private sealed class BufferWriterSink : BufferSink
	{
		private IBufferWriter<byte>? _destination;

		public long Written { get; private set; }

		public void Start(IBufferWriter<byte> destination)
		{
			_destination = destination;
			Written = 0;
		}

		public void Release() => _destination = null;

		public override void Write(byte[] bytes, int count)
		{
			_destination!.Write(bytes.AsSpan(0, count));
			Written += count;
		}
	}
}
