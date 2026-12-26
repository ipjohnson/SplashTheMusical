// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class InfoModule extends DiagramModule<InfoDocument, InfoLayout> {
	static final InfoModule instance = InfoModule();

	@override
	String get diagramType {
		return "info";
	}

	@override
	bool detect(Uint16List text_a, int text_o, int text_n) {
		return CharSpan.startsWithCharSpanCharSpan(text_a, text_o, text_n, chars("info"), 0, 4);
	}

	@override
	InfoDocument? asDocument(MermaidDocument document) {
		return document is InfoDocument ? document as InfoDocument : null;
	}

	@override
	InfoLayout? asLayout(DiagramLayout layout) {
		return layout is InfoLayout ? layout as InfoLayout : null;
	}

	@override
	InfoDocument? parseCharSpanDiagramParseContext(Uint16List source_a, int source_o, int source_n, DiagramParseContext context) {
		if (context == null) {
			throw ArgumentError("ArgumentNullException: context");
		}
		return InfoParser.parse(source_a, source_o, source_n, context);
	}

	@override
	void write(InfoDocument document, StringBuffer output) {
		if (document == null) {
			throw ArgumentError("ArgumentNullException: document");
		}
		if (output == null) {
			throw ArgumentError("ArgumentNullException: output");
		}
		(output..write("info\n" ?? ""));
		if (document.showInfo) {
			(output..write("showInfo\n" ?? ""));
		}
		String? title = null;
		if ((title = document.diagramTitle) != null) {
			(((((output..write(((title!.length > 0) ? "title " : "title") ?? "")))..write(title! ?? "")))..writeCharCode(10));
		}
		PreambleWriter.writeAccessibility(output, document, "");
	}

	@override
	InfoLayout layout(InfoDocument document, DiagramRenderContext context) {
		return InfoLayout("v12.3.0");
	}

	@override
	void render(InfoDocument document, InfoLayout layout, SvgWriter svg, DiagramRenderContext context) {
		if (layout == null) {
			throw ArgumentError("ArgumentNullException: layout");
		}
		if (svg == null) {
			throw ArgumentError("ArgumentNullException: svg");
		}
		svg.startElementString("g");
		svg.startElementString("text");
		svg.writeAttributeStringDouble("x", layout.x);
		svg.writeAttributeStringDouble("y", layout.y);
		svg.writeAttributeStringString("class", "version");
		svg.writeAttributeStringDouble("font-size", layout.fontSize);
		svg.writeAttributeStringString("text-anchor", "middle");
		svg.writeText(chars(layout.text), 0, layout.text.length);
		svg.endElement();
		svg.endElement();
	}
}
