// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class MockupModule extends DiagramModule<MockupDocument, MockupLayout> {
	static final MockupModule instance = MockupModule(MockupFiles.own);
	late final MockupFiles files;

	MockupModule(MockupFiles files) {
		this.files = files;
	}

	@override
	String get diagramType {
		return "mockup";
	}

	@override
	bool get animated {
		return true;
	}

	@override
	AnimationScope animationScope(MermaidDocument document) {
		return MockupAnimation.scope(document as MockupDocument);
	}

	@override
	AnimationOrder naturalOrder(MermaidDocument document, AnimationScope scope, String? from) {
		return MockupAnimation.order(scope, from);
	}

	@override
	String auto(MermaidDocument document, AnimationScope scope) {
		MockupDocument? mockup = null;
		return (((mockup = document is MockupDocument ? document as MockupDocument : null) != null) && MockupWalk.types(mockup!)) ? "walk" : "tour";
	}

	@override
	ScreenWalk? walk(MermaidDocument document, AnimationScope scope, ResourceLimits limits) {
		return MockupWalk.of(document as MockupDocument, scope, limits);
	}

	@override
	AnimationTarget target(DiagramLayout layout, DiagramRenderContext context, AnimationElement element) {
		return AnimationTarget();
	}

	@override
	AttentionPlace? place(DiagramLayout layout, AnimationElement element) {
		return MockupAnimation.place(layout as MockupLayout, element);
	}

	@override
	bool get laysOutPlayed {
		return true;
	}

	@override
	List<String>? states(MermaidDocument document) {
		MockupDocument? mockup = null;
		List<MockupState> t20015_p;
		return (((mockup = document is MockupDocument ? document as MockupDocument : null) != null) && (((t20015_p = mockup!.states) != null) && (t20015_p.length > 0))) ? mockup!.states.map((MockupState state) => state.name).toList() : null;
	}

	@override
	bool layersDrawMore(MermaidDocument document, DiagramAnimation animation) {
		MockupDocument? mockup = null;
		List<MockupState> t20017_p;
		return (((mockup = document is MockupDocument ? document as MockupDocument : null) != null) && (((t20017_p = mockup!.states) != null) && (t20017_p.length > 1))) && (ScreenStateLowering.shown(animation, MockupAnimation.scope(mockup!)).$1.length > 1);
	}

	@override
	DiagramAnimation lowerPlayed(MermaidDocument document, DiagramAnimation lowered, AnimationStates? states) {
		MockupDocument? mockup = null;
		List<MockupState> t20019_p;
		return (((mockup = document is MockupDocument ? document as MockupDocument : null) != null) && (((t20019_p = mockup!.states) != null) && (t20019_p.length > 1))) ? ScreenStateLowering.lower(lowered, MockupAnimation.scope(mockup!), (states == null) ? null : states!.overlays) : lowered;
	}

	@override
	MermaidDocument withData(MermaidDocument document, Map<String, String> data, ResourceLimits limits, Checkpoint checkpoint, void Function(MermaidDiagnostic) report) {
		if (data == null) {
			throw ArgumentError("ArgumentNullException: data");
		}
		MockupDocument? mockup = null;
		if ((mockup = document is MockupDocument ? document as MockupDocument : null) == null) {
			return document;
		}
		List<String> names = <String>[];
		for (final MapEntry(key: name) in data.entries) {
			{
				names.add(name);
			}
		}
		names.sort((String t20022_a, String t20023_b) => StringCompareOrdinal.compareOrdinalStringString(t20022_a, t20023_b));
		List<MermaidDiagnostic> diagnostics = <MermaidDiagnostic>[];
		MockupParseContext context = MockupParseContext(0, limits, checkpoint, diagnostics);
		List<MockupDataSet>? sets = null;
		List<String> t20024_l = names;
		int t20025_n = t20024_l.length;
		for (int t20026_i = 0; t20026_i < t20025_n; t20026_i++) {
			String name = t20024_l[t20026_i];
			{
				int index = mockup!.data.indexWhere((MockupDataSet set) => set.name == name);
				if (index < 0) {
					List<String?> defined = List<String?>.of(<String?>[...mockup!.data.map((MockupDataSet set) => set.name).toList()], growable: false);
					report(MockupProblems.warning("UnknownSet", (defined.length == 0) ? "The host gives the set '${name}', and the source has no 'data', so the set draws nothing." : "The host gives the set '${name}', and the source has no set of that name, so it draws nothing. The sets are ${MockupProblems.list(defined, 0, defined.length, "and")}.", 0, 0, 0, null));
					continue;
				}
				MockupDataSet? given = null;
				if ((given = MockupParser.readGiven(name, (dictionaryGet<String, String>(data, name)) ?? "", context)) != null) {
					sets = sets ?? (<MockupDataSet>[...mockup!.data]);
					sets![index] = given!;
				}
			}
		}
		if (diagnostics.length > 0) {
			throw MermaidParseException.ofIReadOnlyList(diagnostics);
		}
		return (sets == null) ? document : (MockupParser.redraw(mockup!, sets!, context) ?? (throw MermaidParseException.ofIReadOnlyList(diagnostics)));
	}

	@override
	String? sourceOf(MermaidDocument document) {
		return ((document is MockupDocument ? document as MockupDocument : null) == null) ? null : (document is MockupDocument ? document as MockupDocument : null)!.source;
	}

	@override
	bool detect(Uint16List text_a, int text_o, int text_n) {
		return MockupDocument.startsWithType(text_a, text_o, text_n);
	}

	@override
	MockupDocument? asDocument(MermaidDocument document) {
		return document is MockupDocument ? document as MockupDocument : null;
	}

	@override
	MockupLayout? asLayout(DiagramLayout layout) {
		return layout is MockupLayout ? layout as MockupLayout : null;
	}

	@override
	MockupDocument? parseCharSpanDiagramParseContext(Uint16List source_a, int source_o, int source_n, DiagramParseContext context) {
		return this.parseCharSpanDiagramParseContextMockupFiles(source_a, source_o, source_n, context, this.files);
	}

	MockupDocument? parseCharSpanDiagramParseContextMockupFiles(Uint16List source_a, int source_o, int source_n, DiagramParseContext context, MockupFiles files) {
		if (context == null) {
			throw ArgumentError("ArgumentNullException: context");
		}
		MockupParseContext t20028_new = MockupParseContext(context.bodyStart, context.limits, context.checkpoint, context.diagnosticList);
		t20028_new.files = files;
		return MockupParser.parse(source_a, source_o, source_n, t20028_new);
	}

	@override
	void write(MockupDocument document, StringBuffer output) {
		if (document == null) {
			throw ArgumentError("ArgumentNullException: document");
		}
		if (output == null) {
			throw ArgumentError("ArgumentNullException: output");
		}
		MockupWriter.write(document, output);
	}

	@override
	MockupLayout layout(MockupDocument document, DiagramRenderContext context) {
		if (document == null) {
			throw ArgumentError("ArgumentNullException: document");
		}
		if (context == null) {
			throw ArgumentError("ArgumentNullException: context");
		}
		DiagramAnimation? played = context.played;
		Set<String>? shown = null;
		String? final_ = null;
		if (((played != null) && (context.state == null)) && (document.states.length > 0)) {
			(List<ScreenState>, ScreenState?) t20029_t = ScreenStateLowering.shown(played!, MockupAnimation.scope(document));
			List<ScreenState>? states = t20029_t.$1;
			ScreenState? last = t20029_t.$2;
			Set<String> names = <String>{};
			List<ScreenState> t20030_l = states!;
			int t20031_n = t20030_l.length;
			for (int t20032_i = 0; t20032_i < t20031_n; t20032_i++) {
				ScreenState state = t20030_l[t20032_i];
				{
					names.add(state.name);
				}
			}
			Set<String> t20033_d = names;
			String? t20034_d = (last == null) ? null : last!.name;
			shown = t20033_d;
			final_ = t20034_d;
		}
		List<MermaidDiagnostic> t20035_l = document.shadowed;
		int t20036_n = t20035_l.length;
		for (int t20037_i = 0; t20037_i < t20036_n; t20037_i++) {
			MermaidDiagnostic warning = t20035_l[t20037_i];
			{
				context.report(warning);
			}
		}
		MockupLayout layout = MockupLayoutStep.run(document, MockupModule.renderContext(context, false, null, shown, final_, false));
		if (played != null) {
			MockupAnimation.reportHidden(layout, played!, context.report);
		}
		return layout;
	}

	@override
	void render(MockupDocument document, MockupLayout layout, SvgWriter svg, DiagramRenderContext context) {
		if (layout == null) {
			throw ArgumentError("ArgumentNullException: layout");
		}
		if (svg == null) {
			throw ArgumentError("ArgumentNullException: svg");
		}
		if (context == null) {
			throw ArgumentError("ArgumentNullException: context");
		}
		bool finalOnly = (context.animation == null) && (!svg.recordsLayers);
		MockupMarks? marks = (((context.animation != null) || (context.states != null)) || svg.recordsLayers) ? (MockupMarks(svg, context.animation, context.states, context.played, !finalOnly)) : null;
		MockupRenderer.draw(layout, svg, MockupModule.renderContext(context, true, marks, null, null, finalOnly));
	}

	static MockupRenderContext renderContext(DiagramRenderContext context, bool sketch, IMockupMarks? marks, Set<String>? shown, String? final_, bool finalOnly) {
		MockupRenderContext t20038_new = MockupRenderContext(context.checkpoint, context.textMeasurer, context.svgId, context.state, context.config.themeVariables);
		t20038_new.icons = context.icons;
		t20038_new.limits = context.limits;
		t20038_new.report = context.report;
		t20038_new.lookVariables = sketch ? null : MockupLook.variables(context);
		t20038_new.sketch = sketch ? MockupSketch.for_(context) : null;
		t20038_new.marks = marks;
		t20038_new.shown = shown;
		t20038_new.final_ = final_;
		t20038_new.finalOnly = finalOnly;
		return t20038_new;
	}
}
