// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class OpenApiModule extends DiagramModule<OpenApiDocument, OpenApiLayout> {
	static final OpenApiModule instance = OpenApiModule();

	@override
	String get diagramType {
		return "openapi";
	}

	@override
	bool detect(Uint16List text_a, int text_o, int text_n) {
		return OpenApiDetector.isSpec(text_a, text_o, text_n, false);
	}

	@override
	bool get animated {
		return true;
	}

	@override
	AnimationScope animationScope(MermaidDocument document) {
		return AnimationScope.drilled("openapi", LevelDrill(OpenApiLevels.build(document as OpenApiDocument)));
	}

	@override
	String auto(MermaidDocument document, AnimationScope scope) {
		return "tour";
	}

	@override
	bool get laysOutPlayed {
		return true;
	}

	@override
	bool layersDrawMore(MermaidDocument document, DiagramAnimation animation) {
		OpenApiDocument? spec = null;
		return ((spec = document is OpenApiDocument ? document as OpenApiDocument : null) != null) && ((LevelDrill(OpenApiLevels.build(spec!))).shown(animation).$1.length > 1);
	}

	@override
	OpenApiDocument? asDocument(MermaidDocument document) {
		return document is OpenApiDocument ? document as OpenApiDocument : null;
	}

	@override
	OpenApiLayout? asLayout(DiagramLayout layout) {
		return layout is OpenApiLayout ? layout as OpenApiLayout : null;
	}

	@override
	OpenApiDocument? parseCharSpanDiagramParseContext(Uint16List source_a, int source_o, int source_n, DiagramParseContext context) {
		return OpenApiReader.read(source_a, source_o, source_n, context);
	}

	@override
	void write(OpenApiDocument document, StringBuffer output) {
		if (document == null) {
			throw ArgumentError("ArgumentNullException: document");
		}
		if (output == null) {
			throw ArgumentError("ArgumentNullException: output");
		}
		bool t13239_b = OpenApiDetector.startsWithMarker(chars(document.spec), 0, document.spec.length);
		if (t13239_b) {
			Uint16List t13238_a = chars(output.toString());
			t13239_b = !OpenApiDetector.hasFrontMatter(t13238_a, 0, t13238_a.length);
		}
		if (t13239_b) {
			StringBuilderMembers.insertStringBuilderIntString(output, 0, "---\n{}\n---\n");
		}
		(output..write(document.spec ?? ""));
	}

	@override
	OpenApiLayout layout(OpenApiDocument document, DiagramRenderContext context) {
		if (document == null) {
			throw ArgumentError("ArgumentNullException: document");
		}
		if (context == null) {
			throw ArgumentError("ArgumentNullException: context");
		}
		List<MermaidDiagnostic> warnings = <MermaidDiagnostic>[];
		LevelView view = OpenApiModule.resolveOpenApiDocumentMermaidConfigLevelChoiceICollection(document, context.config, context.level, warnings);
		List<MermaidDiagnostic> t13240_l = warnings;
		int t13241_n = t13240_l.length;
		for (int t13242_i = 0; t13242_i < t13241_n; t13242_i++) {
			MermaidDiagnostic warning = t13240_l[t13242_i];
			{
				context.report(warning);
			}
		}
		SvgViewBox viewBox = SvgViewBox.ofDoubleDoubleDoubleDouble(0.0, 0.0, view.frame.width, view.frame.height);
		DiagramAnimation? played = null;
		if (((played = context.played) != null) && (context.focus == null)) {
			(List<LevelTrail>, int) t13244_t = (LevelDrill(OpenApiLevels.build(document))).shown(played!);
			List<LevelTrail>? shown = t13244_t.$1;
			int final_ = t13244_t.$2;
			if (shown!.length > 1) {
				LevelTrail ended = shown![final_];
				OpenApiLayout t13245_new = OpenApiLayout(LevelView(ended, view.frame, 0, ended.level.defaultFilter));
				t13245_new.viewBox = viewBox;
				t13245_new.played = shown!;
				t13245_new.final_ = final_;
				return t13245_new;
			}
		}
		OpenApiLayout t13246_new = OpenApiLayout(view);
		t13246_new.viewBox = viewBox;
		return t13246_new;
	}

	@override
	LevelView view(MermaidDocument document, MermaidConfig config, LevelChoice? choice, List<MermaidDiagnostic>? diagnostics) {
		if (document == null) {
			throw ArgumentError("ArgumentNullException: document");
		}
		if (config == null) {
			throw ArgumentError("ArgumentNullException: config");
		}
		return OpenApiModule.resolveOpenApiDocumentMermaidConfigLevelChoiceICollection(this.asDocument(document) ?? (throw ArgumentError("ArgumentException: The openapi module draws an openapi document.")), config, choice, diagnostics);
	}

	static LevelView resolveOpenApiDocumentMermaidConfigLevelChoiceICollection(OpenApiDocument spec, MermaidConfig config, LevelChoice? choice, List<MermaidDiagnostic>? diagnostics) {
		LevelConfig block = config.openApi;
		LevelFrame frame = LevelBlock.frameOf(block, "openapi", diagnostics);
		return LevelView.resolve(OpenApiLevels.build(spec), frame, choice, block.focus, diagnostics);
	}

	@override
	void render(OpenApiDocument document, OpenApiLayout layout, SvgWriter svg, DiagramRenderContext context) {
		if (layout == null) {
			throw ArgumentError("ArgumentNullException: layout");
		}
		if (svg == null) {
			throw ArgumentError("ArgumentNullException: svg");
		}
		if (context == null) {
			throw ArgumentError("ArgumentNullException: context");
		}
		LevelStyle style = LevelStyle.fromDiagramRenderContext(context);
		LevelView view = layout.view;
		List<LevelTrail>? played = null;
		if ((played = layout.played) == null) {
			LevelRenderer.render(svg, view.trail, view.frame, style, context.textMeasurer, context.svgId, view.page, view.filter);
			return;
		}
		bool finalOnly = (context.animation == null) && (!svg.recordsLayers);
		for (int i = 0; i < played!.length; i++) {
			if (finalOnly && (i != layout.final_)) {
				continue;
			}
			String id = LevelDrill.idOf(played![i]);
			svg.beginLayer(id);
			bool grouped = AnimationStylesheet.startGroup(svg, (context.animation == null) ? null : context.animation!.classOf(id, 0));
			LevelRenderer.render(svg, played![i], view.frame, style, context.textMeasurer, (i == layout.final_) ? context.svgId : "${context.svgId}-level-${i}", 0, null);
			AnimationStylesheet.endGroup(svg, grouped);
			svg.endLayer();
		}
	}
}
