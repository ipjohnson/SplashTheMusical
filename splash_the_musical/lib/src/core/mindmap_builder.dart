// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class MindmapBuilder {
	final MindmapDocument _document = MindmapDocument();
	final Stack<MindmapNode> _path = Stack<MindmapNode>();

	MindmapBuilder(String root, int shape, String? icon) {
		MindmapNode node = MindmapNode(root, shape, null);
		node.icon = icon;
		this._document.root = node;
		this._path.push(node);
	}

	MindmapBuilder child(String label, int shape, String? icon) {
		MindmapNode node = MindmapNode(label, shape, null);
		node.icon = icon;
		this._path.peek().children.add(node);
		this._path.push(node);
		return this;
	}

	MindmapBuilder up() {
		if (this._path.count == 1) {
			throw StateError("The root has no parent.");
		}
		this._path.pop();
		return this;
	}

	MindmapDocument build() {
		return this._document;
	}
}
