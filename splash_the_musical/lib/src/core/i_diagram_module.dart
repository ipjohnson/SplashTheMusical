// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract interface class IDiagramModule {

	String get diagramType;

	bool detect(Uint16List text_a, int text_o, int text_n);

	MermaidDocument? parseDocument(Uint16List source_a, int source_o, int source_n, DiagramParseContext context);

	void writeDocument(MermaidDocument document, StringBuffer output);

	DiagramLayout layoutDocument(MermaidDocument document, DiagramRenderContext context);

	void renderDocument(MermaidDocument document, DiagramLayout layout, SvgWriter svg, DiagramRenderContext context);
}
