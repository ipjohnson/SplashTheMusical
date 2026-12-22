// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class TreeViewBuilder {
	final TreeViewDocument _document = TreeViewDocument();
	final Stack<List<TreeViewNode>> _path = Stack<List<TreeViewNode>>();

	TreeViewBuilder() {
		this._path.push(this._document.nodes);
	}

	TreeViewBuilder directory(String name, String? description, String? icon, String? cssClass) {
		TreeViewNode node = this.node(name, 1, description, icon, cssClass);
		this._path.push(node.children);
		return this;
	}

	TreeViewBuilder file(String name, String? description, String? icon, String? cssClass) {
		this.node(name, 0, description, icon, cssClass);
		return this;
	}

	TreeViewBuilder up() {
		if (this._path.count == 1) {
			throw StateError("The top of the tree has no parent.");
		}
		this._path.pop();
		return this;
	}

	TreeViewBuilder title(String title) {
		this._document.diagramTitle = title;
		return this;
	}

	TreeViewDocument build() {
		return this._document;
	}

	TreeViewNode node(String name, int nodeType, String? description, String? icon, String? cssClass) {
		if (name == null) {
			throw ArgumentError("ArgumentNullException: name");
		}
		TreeViewNode node = TreeViewNode(name, nodeType);
		node.description = description;
		node.icon = icon;
		node.cssClass = cssClass;
		this._path.peek().add(node);
		return node;
	}
}
