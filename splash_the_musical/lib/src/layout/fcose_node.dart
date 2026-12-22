// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class FcoseNode {
	late String id;
	String? parent = null;
	double outerWidth = 0.0;
	double x = 0.0;
	double y = 0.0;
	double? outerHeight = null;
	double padding = 0.0;

	FcoseNode(String Id, String? Parent, double OuterWidth, double X, double Y, double? OuterHeight, double Padding) {
		this.id = Id;
		this.parent = Parent;
		this.outerWidth = OuterWidth;
		this.x = X;
		this.y = Y;
		this.outerHeight = OuterHeight;
		this.padding = Padding;
	}

	FcoseNode._copy(FcoseNode other) {
		this.id = other.id;
		this.parent = other.parent;
		this.outerWidth = other.outerWidth;
		this.x = other.x;
		this.y = other.y;
		this.outerHeight = other.outerHeight;
		this.padding = other.padding;
	}

	FcoseNode copy() {
		return FcoseNode._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is FcoseNode && this.id == other.id && this.parent == other.parent && (this.outerWidth == other.outerWidth || (this.outerWidth.isNaN && other.outerWidth.isNaN)) && (this.x == other.x || (this.x.isNaN && other.x.isNaN)) && (this.y == other.y || (this.y.isNaN && other.y.isNaN)) && (this.outerHeight == other.outerHeight || ((this.outerHeight?.isNaN ?? false) && (other.outerHeight?.isNaN ?? false))) && (this.padding == other.padding || (this.padding.isNaN && other.padding.isNaN));
	}

	@override
	int get hashCode => Object.hash(this.id, this.parent, this.outerWidth, this.x, this.y, this.outerHeight, this.padding);

	double get height {
		return this.outerHeight ?? this.outerWidth;
	}
}
