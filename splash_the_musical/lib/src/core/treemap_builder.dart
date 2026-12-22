// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class TreemapBuilder {
	late final TreemapDocument _document;
	late final List<TreemapNode> _nodes;

	TreemapBuilder.ofString(String? title) {
		TreemapDocument t16276_new = TreemapDocument();
		t16276_new.diagramTitle = title;
		this._document = t16276_new;
		this._nodes = this._document.nodes;
	}

	TreemapBuilder.ofTreemapDocumentList(TreemapDocument document, List<TreemapNode> nodes) {
		this._document = document;
		this._nodes = nodes;
	}

	TreemapBuilder section(String name, void Function(TreemapBuilder)? children, String? className) {
		if (name == null) {
			throw ArgumentError("ArgumentNullException: name");
		}
		TreemapNode section = TreemapNode(name, null);
		section.className = className;
		this._nodes.add(section);
		if (children != null) {
			children!(TreemapBuilder.ofTreemapDocumentList(this._document, section.children));
		}
		return this;
	}

	TreemapBuilder leaf(String name, double value, String? className) {
		if (name == null) {
			throw ArgumentError("ArgumentNullException: name");
		}
		TreemapNode t16277_new = TreemapNode(name, value);
		t16277_new.className = className;
		this._nodes.add(t16277_new);
		return this;
	}

	TreemapBuilder classDef(String name, String styles) {
		if (name == null) {
			throw ArgumentError("ArgumentNullException: name");
		}
		if (styles == null) {
			throw ArgumentError("ArgumentNullException: styles");
		}
		this._document.classDefs.add(TreemapClassDef(name, styles));
		return this;
	}

	TreemapDocument build() {
		return this._document;
	}
}
