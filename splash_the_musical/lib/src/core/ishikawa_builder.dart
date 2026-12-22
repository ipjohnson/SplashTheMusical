// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class IshikawaBuilder {
	late final IshikawaDocument _document;
	final Stack<IshikawaNode> _path = Stack<IshikawaNode>();

	IshikawaBuilder(String effect) {
		if (effect == null) {
			throw ArgumentError("ArgumentNullException: effect");
		}
		IshikawaNode root = IshikawaNode(effect);
		IshikawaDocument t12524_new = IshikawaDocument();
		t12524_new.root = root;
		this._document = t12524_new;
		this._path.push(root);
	}

	IshikawaBuilder cause(String text) {
		this._path.push(this.add(text));
		return this;
	}

	IshikawaBuilder leaf(String text) {
		this.add(text);
		return this;
	}

	IshikawaBuilder up() {
		if (this._path.count == 1) {
			throw StateError("The effect has no parent.");
		}
		this._path.pop();
		return this;
	}

	IshikawaDocument build() {
		return this._document;
	}

	IshikawaNode add(String text) {
		if (text == null) {
			throw ArgumentError("ArgumentNullException: text");
		}
		IshikawaNode node = IshikawaNode(text);
		this._path.peek().children.add(node);
		return node;
	}
}
