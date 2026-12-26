// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class DataModule extends DiagramModule<DataDocument, DataLayout> {
	static const String Type = "data";
	static final DataModule instance = DataModule();

	@override
	String get diagramType {
		return "data";
	}

	@override
	bool detect(Uint16List text_a, int text_o, int text_n) {
		return ((CharSpan.startsWithCharSpanCharSpan(text_a, text_o, text_n, chars("json"), 0, 4) || CharSpan.startsWithCharSpanCharSpan(text_a, text_o, text_n, chars("yaml"), 0, 4)) || CharSpan.startsWithCharSpanCharSpan(text_a, text_o, text_n, chars("toml"), 0, 4)) && ((text_n == 4) || CharIsWhiteSpace.isWhiteSpace(text_a[text_o + 4]));
	}

	@override
	DataDocument? asDocument(MermaidDocument document) {
		return document is DataDocument ? document as DataDocument : null;
	}

	@override
	DataLayout? asLayout(DiagramLayout layout) {
		return layout is DataLayout ? layout as DataLayout : null;
	}

	@override
	DataDocument? parseCharSpanDiagramParseContext(Uint16List source_a, int source_o, int source_n, DiagramParseContext context) {
		if (context == null) {
			throw ArgumentError("ArgumentNullException: context");
		}
		return DataReader.read(source_a, source_o, source_n, context);
	}

	@override
	void write(DataDocument document, StringBuffer output) {
		if (document == null) {
			throw ArgumentError("ArgumentNullException: document");
		}
		if (output == null) {
			throw ArgumentError("ArgumentNullException: output");
		}
		((((output..write(DataDocument.keyword(document.format) ?? "")))..writeCharCode(10))..write(document.text ?? ""));
		if ((document.text.length > 0) && (document.text.codeUnitAt(document.text.length - 1) != 10)) {
			(output..writeCharCode(10));
		}
	}

	@override
	DataLayout layout(DataDocument document, DiagramRenderContext context) {
		if (document == null) {
			throw ArgumentError("ArgumentNullException: document");
		}
		if (context == null) {
			throw ArgumentError("ArgumentNullException: context");
		}
		List<MermaidDiagnostic> warnings = <MermaidDiagnostic>[];
		LevelView view = DataModule.resolveDataDocumentMermaidConfigLevelChoiceResourceLimitsCheckpointICollection(document, context.config, context.level, context.limits, context.checkpoint, warnings);
		List<MermaidDiagnostic> t8595_l = warnings;
		int t8596_n = t8595_l.length;
		for (int t8597_i = 0; t8597_i < t8596_n; t8597_i++) {
			MermaidDiagnostic warning = t8595_l[t8597_i];
			{
				context.report(warning);
			}
		}
		return DataLayout(view);
	}

	@override
	LevelView view(MermaidDocument document, MermaidConfig config, LevelChoice? choice, List<MermaidDiagnostic>? diagnostics) {
		if (document == null) {
			throw ArgumentError("ArgumentNullException: document");
		}
		if (config == null) {
			throw ArgumentError("ArgumentNullException: config");
		}
		DataDocument data = this.asDocument(document) ?? (throw ArgumentError("ArgumentException: The data module draws a data document."));
		return DataModule.resolveDataDocumentMermaidConfigLevelChoiceResourceLimitsCheckpointICollection(data, config, choice, ResourceLimits.default_, Checkpoint(), diagnostics);
	}

	@override
	void render(DataDocument document, DataLayout layout, SvgWriter svg, DiagramRenderContext context) {
		if (layout == null) {
			throw ArgumentError("ArgumentNullException: layout");
		}
		if (svg == null) {
			throw ArgumentError("ArgumentNullException: svg");
		}
		if (context == null) {
			throw ArgumentError("ArgumentNullException: context");
		}
		LevelView view = layout.view;
		LevelRenderer.render(svg, view.trail, view.frame, LevelStyle.fromDiagramRenderContext(context), context.textMeasurer, context.svgId, view.page, view.filter);
	}

	static LevelView resolveDataDocumentMermaidConfigLevelChoiceResourceLimitsCheckpointICollection(DataDocument document, MermaidConfig config, LevelChoice? choice, ResourceLimits limits, Checkpoint checkpoint, List<MermaidDiagnostic>? diagnostics) {
		DataTree data = document.tree ?? DataModule.read(document, limits, checkpoint);
		LevelConfig block = config.data;
		LevelFrame frame = LevelBlock.frameOf(block, "data", diagnostics);
		return LevelView.resolve(DataLevels.tree(data, document.format), frame, choice, block.focus, diagnostics);
	}

	static DataTree read(DataDocument document, ResourceLimits limits, Checkpoint checkpoint) {
		List<MermaidDiagnostic> diagnostics = <MermaidDiagnostic>[];
		return DataReader.readTree(document.format, chars(document.text), 0, document.text.length, 1, limits, checkpoint, diagnostics) ?? (throw MermaidParseException.ofIReadOnlyList(diagnostics));
	}
}
