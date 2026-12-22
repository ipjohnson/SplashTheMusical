// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class IshikawaLayout extends DiagramLayout {
	Map<IshikawaNode, String>? _ids = null;
	IshikawaDrawing? drawing = null;
	IshikawaNode? root = null;

	IshikawaLayout(double width, double? height) : super(width, height) {
	}

	String idOf(IshikawaNode node) {
		return dictionaryGet<IshikawaNode, String>(this._ids = this._ids ?? IshikawaAnimation.idsIshikawaNode(this.root!), node);
	}
}
