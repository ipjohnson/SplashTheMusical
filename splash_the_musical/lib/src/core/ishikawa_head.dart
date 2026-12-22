// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class IshikawaHead {
	double y = 0.0;
	double width = 0.0;
	double height = 0.0;
	late IshikawaText label;
	double labelDx = 0.0;
	double labelDy = 0.0;
	late IshikawaBox box;
	late IshikawaNode node;

	IshikawaHead(double Y, double Width, double Height, IshikawaText Label, double LabelDx, double LabelDy, IshikawaBox Box) {
		this.y = Y;
		this.width = Width;
		this.height = Height;
		this.label = Label;
		this.labelDx = LabelDx;
		this.labelDy = LabelDy;
		this.box = Box;
	}

	IshikawaHead._copy(IshikawaHead other) {
		this.y = other.y;
		this.width = other.width;
		this.height = other.height;
		this.label = other.label;
		this.labelDx = other.labelDx;
		this.labelDy = other.labelDy;
		this.box = other.box;
		this.node = other.node;
	}

	IshikawaHead copy() {
		return IshikawaHead._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is IshikawaHead && (this.y == other.y || (this.y.isNaN && other.y.isNaN)) && (this.width == other.width || (this.width.isNaN && other.width.isNaN)) && (this.height == other.height || (this.height.isNaN && other.height.isNaN)) && this.label == other.label && (this.labelDx == other.labelDx || (this.labelDx.isNaN && other.labelDx.isNaN)) && (this.labelDy == other.labelDy || (this.labelDy.isNaN && other.labelDy.isNaN)) && this.box == other.box && this.node == other.node;
	}

	@override
	int get hashCode => Object.hash(this.y, this.width, this.height, this.label, this.labelDx, this.labelDy, this.box, this.node);
}
