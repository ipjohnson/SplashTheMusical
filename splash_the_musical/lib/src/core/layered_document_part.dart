// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class LayeredDocumentPart {
	late final String id;
	LayeredDocumentLayer? layer = null;
	late final LayeredDocumentSvgElement root;
	int index = 0;
	final List<(LayeredDocumentSvgElement, List<LayeredDocumentSvgElement>)> units = <(LayeredDocumentSvgElement, List<LayeredDocumentSvgElement>)>[];
	bool painter = false;

	LayeredDocumentPart(String id, LayeredDocumentLayer? layer, LayeredDocumentSvgElement root, int index) {
		this.id = id;
		this.layer = layer;
		this.root = root;
		this.index = index;
	}

	String get fileName {
		return "layer-${this.index.toString()}.svg";
	}
}
