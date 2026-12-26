// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract base class DiagramModule<TDocument extends MermaidDocument, TLayout extends DiagramLayout> extends DiagramModuleBase {

	TDocument? parseCharSpanDiagramParseContext(Uint16List source_a, int source_o, int source_n, DiagramParseContext context);

	void write(TDocument document, StringBuffer output);

	TLayout layout(TDocument document, DiagramRenderContext context);

	void render(TDocument document, TLayout layout, SvgWriter svg, DiagramRenderContext context);

	TDocument? asDocument(MermaidDocument document);

	TLayout? asLayout(DiagramLayout layout);

	@override
	MermaidDocument? parseDocument(Uint16List source_a, int source_o, int source_n, DiagramParseContext context) {
		return this.parseCharSpanDiagramParseContext(source_a, source_o, source_n, context);
	}

	@override
	void writeDocument(MermaidDocument document, StringBuffer output) {
		this.write(this.cast(document), output);
	}

	@override
	DiagramLayout layoutDocument(MermaidDocument document, DiagramRenderContext context) {
		return this.layout(this.cast(document), context);
	}

	@override
	void renderDocument(MermaidDocument document, DiagramLayout layout, SvgWriter svg, DiagramRenderContext context) {
		this.render(this.cast(document), this.asLayout(layout) ?? (throw ArgumentError("ArgumentException")), svg, context);
	}

	TDocument cast(MermaidDocument document) {
		return this.asDocument(document) ?? (throw ArgumentError("ArgumentException"));
	}
}
