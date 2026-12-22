// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class Mermaid implements IMermaid {
	static const String DefaultSvgId = "mermaid";
	late final MermaidOptions _options;
	late final Map<String, ResolvedLook> _looks;
	late final ResolvedLook _look;
	late final List<ResolvedLook?> _schemes;
	late final ResolvedLookCache _passedLooks;
	MermaidValue? _siteConfig = null;
	late final Map<String, IDiagramModule> _modules;
	late final List<IDiagramModule?> _addedModules;
	late final ITextMeasurer _textMeasurer;
	late final IIconProvider _icons;
	late final List<ILayoutEngine> _layoutEngines;
	late final IThemeProvider _themes;
	late final IMermaidStyleCache _styleCache;
	late final MermaidBufferPool _bufferPool;
	static final Mermaid default_ = Mermaid.makeDefault();

	Mermaid(MermaidOptions? options, List<IDiagramModule>? modules, ITextMeasurer? textMeasurer, IIconProvider? icons, List<ILayoutEngine>? layoutEngines, IThemeProvider? themes, IMermaidStyleCache? styleCache, MermaidBufferPool? bufferPool, List<IDiagramLook>? looks, IElkLayoutEngine? elkEngine) {
		this._bufferPool = bufferPool ?? (MermaidBufferPool(null, 1048576));
		this._options = options ?? MermaidOptions.default_;
		this._addedModules = (modules == null) ? (<IDiagramModule?>[]) : (List<IDiagramModule?>.of(<IDiagramModule?>[...modules!], growable: false));
		Map<String, IDiagramModule> byType = <String, IDiagramModule>{};
		List<IDiagramModule?> t19027_a = List<IDiagramModule?>.of(<IDiagramModule?>[...Mermaid.coreModules, ...this._addedModules], growable: false);
		int t19028_o = 0;
		int t19029_n = t19027_a.length;
		for (int t19030_i = 0; t19030_i < t19029_n; t19030_i++) {
			IDiagramModule module = t19027_a[t19028_o + t19030_i]!;
			{
				if (module == null) {
					throw ArgumentError("ArgumentNullException: modules");
				}
				byType[module.diagramType] = module;
			}
		}
		this._modules = Map<String, IDiagramModule>.of(byType);
		this._textMeasurer = textMeasurer ?? TextMeasurer.default_;
		this._icons = icons ?? IconRegistry.default_;
		this._layoutEngines = LayoutEngines((layoutEngines == null) ? (<ILayoutEngine>[]) : (<ILayoutEngine>[...layoutEngines!]), elkEngine, this._options.dagreForElk);
		this._themes = themes ?? MermaidThemes.default_;
		this._siteConfig = Mermaid.withLockedKeys(this._options.siteConfig, this._options.lockedKeys);
		Map<String, ResolvedLook> byName = <String, ResolvedLook>{};
		List<IDiagramLook> t19031_l = (looks == null) ? Mermaid.coreLooks : (List<IDiagramLook?>.of(<IDiagramLook?>[...Mermaid.coreLooks, ...looks!], growable: false)).cast<IDiagramLook>();
		int t19032_n = t19031_l.length;
		for (int t19033_i = 0; t19033_i < t19032_n; t19033_i++) {
			IDiagramLook look = t19031_l[t19033_i];
			{
				if (look == null) {
					throw ArgumentError("ArgumentNullException: looks");
				}
				byName[look.name] = ResolvedLook(look, this._themes, this._siteConfig, false);
			}
		}
		this._looks = Map<String, ResolvedLook>.of(byName);
		this._schemes = List<ResolvedLook?>.filled(15, null);
		this._passedLooks = ResolvedLookCache(this._themes, this._siteConfig, 64);
		IDiagramLook? given = null;
		this._look = ((given = this._options.diagramLook) != null) ? ((this._options.look == null) ? (this.known(given!) ?? (ResolvedLook(given!, this._themes, this._siteConfig, false))) : (throw Mermaid.bothLooks("options"))) : this.lookForStringString(this._options.look, "options");
		this._styleCache = styleCache ?? (MermaidStyleCache(64));
	}

	RenderedSvg renderCharSpanRenderOptionsCancellationToken(Uint16List source_a, int source_o, int source_n, RenderOptions? options, CancellationToken cancellationToken) {
		ResourceLimits limits = ((options == null) ? null : options!.limits) ?? this._options.limits;
		Checkpoint checkpoint = Checkpoint.start(limits, cancellationToken);
		return this.renderMermaidDocumentRenderOptionsResourceLimitsCheckpoint(this.parseCharSpanResourceLimitsAnimationOptionsCheckpoint(source_a, source_o, source_n, limits, ((options == null) ? null : options!.animation) ?? this._options.animation, checkpoint), options, limits, checkpoint);
	}

	RenderedSvg renderMermaidDocumentRenderOptionsCancellationToken(MermaidDocument document, RenderOptions? options, CancellationToken cancellationToken) {
		ResourceLimits limits = ((options == null) ? null : options!.limits) ?? this._options.limits;
		return this.renderMermaidDocumentRenderOptionsResourceLimitsCheckpoint(document, options, limits, Checkpoint.start(limits, cancellationToken));
	}

	RenderedSvg renderMermaidDocumentRenderOptionsResourceLimitsCheckpoint(MermaidDocument document, RenderOptions? options, ResourceLimits limits, Checkpoint checkpoint) {
		if (document == null) {
			throw ArgumentError("ArgumentNullException: document");
		}
		List<RenderOptions?> t18990_r = List<RenderOptions?>.filled(1, null);
		t18990_r[0] = options;
		MermaidDocument t18991_v;
		try {
			t18991_v = this.withDataMermaidDocumentRefRenderOptionsResourceLimitsCheckpoint(document, t18990_r, limits, checkpoint);
		} finally {
			options = t18990_r[0];
		}
		document = t18991_v;
		(String, AnimatedSvg?) t18993_t = this.renderAnimated(document, options, limits, checkpoint);
		String? svg = t18993_t.$1;
		AnimatedSvg? animation = t18993_t.$2;
		DiagramModuleBase? module = null;
		IDiagramModule t18994_p;
		return RenderedSvg.ofStringAnimatedSvgIReadOnlyList(svg!, animation, ((module = ((t18994_p = this.moduleForMermaidDocument(document)) is DiagramModuleBase) ? (t18994_p as DiagramModuleBase?) : null) != null) ? module!.states(document) : null);
	}

	(String, AnimatedSvg?) renderAnimated(MermaidDocument document, RenderOptions? options, ResourceLimits limits, Checkpoint checkpoint) {
		AnimationOptions animationOptions = ((options == null) ? null : options!.animation) ?? this._options.animation;
		DiagramAnimation? played = AnimationEndings.played(document.animation, animationOptions, null);
		DiagramAnimation? model = ((animationOptions.enabled && (played != null)) && (played!.duration.ticks > 0)) ? played! : null;
		DiagramModuleBase? edgeModule = null;
		IDiagramModule t18995_p;
		bool edges = (animationOptions.enabled && ((edgeModule = ((t18995_p = this.moduleForMermaidDocument(document)) is DiagramModuleBase) ? (t18995_p as DiagramModuleBase?) : null) != null)) && edgeModule!.mayAnimateEdges(document);
		if ((model == null) && (!edges)) {
			return (this.renderSvgMermaidDocumentRenderOptionsResourceLimitsCheckpoint(document, options, limits, checkpoint), null);
		}
		DiagramModuleBase? drawn = null;
		IDiagramModule t18996_p;
		bool shared = ((((options == null) ? null : options!.output) ?? this._options.output).presentationAttributes && (!this.lookForRenderOptions(options).options.compactOutput)) && ((model == null) || (((!AnimationStates.hasStates(model!)) && (!AnimationMessages.hasMessages(model!))) && (!(((drawn = ((t18996_p = this.moduleForMermaidDocument(document)) is DiagramModuleBase) ? (t18996_p as DiagramModuleBase?) : null) != null) && drawn!.layersDrawMore(document, model!)))));
		String? svg = shared ? null : this.renderSvgMermaidDocumentRenderOptionsResourceLimitsCheckpoint(document, options, limits, checkpoint);
		RenderOptions? layerOptions = options;
		if ((!shared) && ((options != null) && (options!.diagnostics != null))) {
			RenderOptions t18998_new = options!.copy();
			t18998_new.diagnostics = null;
			layerOptions = t18998_new;
		}
		(String, LayeredDocument?, String, List<AnimatedLayer>, int) t18999_t = this.renderLayers(document, layerOptions, limits, checkpoint, model, (options == null) ? null : options!.diagnostics);
		String? still = t18999_t.$1;
		LayeredDocument? layered = t18999_t.$2;
		String? base_ = t18999_t.$3;
		List<AnimatedLayer>? layers = t18999_t.$4;
		int total = t18999_t.$5;
		if (layered == null) {
			return (svg ?? still!, null);
		}
		DiagramAnimation playing = layered!.model;
		if (playing.endings.length == 0) {
			String single = layered!.manifest(null, null, null);
			ResourceGuard.outputLength(total + (single.length), limits);
			return (svg ?? still!, AnimatedSvg(layered!, still!, base_!, layers!, single, limits, null));
		}
		List<AnimatedSvg?> others = List<AnimatedSvg?>.filled(playing.endings.length, null);
		RenderOptions? quiet = null;
		if (options != null) {
			RenderOptions t19000_new = options!.copy();
			t19000_new.diagnostics = null;
			quiet = t19000_new;
		}
		List<(int, DiagramAnimation)> t19001_l = AnimationEndings.others(playing);
		int t19002_n = t19001_l.length;
		for (int t19003_i = 0; t19003_i < t19002_n; t19003_i++) {
			(int, DiagramAnimation) t19004_e = t19001_l[t19003_i];
			int index = t19004_e.$1;
			DiagramAnimation animation = t19004_e.$2;
			{
				checkpoint.check(0, 0);
				if (animation!.duration.ticks <= 0) {
					continue;
				}
				(String, LayeredDocument?, String, List<AnimatedLayer>, int) t19005_t = this.renderLayers(document, quiet, limits, checkpoint, animation!, null);
				String other_1 = t19005_t.$1;
				LayeredDocument? other_2 = t19005_t.$2;
				String other_3 = t19005_t.$3;
				List<AnimatedLayer> other_4 = t19005_t.$4;
				int other_5 = t19005_t.$5;
				if (other_2 == null) {
					continue;
				}
				String own = other_2!.manifest(null, null, null);
				total += other_5 + (own.length);
				ResourceGuard.outputLength(total, limits);
				others[index] = AnimatedSvg(other_2!, other_1, other_3, other_4, own, limits, null);
			}
		}
		String manifest = layered!.manifest(null, null, others);
		ResourceGuard.outputLength(total + (manifest.length), limits);
		return (svg ?? still!, AnimatedSvg(layered!, still!, base_!, layers!, manifest, limits, others));
	}

	(String, LayeredDocument?, String, List<AnimatedLayer>, int) renderLayers(MermaidDocument document, RenderOptions? options, ResourceLimits limits, Checkpoint checkpoint, DiagramAnimation? model, List<MermaidDiagnostic>? diagnostics) {
		MermaidAnimatedCapture capture = MermaidAnimatedCapture(model, diagnostics);
		RenderScratch scratch = this._bufferPool.rent();
		this.draw(document, scratch.output, options, limits, checkpoint, scratch, capture);
		int t19009_p = scratch.output.writtenSpan;
		Int32List t19006_a = scratch.output._buffer;
		int t19007_o = t19009_p ~/ 67108864;
		int t19008_n = t19009_p % 67108864;
		Int32List bytes = t19006_a.sublist(t19007_o, t19007_o + t19008_n);
		this._bufferPool.return_(scratch);
		String still = Utf8Encoding.uTF8.getStringByteArray(bytes);
		ResourceGuard.outputLength(still.length, limits);
		DiagramAnimation? animation = null;
		DiagramAnimation? plays = null;
		if (((animation = capture.animation) == null) || ((plays = capture.model) == null)) {
			return (still, null, still, <AnimatedLayer>[], 0);
		}
		checkpoint.check(0, 0);
		LayeredDocument layered = LayeredDocument(bytes, capture.recording!, capture.fontFamily!, animation!, (((options == null) ? null : options!.animation) ?? this._options.animation).autoplay, Mermaid.scopeOf(this.moduleForMermaidDocument(document), document), checkpoint, plays!, capture.states, capture.messages, (capture.attention == null) ? null : capture.attention!.view);
		String base_ = layered.partSvgLayeredDocumentPart(layered.parts[0]);
		int total = base_.length;
		List<AnimatedLayer> layers = <AnimatedLayer>[];
		for (int i = 1; i < layered.parts.length; i++) {
			LayeredDocumentPart part_ = layered.parts[i];
			checkpoint.check(0, 0);
			String svg = layered.partSvgLayeredDocumentPart(part_);
			total += svg.length;
			ResourceGuard.outputLength(total, limits);
			AnimatedLayer t19012_new = AnimatedLayer(part_.id, part_.fileName, svg);
			t19012_new.shape = layered.shape(part_);
			t19012_new.box = layered.box(part_);
			layers.add(t19012_new);
		}
		return (still, layered, base_, layers, total);
	}

	static DiagramAnimation? played(DiagramAnimation? animation, MermaidDocument document, IDiagramModule module, DiagramLayout layout, ResourceLimits limits, List<MermaidDiagnostic>? diagnostics) {
		DiagramAnimation? model = animation;
		DiagramModuleBase? source = null;
		EdgeAnimations? edges = null;
		if (((source = module is DiagramModuleBase ? module as DiagramModuleBase : null) != null) && ((edges = source!.edgeAnimations(layout)) != null)) {
			List<String?> dropped = List<String?>.filled(1, null);
			model = edges!.with_(model, Mermaid.scopeOf(module, document), limits, dropped);
			if (dropped[0] != null) {
				if (diagnostics != null) {
					diagnostics!.add(MermaidDiagnostic.ofDiagnosticSeverityStringIntInt(1, dropped[0]!, 0, 0));
				}
			}
		}
		return ((model != null) && (model!.duration.ticks > 0)) ? model! : null;
	}

	static LayerRecording record(DiagramAnimation? animation, PooledBufferWriter document) {
		List<AnimationElement> elements = <AnimationElement>[];
		List<bool> painted = <bool>[];
		List<bool> scaled = <bool>[];
		Map<String, int> slots = <String, int>{};
		List<AnimationTrack> t19014_l = (animation == null) ? (<AnimationTrack>[]) : animation!.tracks;
		int t19015_n = t19014_l.length;
		for (int t19016_i = 0; t19016_i < t19015_n; t19016_i++) {
			AnimationTrack track = t19014_l[t19016_i];
			{
				List<AnimationElement> t19017_l = track.elements;
				int t19018_n = t19017_l.length;
				for (int t19019_i = 0; t19019_i < t19018_n; t19019_i++) {
					AnimationElement element = t19017_l[t19019_i];
					{
						Int32List slot = Int32List(1);
						if (!(dictionaryTryGetValue<String, int>(slots, element.id, slot, 0))) {
							slot[0] = elements.length;
							dictionaryAdd(slots, element.id, slot[0]);
							elements.add(element);
							painted.add(false);
							scaled.add(false);
						}
						int t19020_p;
						painted[slot[0]] |= (((((t19020_p = track.property) == 7) || (t19020_p == 6)) || (t19020_p == 3)) || (t19020_p == 4)) || (t19020_p == 5);
						scaled[slot[0]] |= track.property == 2;
					}
				}
			}
		}
		return LayerRecording(elements, ListMembers.toBoolArray(<bool>[...painted]), ListMembers.toBoolArray(<bool>[...scaled]), document);
	}

	MermaidDocument withDataMermaidDocumentRefRenderOptionsResourceLimitsCheckpoint(MermaidDocument document, List<RenderOptions?> options, ResourceLimits limits, Checkpoint checkpoint) {
		if (document == null) {
			throw ArgumentError("ArgumentNullException: document");
		}
		Map<String, String>? data = null;
		if (!(((data = (options[0] == null) ? null : options[0]!.data) != null) && (data!.length > 0))) {
			return document;
		}
		List<MermaidDiagnostic>? diagnostics = options[0]!.diagnostics;
		RenderOptions t19023_new = options[0]!.copy();
		t19023_new.data = null;
		options[0] = t19023_new;
		DiagramModuleBase? module = null;
		IDiagramModule t19024_p;
		return ((module = ((t19024_p = this.moduleForMermaidDocument(document)) is DiagramModuleBase) ? (t19024_p as DiagramModuleBase?) : null) != null) ? Mermaid.withDataMermaidDocumentIReadOnlyDictionaryDiagramModuleBaseICollectionResourceLimitsCheckpoint(document, data!, module!, diagnostics, limits, checkpoint) : document;
	}

	static MermaidDocument withDataMermaidDocumentIReadOnlyDictionaryDiagramModuleBaseICollectionResourceLimitsCheckpoint(MermaidDocument document, Map<String, String> data, DiagramModuleBase module, List<MermaidDiagnostic>? diagnostics, ResourceLimits limits, Checkpoint checkpoint) {
		MermaidDocument drawn = module.withData(document, data, limits, checkpoint, (MermaidDiagnostic diagnostic) {
			if (diagnostics != null) {
				diagnostics!.add(diagnostic);
			}
		});
		MermaidValue? block = null;
		if ((!(identical(drawn, document))) && ((block = drawn.frontMatterAnimation) != null)) {
			Uint16List t19026_a = chars(module.sourceOf(drawn) ?? "");
			drawn.animation = Mermaid.readAnimation(t19026_a, 0, t19026_a.length, block!, drawn, module, limits, checkpoint);
		}
		return drawn;
	}

	static MermaidStyles Function(MermaidStyleKey) get createStyles {
		return MermaidStyles.resolve;
	}

	static List<IDiagramLook> get coreLooks {
		return <IDiagramLook>[MermaidJsLook.default_, ...StmLook.all];
	}

	static List<IDiagramModule> get coreModules {
		return Mermaid.buildCoreModules();
	}

	static List<IDiagramModule> buildCoreModules() {
		List<IDiagramModule> modules = <IDiagramModule>[InfoModule.instance, FlowchartModule.v2Instance, FlowchartModule.elkInstance, StateModule.instance, ClassModule.instance, ErModule.instance, RequirementModule.instance, BlockModule.instance, C4Module.instance, SequenceModule.instance, ZenUmlModule.instance, PieModule.instance, XyChartModule.instance, GanttModule.instance, QuadrantModule.instance, FlowchartModule.swimlaneInstance, TreemapModule.instance, SankeyModule.instance, MindmapModule.instance, PacketModule.instance, ArchitectureModule.instance, VennModule.instance, RadarModule.instance, JourneyModule.instance, TimelineModule.instance, KanbanModule.instance, TreeViewModule.instance, UsecaseModule.instance, AgentflowModule.instance, GitModule.instance, IshikawaModule.instance, RailroadModule.railroadInstance, RailroadModule.ebnfInstance, RailroadModule.abnfInstance, RailroadModule.pegInstance, WardleyModule.instance, CynefinModule.instance, EventModelingModule.instance];
		return modules;
	}

	static Mermaid makeDefault() {
		return Mermaid(null, null, null, null, null, null, null, null, null, null);
	}

	MermaidBufferPool get bufferPool {
		return this._bufferPool;
	}

	MermaidDocument parseCharSpanParseOptionsCancellationToken(Uint16List source_a, int source_o, int source_n, ParseOptions? options, CancellationToken cancellationToken) {
		ResourceLimits limits = ((options == null) ? null : options!.limits) ?? this._options.limits;
		return this.parseCharSpanResourceLimitsAnimationOptionsCheckpoint(source_a, source_o, source_n, limits, this._options.animation, Checkpoint.start(limits, cancellationToken));
	}

	MermaidDocument parseCharSpanResourceLimitsAnimationOptionsCheckpoint(Uint16List source_a, int source_o, int source_n, ResourceLimits limits, AnimationOptions animation, Checkpoint checkpoint) {
		List<MermaidDiagnostic> diagnostics = <MermaidDiagnostic>[];
		return this.tryParseCore(source_a, source_o, source_n, limits, animation, diagnostics, checkpoint) ?? (throw MermaidParseException.ofIReadOnlyList(diagnostics));
	}

	bool tryParse(Uint16List source_a, int source_o, int source_n, List<MermaidDocument?> document, List<List<MermaidDiagnostic>?> diagnostics, ParseOptions? options, CancellationToken cancellationToken) {
		List<MermaidDiagnostic> list = <MermaidDiagnostic>[];
		diagnostics[0] = list;
		try {
			ResourceLimits limits = ((options == null) ? null : options!.limits) ?? this._options.limits;
			document[0] = this.tryParseCore(source_a, source_o, source_n, limits, this._options.animation, list, Checkpoint.start(limits, cancellationToken));
		} catch (t19035_e) {
			if (t19035_e is MermaidParseException) {
				MermaidParseException exception = t19035_e;
				listAddRange(list, exception.diagnostics);
				document[0] = null;
			} else {
				rethrow;
			}
		}
		return document[0] != null;
	}

	String renderSvgCharSpanRenderOptionsCancellationToken(Uint16List source_a, int source_o, int source_n, RenderOptions? options, CancellationToken cancellationToken) {
		ResourceLimits limits = ((options == null) ? null : options!.limits) ?? this._options.limits;
		Checkpoint checkpoint = Checkpoint.start(limits, cancellationToken);
		return this.renderSvgMermaidDocumentRenderOptionsResourceLimitsCheckpoint(this.parseCharSpanResourceLimitsAnimationOptionsCheckpoint(source_a, source_o, source_n, limits, ((options == null) ? null : options!.animation) ?? this._options.animation, checkpoint), options, limits, checkpoint);
	}

	String renderSvgMermaidDocumentRenderOptionsCancellationToken(MermaidDocument document, RenderOptions? options, CancellationToken cancellationToken) {
		ResourceLimits limits = ((options == null) ? null : options!.limits) ?? this._options.limits;
		return this.renderSvgMermaidDocumentRenderOptionsResourceLimitsCheckpoint(document, options, limits, Checkpoint.start(limits, cancellationToken));
	}

	String renderSvgMermaidDocumentRenderOptionsResourceLimitsCheckpoint(MermaidDocument document, RenderOptions? options, ResourceLimits limits, Checkpoint checkpoint) {
		List<RenderOptions?> t19036_r = List<RenderOptions?>.filled(1, null);
		t19036_r[0] = options;
		MermaidDocument t19037_v;
		try {
			t19037_v = this.withDataMermaidDocumentRefRenderOptionsResourceLimitsCheckpoint(document, t19036_r, limits, checkpoint);
		} finally {
			options = t19036_r[0];
		}
		document = t19037_v;
		RenderScratch scratch = this._bufferPool.rent();
		this.draw(document, scratch.output, options, limits, checkpoint, scratch, null);
		int t19042_p = scratch.output.writtenSpan;
		Int32List t19039_a = scratch.output._buffer;
		int t19040_o = t19042_p ~/ 67108864;
		int t19041_n = t19042_p % 67108864;
		String svg = Utf8Encoding.uTF8.getStringByteSpan(t19039_a, t19040_o, t19041_n);
		ResourceGuard.outputLength(svg.length, limits);
		this._bufferPool.return_(scratch);
		return svg;
	}

	String write(MermaidDocument document, WriteOptions? options) {
		if (document == null) {
			throw ArgumentError("ArgumentNullException: document");
		}
		IDiagramModule module = this.moduleForMermaidDocument(document);
		StringBuffer builder = StringBuffer();
		PreambleWriter.write(builder, document);
		module.writeDocument(document, builder);
		String newLine = (options ?? WriteOptions.default_).newLine;
		return (newLine == "\n") ? builder.toString() : StringBuilderMembers.replaceStringBuilderStringString(builder, "\n", newLine).toString();
	}

	String? detectType(Uint16List source_a, int source_o, int source_n, int bodyStart, Int32List keyword) {
		String? type = DiagramDetector.detect(source_a, source_o, source_n, bodyStart, keyword);
		if (type != null) {
			return type!;
		}
		List<IDiagramModule?> t19043_a = this._addedModules;
		int t19044_o = 0;
		int t19045_n = this._addedModules.length;
		for (int t19046_i = 0; t19046_i < t19045_n; t19046_i++) {
			IDiagramModule module = t19043_a[t19044_o + t19046_i]!;
			{
				if (module.detect(source_a, source_o + keyword[0], source_n - keyword[0])) {
					return module.diagramType;
				}
			}
		}
		return null;
	}

	MermaidDocument? tryParseCore(Uint16List source_a, int source_o, int source_n, ResourceLimits limits, AnimationOptions animation, List<MermaidDiagnostic> diagnostics, Checkpoint checkpoint) {
		ResourceGuard.startCharSpanResourceLimitsCheckpoint(source_a, source_o, source_n, limits, checkpoint);
		MermaidPreambleDocument preamble = MermaidPreambleDocument();
		Int32List bodyStart = Int32List(1);
		if (!PreambleParser.tryParse(source_a, source_o, source_n, preamble, diagnostics, limits, bodyStart, checkpoint)) {
			return null;
		}
		Int32List keyword = Int32List(1);
		String? type = this.detectType(source_a, source_o, source_n, bodyStart[0], keyword);
		if (type == null) {
			diagnostics.add(Mermaid.error("No diagram type detected matching given configuration for text: ${DiagramDetector.detectedText(source_a, source_o + keyword[0], source_n - keyword[0])}", source_a, source_o, source_n, keyword[0]));
			return null;
		}
		if (type! == "---") {
			diagnostics.add(Mermaid.error("Diagrams beginning with --- are not valid. If you were trying to use a YAML front-matter, please ensure that you've correctly opened and closed the YAML front-matter with un-indented `---` blocks", source_a, source_o, source_n, keyword[0]));
			return null;
		}
		List<IDiagramModule?> module = List<IDiagramModule?>.filled(1, null);
		if (!(dictionaryTryGetValue<String, IDiagramModule>(this._modules, type!, module, null))) {
			diagnostics.add(Mermaid.error("STM does not support the ${type!} diagram yet.", source_a, source_o, source_n, keyword[0]));
			return null;
		}
		checkpoint.check(0, 0);
		MermaidDocument? document = module[0]!.parseDocument(source_a, source_o, source_n, DiagramParseContext.ofStringIntResourceLimitsListCheckpoint(type!, keyword[0], limits, diagnostics, checkpoint));
		if (document == null) {
			if (!diagnostics.any((MermaidDiagnostic d) => d.severity == 0)) {
				diagnostics.add(Mermaid.error("The ${type!} diagram did not parse.", source_a, source_o, source_n, keyword[0]));
			}
			return null;
		}
		document!.title = preamble.title;
		document!.displayMode = preamble.displayMode;
		document!.frontMatterConfig = preamble.frontMatterConfig;
		ListMembers.insertRange<MermaidDirective>(document!.directives, 0, preamble.directives);
		MermaidValue? block = null;
		if ((block = preamble.frontMatterAnimation) != null) {
			document!.frontMatterAnimation = block!;
			document!.animation = Mermaid.readAnimation(source_a, source_o, source_n, block!, document!, module[0]!, limits, checkpoint);
			AnimationProblem? t19050_p = null;
			if ((((animation != null) && (animation.enabled == true)) && (animation.onProblem == 1)) && ((t19050_p = Mermaid.firstError(document!.animation!)) != null)) {
				diagnostics.add(t19050_p!.toDiagnostic());
				return null;
			}
		}
		return document!;
	}

	static DiagramAnimation readAnimation(Uint16List source_a, int source_o, int source_n, MermaidValue block, MermaidDocument document, IDiagramModule module, ResourceLimits limits, Checkpoint checkpoint) {
		AnimationScope scope = Mermaid.scopeOf(module, document);
		DiagramOrder? order = Mermaid.orderOf(module, document, scope, limits);
		(MermaidValue, YamlSpan, YamlSpans)? t19051_p;
		return ((t19051_p = PreambleParser.readAnimation(source_a, source_o, source_n, limits, checkpoint)) != null) ? AnimationReader.read(t19051_p!.$1, t19051_p!.$2, t19051_p!.$3, scope, order, limits, checkpoint) : AnimationReader.read(block, YamlSpan(), null, scope, order, limits, checkpoint);
	}

	static AnimationScope scopeOf(IDiagramModule module, MermaidDocument document) {
		DiagramModuleBase? animated = null;
		AnimationScope scope = (((animated = module is DiagramModuleBase ? module as DiagramModuleBase : null) != null) && (animated!.animated == true)) ? animated!.animationScope(document) : AnimationScope.none(document.diagramType);
		scope.title = document.title;
		return scope;
	}

	static DiagramOrder? orderOf(IDiagramModule module, MermaidDocument document, AnimationScope scope, ResourceLimits? limits) {
		DiagramModuleBase? ordered = null;
		return (((ordered = module is DiagramModuleBase ? module as DiagramModuleBase : null) != null) && (ordered!.animated == true)) ? (DiagramOrder(ordered!, document, scope, limits)) : null;
	}

	String expandAnimation(Uint16List source_a, int source_o, int source_n, ParseOptions? options, CancellationToken cancellationToken) {
		ResourceLimits limits = ((options == null) ? null : options!.limits) ?? this._options.limits;
		Checkpoint checkpoint = Checkpoint.start(limits, cancellationToken);
		MermaidDocument document = this.parseCharSpanResourceLimitsAnimationOptionsCheckpoint(source_a, source_o, source_n, limits, AnimationOptions.default_, checkpoint);
		MermaidValue? block = null;
		if ((block = document.frontMatterAnimation) == null) {
			return String.fromCharCodes(source_a, source_o, source_o + source_n);
		}
		IDiagramModule module = this.moduleForMermaidDocument(document);
		AnimationScope scope = Mermaid.scopeOf(module, document);
		MermaidValue? expanded = null;
		return ((expanded = AnimationReader.expand(block!, scope, Mermaid.orderOf(module, document, scope, limits), limits, checkpoint)) != null) ? PreambleParser.replaceAnimation(source_a, source_o, source_n, expanded!, limits, checkpoint) : (String.fromCharCodes(source_a, source_o, source_o + source_n));
	}

	static AnimationProblem? firstError(DiagramAnimation animation) {
		List<AnimationProblem> t19056_l = animation.problems;
		int t19057_n = t19056_l.length;
		for (int t19058_i = 0; t19058_i < t19057_n; t19058_i++) {
			AnimationProblem problem = t19056_l[t19058_i];
			{
				if (problem.severity == 0) {
					return problem;
				}
			}
		}
		return null;
	}

	static void reportAnimation(MermaidDocument document, AnimationOptions options, List<MermaidDiagnostic>? diagnostics) {
		DiagramAnimation? animation = null;
		if ((!options.enabled) || ((animation = document.animation) == null)) {
			return;
		}
		AnimationProblem? t19060_p = null;
		if ((options.onProblem == 1) && ((t19060_p = Mermaid.firstError(animation!)) != null)) {
			throw MermaidParseException.ofMermaidDiagnostic(t19060_p!.toDiagnostic());
		}
		if (diagnostics == null) {
			return;
		}
		List<AnimationProblem> t19061_l = animation!.problems;
		int t19062_n = t19061_l.length;
		for (int t19063_i = 0; t19063_i < t19062_n; t19063_i++) {
			AnimationProblem problem = t19061_l[t19063_i];
			{
				diagnostics!.add(problem.toDiagnostic());
			}
		}
	}

	void draw(MermaidDocument document, PooledBufferWriter output, RenderOptions? options, ResourceLimits limits, Checkpoint checkpoint, RenderScratch scratch, MermaidAnimatedCapture? capture) {
		if (document == null) {
			throw ArgumentError("ArgumentNullException: document");
		}
		IDiagramModule module = this.moduleForMermaidDocument(document);
		checkpoint.check(0, 0);
		String id = ((options == null) ? null : options!.svgId) ?? "mermaid";
		if (!CssText.isIdentifier(chars(id), 0, id.length)) {
			throw ArgumentError("ArgumentException");
		}
		ResolvedLook look = this.lookForRenderOptions(options);
		AnimationOptions animationOptions = ((options == null) ? null : options!.animation) ?? this._options.animation;
		Mermaid.reportAnimation(document, animationOptions, (options == null) ? null : options!.diagnostics);
		DiagramAnimation? chosen = AnimationEndings.played(document.animation, animationOptions, (options == null) ? null : options!.diagnostics);
		MermaidValue documentConfig = PreambleConfig.resolve(document, document.diagramType);
		StrictStyling? strict = null;
		if ((strict = ((options == null) ? null : options!.strictStyling) ?? this._options.strictStyling) != null) {
			StrictStyler styler = StrictStyler(strict!, (options == null) ? null : options!.diagnostics, true);
			documentConfig = styler.config(documentConfig);
			DiagramModuleBase? strippable = null;
			if ((strippable = module is DiagramModuleBase ? module as DiagramModuleBase : null) != null) {
				document = strippable!.strip(document, styler);
			}
		}
		MermaidStyles styles = this.styles(this.styleKeyStringMermaidValueRenderOptions(document.diagramType, documentConfig, options), options);
		MermaidConfig config = styles.config;
		DiagramRenderContext context = DiagramRenderContext.ofMermaidStylesStringITextMeasurerIIconProviderIReadOnlyListResourceLimitsBoolICollectionCheckpoint(styles, id, this._textMeasurer, this._icons, this._layoutEngines, limits, ((options == null) ? null : options!.allowRemoteImages) ?? this._options.allowRemoteImages, (options == null) ? null : options!.diagnostics, checkpoint);
		context.now = ((options == null) ? null : options!.now) ?? limits.timeProvider.getUtcNow();
		context.scratch = scratch;
		context.look = look.options;
		context.mathRandomSeed = ((options == null) ? null : options!.mathRandomSeed) ?? 0;
		context.state = (options == null) ? null : options!.state;
		context.collapsedGroups = (options == null) ? null : options!.collapsedGroups;
		context.played = (animationOptions.enabled && (((module is DiagramModuleBase) && ((module as DiagramModuleBase).animated == true)) && ((module as DiagramModuleBase).laysOutPlayed == true))) ? (((capture == null) ? null : capture!.source) ?? chosen) : null;
		DiagramLayout layout = module.layoutDocument(document, context);
		checkpoint.check(0, 0);
		SvgOutput svgOutput = ((options == null) ? null : options!.output) ?? this._options.output;
		if ((capture != null) && (!svgOutput.presentationAttributes)) {
			svgOutput = SvgOutput.attributes;
		}
		DiagramModuleBase? animatedModule = null;
		DiagramModuleBase? animated = (((animatedModule = module is DiagramModuleBase ? module as DiagramModuleBase : null) != null) && (animatedModule!.animated == true)) ? animatedModule! : null;
		AnimationTarget target(AnimationElement element) => (element.kind == 5) ? (AnimationTarget()) : animated!.target(layout, context, element);
		if (capture != null) {
			capture!.model = animationOptions.enabled ? Mermaid.played(capture!.source, document, module, layout, limits, capture!.diagnostics) : null;
		}
		DiagramAnimation? played = (capture == null) ? chosen : capture!.model;
		DiagramAnimation? model = (animationOptions.enabled && (animated != null)) ? played : null;
		bool plays = (capture == null) ? ((!svgOutput.presentationAttributes) && (model != null)) : ((capture!.model != null) && (animated != null));
		AnimationStates? states = ((model != null) && AnimationStates.hasStates(model!)) ? AnimationStates.lower(model!, Mermaid.scopeOf(module, document)) : null;
		DiagramAnimation? lowered = (states == null) ? model : states!.lowered;
		if ((lowered != null) && (animated != null)) {
			lowered = animated!.lowerPlayed(document, lowered!, states);
		}
		AnimationMessages? messages = ((plays && (lowered != null)) && AnimationMessages.hasMessages(lowered!)) ? AnimationMessages.lower(lowered!, (AnimationElement t19068_v) => target(t19068_v), ((module is DiagramModuleBase ? module as DiagramModuleBase : null) == null) ? null : (module is DiagramModuleBase ? module as DiagramModuleBase : null)!.sweep(layout, context), ((module is DiagramModuleBase ? module as DiagramModuleBase : null) == null) ? null : (module is DiagramModuleBase ? module as DiagramModuleBase : null)!.board(layout, context), ((module is DiagramModuleBase ? module as DiagramModuleBase : null) == null) ? null : (module is DiagramModuleBase ? module as DiagramModuleBase : null)!.bars(layout)) : null;
		lowered = (messages == null) ? lowered : messages!.lowered;
		(double, double)? t19069_p = null;
		if (((plays && (lowered != null)) && (animated != null)) && ((t19069_p = animated!.followerNudge(layout)) != null)) {
			lowered = AnimationFollowers.lower(lowered!, Mermaid.scopeOf(module, document).followers, t19069_p!);
		}
		LayerRecording? layers = null;
		if (capture != null) {
			capture!.animation = (capture!.model == null) ? null : ((animated == null) ? capture!.model! : lowered);
			capture!.states = (capture!.model == null) ? null : states;
			capture!.messages = messages;
			capture!.fontFamily = svgOutput.fontFamily;
			layers = capture!.recording = Mermaid.record(capture!.animation, scratch.output);
		}
		SvgWriter svg = SvgWriter.ofPooledBufferWriterSvgOutputITextMeasurerSvgScratchBoolLayerRecording(output, svgOutput, this._textMeasurer, scratch, look.options.compactOutput && (capture == null), layers);
		bool writesAnimation = ((svg.writesAnimation && (model != null)) && (model!.steps.length > 0)) && (model!.duration.ticks > 0);
		bool all = (states != null) && (writesAnimation || ((capture != null) && TimeSpan.greaterThan(states!.lowered.duration, TimeSpan.zero)));
		AnimationRoles? roles = ((states != null) || (messages != null)) ? AnimationRoles.fromMermaidValueIDiagramLook(config.themeVariables, look.look) : null;
		SvgViewBox? t19070_p = null;
		AttentionDrawing? attention = (((((states != null) && (roles != null)) && (animated != null)) && ((t19070_p = layout.viewBox) != null)) && AttentionDrawing.draws(states!)) ? (AttentionDrawing(states!, Mermaid.scopeOf(module, document), (AnimationElement element) => animated!.place(layout, element), t19070_p!, roles!, this._textMeasurer, Mermaid.fontFamily(config), all)) : null;
		AnimationStylesheet? animation = (svg.writesAnimation && (lowered != null)) ? AnimationStylesheet.build(lowered!, Mermaid.scopeOf(module, document), (AnimationElement t19071_v) => target(t19071_v), id, animationOptions.autoplay, states, messages, (attention == null) ? null : attention!.view) : null;
		context.animation = animation;
		context.scaled = (((animation != null) || (capture != null)) && (lowered != null)) ? Mermaid.scaledIds(lowered!) : null;
		if ((states != null) && (roles != null)) {
			context.states = StateDrawing(states!, roles!, this._textMeasurer, Mermaid.fontFamily(config), all, animation);
		}
		if (((messages != null) && (roles != null)) && ((animation != null) || (capture != null))) {
			context.messages = MessageDrawing(messages!, roles!, this._textMeasurer, Mermaid.fontFamily(config), animation);
		}
		if (attention != null) {
			attention!.sheet = animation;
		}
		if (capture != null) {
			capture!.attention = attention;
		}
		(double, double, double, double) t19073_t = (attention == null) ? (((states != null) && (states!.hasElementOverlays == true)) ? StateDrawing.margin : (0.0, 0.0, 0.0, 0.0)) : attention!.margin;
		double margin_1 = t19073_t.$1;
		double margin_2 = t19073_t.$2;
		double margin_3 = t19073_t.$3;
		double margin_4 = t19073_t.$4;
		if (((messages != null) && (messages!.below > 0.0)) && ((animation != null) || (capture != null))) {
			double t19075_d = margin_1;
			double t19076_d = margin_2;
			double t19077_d = math.max(margin_3, messages!.below);
			double t19078_d = margin_4;
			margin_1 = t19075_d;
			margin_2 = t19076_d;
			margin_3 = t19077_d;
			margin_4 = t19078_d;
		}
		List<CssRule> own = MermaidStylesheet.own(config, look.classes(layout.classes), layout.elementRules);
		Mermaid.writeStart(svg, document, layout, id, styles, (animation == null) ? own : (<CssRule>[...own, ...animation!.rules]), animation, (margin_1, margin_2, margin_3, margin_4));
		checkpoint.check(0, 0);
		bool view = AnimationStylesheet.startGroup(svg, (animation == null) ? null : animation!.viewClass);
		module.renderDocument(document, layout, svg, context);
		if (attention != null) {
			attention!.write(svg);
		}
		AnimationStylesheet.endGroup(svg, view);
		checkpoint.check(0, 0);
		svg.endElement();
		if (!svg.isComplete) {
			throw StateError("The ${document.diagramType} module left an element open.");
		}
		svg.giveStacks(scratch);
	}

	static void writeStart(SvgWriter svg, MermaidDocument document, DiagramLayout layout, String id, MermaidStyles styles, List<CssRule> own, AnimationStylesheet? animation, (double, double, double, double) margin) {
		String? description = document.accessibilityDescription;
		String? story = null;
		if (((story = (animation == null) ? null : animation!.description(description)) != null) && ((description != null) || (story!.length > 0))) {
			description = story!;
		}
		(double, double, double, double) t19080_t = margin;
		double top = t19080_t.$1;
		double right = t19080_t.$2;
		double bottom = t19080_t.$3;
		double left = t19080_t.$4;
		svg.startElementString("svg");
		svg.writeAttributeStringString("id", id);
		svg.writeAttributeStringDouble("width", (layout.width + left) + right);
		double? t19081_p;
		if ((t19081_p = layout.height) != null) {
			svg.writeAttributeStringDouble("height", (t19081_p! + top) + bottom);
		}
		SvgViewBox? t19082_p;
		if ((t19082_p = layout.viewBox) != null) {
			SvgValueHandler t19083_h = SvgValueHandler.ofIntIntSvgWriter(3, 4, svg);
			t19083_h.appendFormattedDouble(t19082_p!.x - left);
			t19083_h.appendLiteral(" ");
			t19083_h.appendFormattedDouble(t19082_p!.y - top);
			t19083_h.appendLiteral(" ");
			t19083_h.appendFormattedDouble((t19082_p!.width + left) + right);
			t19083_h.appendLiteral(" ");
			t19083_h.appendFormattedDouble((t19082_p!.height + top) + bottom);
			svg.writeAttributeStringSvgValueHandler("viewBox", t19083_h);
		}
		svg.writeAttributeStringString("role", "graphics-document document");
		svg.writeAttributeStringString("aria-roledescription", document.diagramType);
		if (document.accessibilityTitle != null) {
			svg.writeAttributeStringString("aria-labelledby", "chart-title-${id}");
		}
		if (description != null) {
			svg.writeAttributeStringString("aria-describedby", "chart-desc-${id}");
		}
		Mermaid.writeTextElement(svg, "title", "chart-title-${id}", document.accessibilityTitle);
		Mermaid.writeTextElement(svg, "desc", "chart-desc-${id}", description);
		svg.writeStyleMermaidStylesIReadOnlyList(styles, own);
		if (animation != null) {
			svg.startElementString("metadata");
			svg.writeAttributeStringString("class", "stm-animation");
			svg.writeText(chars(animation!.metadata), 0, animation!.metadata.length);
			svg.endElement();
		}
		svg.startElementString("g");
		svg.endElement();
	}

	static String fontFamily(MermaidConfig config) {
		MermaidValue? variables = null;
		MermaidValue? family = null;
		return ((((variables = config.themeVariables) != null) && (variables!.kind == 5)) && (((family = variables!.getItem("fontFamily")) != null) && (family!.kind == 3))) ? family!.string : (config.fontFamily ?? "\"trebuchet ms\", verdana, arial, sans-serif");
	}

	static void writeTextElement(SvgWriter svg, String name, String id, String? text) {
		if (text == null) {
			return;
		}
		svg.startElementString(name);
		svg.writeAttributeStringString("id", id);
		svg.writeText(chars(text!), 0, text!.length);
		svg.endElement();
	}

	MermaidStyles resolveStylesMermaidDocumentRenderOptions(MermaidDocument document, RenderOptions? options) {
		if (document == null) {
			throw ArgumentError("ArgumentNullException: document");
		}
		this.moduleForString(document.diagramType);
		return this.styles(this.styleKeyMermaidDocumentRenderOptions(document, options), options);
	}

	MermaidStyles resolveStylesStringRenderOptions(String diagramType, RenderOptions? options) {
		if (diagramType == null) {
			throw ArgumentError("ArgumentNullException: diagramType");
		}
		this.moduleForString(diagramType);
		return this.styles(this.styleKeyStringMermaidValueRenderOptions(diagramType, PreambleConfig.none, options), options);
	}

	MermaidStyleKey styleKeyMermaidDocumentRenderOptions(MermaidDocument document, RenderOptions? options) {
		MermaidValue documentConfig = PreambleConfig.resolve(document, document.diagramType);
		StrictStyling? strict = null;
		if ((strict = ((options == null) ? null : options!.strictStyling) ?? this._options.strictStyling) != null) {
			documentConfig = (StrictStyler(strict!, null, false)).config(documentConfig);
		}
		return this.styleKeyStringMermaidValueRenderOptions(document.diagramType, documentConfig, options);
	}

	MermaidStyleKey styleKeyStringMermaidValueRenderOptions(String diagramType, MermaidValue documentConfig, RenderOptions? options) {
		ResolvedLook look = this.lookForRenderOptions(options);
		MermaidValue? siteConfig = null;
		ConfigSite site = ((siteConfig = (options == null) ? null : options!.siteConfig) != null) ? look.siteOf(Mermaid.withLockedKeys(siteConfig!, this._options.lockedKeys)) : look.site;
		IDiagramModule? t19090_b = this._modules[diagramType];
		return MermaidStyleKey.ofStringIDiagramStyleRulesConfigSiteMermaidValueBool(diagramType, t19090_b is IDiagramStyleRules ? t19090_b as IDiagramStyleRules : null, site, documentConfig, (look.perCall || (!(identical(site, look.site)))) || (documentConfig.entries.length > 0));
	}

	ResolvedLook lookForRenderOptions(RenderOptions? options) {
		if (options == null) {
			return this._look;
		}
		IDiagramLook? given = null;
		if ((given = options!.diagramLook) != null) {
			if (options!.look != null) {
				throw Mermaid.bothLooks("options");
			}
			return LookKey.same(this._look.look, given!) ? this._look : (this.known(given!) ?? this._passedLooks.getOrAdd(given!));
		}
		String? name = null;
		return ((name = options!.look) != null) ? this.lookForStringString(name!, "options") : this._look;
	}

	ResolvedLook? known(IDiagramLook look) {
		String? name = null;
		if ((name = look.name) == null) {
			return null;
		}
		List<ResolvedLook?> known = List<ResolvedLook?>.filled(1, null);
		if (dictionaryTryGetValue<String, ResolvedLook>(this._looks, name!, known, null)) {
			return LookKey.same(known[0]!.look, look) ? known[0]! : null;
		}
		int index = ColorSchemeLook.builtInIndex(name!);
		return ((index >= 0) && LookKey.same(ColorSchemeLook.builtIn[index], look)) ? this.lookForStringString(name!, "look") : null;
	}

	ResolvedLookCache get passedLooks {
		return this._passedLooks;
	}

	static ArgumentError bothLooks(String parameter) {
		return ArgumentError("ArgumentException: The options set both Look and DiagramLook. Set one of them.");
	}

	ResolvedLook lookForStringString(String? name, String parameter) {
		List<ResolvedLook?> look = List<ResolvedLook?>.filled(1, null);
		if (dictionaryTryGetValue<String, ResolvedLook>(this._looks, name ?? MermaidJsLook.default_.name, look, null)) {
			return look[0]!;
		}
		int index = (name == null) ? (-1) : ColorSchemeLook.builtInIndex(name!);
		if (index < 0) {
			throw ArgumentError("ArgumentException");
		}
		ResolvedLook? scheme = null;
		if ((scheme = this._schemes[index]) != null) {
			return scheme!;
		}
		ResolvedLook made = ResolvedLook(ColorSchemeLook.builtIn[index], this._themes, this._siteConfig, false);
		return (() {
			List<ResolvedLook?> t4_atomic = this._schemes;
			ResolvedLook? t5_atomic = t4_atomic[index];
			if (identical(t5_atomic, null)) {
				t4_atomic[index] = made;
			}
			return t5_atomic;
		})() ?? made;
	}

	MermaidStyles styles(MermaidStyleKey key, RenderOptions? options) {
		MermaidStyles? given = null;
		return (((given = (options == null) ? null : options!.styles) != null) && given!.key.equals(key)) ? given! : this._styleCache.getOrAdd(key, Mermaid.createStyles);
	}

	IDiagramModule moduleForMermaidDocument(MermaidDocument document) {
		return this.moduleForString(document.diagramType);
	}

	IDiagramModule moduleForString(String diagramType) {
		List<IDiagramModule?> module = List<IDiagramModule?>.filled(1, null);
		return (dictionaryTryGetValue<String, IDiagramModule>(this._modules, diagramType, module, null)) ? module[0]! : (throw Exception("NotSupportedException"));
	}

	List<DiagramGroup> groups(String source, RenderOptions? options) {
		if (source == null) {
			throw ArgumentError("ArgumentNullException: source");
		}
		FlowchartDocument? document = null;
		MermaidDocument t19096_p;
		if ((document = ((t19096_p = this.parseCharSpanParseOptionsCancellationToken(chars(source), 0, source.length, null, CancellationToken())) is FlowchartDocument) ? (t19096_p as FlowchartDocument?) : null) == null) {
			return <DiagramGroup>[];
		}
		MermaidValue? given = null;
		MermaidValue? site = ((given = (options == null) ? null : options!.siteConfig) != null) ? Mermaid.withLockedKeys(given!, this._options.lockedKeys) : this._siteConfig;
		MermaidConfig config = MermaidConfig.resolveMermaidValueMermaidDocumentString(site, document!, document!.diagramType);
		return FlowchartCollapse.groups(document!, config.dread.collapse, (options == null) ? null : options!.collapsedGroups);
	}

	static MermaidValue? withLockedKeys(MermaidValue? siteConfig, List<String>? lockedKeys) {
		if (lockedKeys == null) {
			return siteConfig;
		}
		Map<String, MermaidValue> entries = ((siteConfig != null) && (siteConfig!.kind == 5)) ? (Map<String, MermaidValue>.of(siteConfig!.entries)) : (<String, MermaidValue>{});
		List<MermaidValue> secure = <MermaidValue>[];
		List<String> t19099_l = lockedKeys!;
		int t19100_n = t19099_l.length;
		for (int t19101_i = 0; t19101_i < t19100_n; t19101_i++) {
			String key = t19099_l[t19101_i];
			{
				secure.add(MermaidValue.fromString(key));
			}
		}
		entries["secure"] = MermaidValue.fromItems(secure);
		return MermaidValue.fromEntries(entries);
	}

	static Set<String> scaledIds(DiagramAnimation animation) {
		Set<String> ids = <String>{};
		List<AnimationTrack> t19102_l = animation.tracks;
		int t19103_n = t19102_l.length;
		for (int t19104_i = 0; t19104_i < t19103_n; t19104_i++) {
			AnimationTrack track = t19102_l[t19104_i];
			{
				if (track.property == 2) {
					List<AnimationElement> t19105_l = track.elements;
					int t19106_n = t19105_l.length;
					for (int t19107_i = 0; t19107_i < t19106_n; t19107_i++) {
						AnimationElement element = t19105_l[t19107_i];
						{
							ids.add(element.id);
						}
					}
				}
			}
		}
		return ids;
	}

	static MermaidDiagnostic error(String message, Uint16List source_a, int source_o, int source_n, int offset) {
		(int, int) t19108_t = TextPosition.of(source_a, source_o, source_n, offset);
		int line = t19108_t.$1;
		int column = t19108_t.$2;
		return MermaidDiagnostic.ofDiagnosticSeverityStringIntInt(0, message, line, column);
	}
}
