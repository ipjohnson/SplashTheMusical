// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class ErBoxColumns {
	double x = 0.0;
	double y = 0.0;
	double w = 0.0;
	double h = 0.0;
	double nameHeight = 0.0;
	double maxType = 0.0;
	double maxName = 0.0;
	double maxKeys = 0.0;
	bool keysPresent = false;
	bool commentPresent = false;

	ErBoxColumns(double X, double Y, double W, double H, double NameHeight, double MaxType, double MaxName, double MaxKeys, bool KeysPresent, bool CommentPresent) {
		this.x = X;
		this.y = Y;
		this.w = W;
		this.h = H;
		this.nameHeight = NameHeight;
		this.maxType = MaxType;
		this.maxName = MaxName;
		this.maxKeys = MaxKeys;
		this.keysPresent = KeysPresent;
		this.commentPresent = CommentPresent;
	}

	ErBoxColumns._copy(ErBoxColumns other) {
		this.x = other.x;
		this.y = other.y;
		this.w = other.w;
		this.h = other.h;
		this.nameHeight = other.nameHeight;
		this.maxType = other.maxType;
		this.maxName = other.maxName;
		this.maxKeys = other.maxKeys;
		this.keysPresent = other.keysPresent;
		this.commentPresent = other.commentPresent;
	}

	ErBoxColumns copy() {
		return ErBoxColumns._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is ErBoxColumns && (this.x == other.x || (this.x.isNaN && other.x.isNaN)) && (this.y == other.y || (this.y.isNaN && other.y.isNaN)) && (this.w == other.w || (this.w.isNaN && other.w.isNaN)) && (this.h == other.h || (this.h.isNaN && other.h.isNaN)) && (this.nameHeight == other.nameHeight || (this.nameHeight.isNaN && other.nameHeight.isNaN)) && (this.maxType == other.maxType || (this.maxType.isNaN && other.maxType.isNaN)) && (this.maxName == other.maxName || (this.maxName.isNaN && other.maxName.isNaN)) && (this.maxKeys == other.maxKeys || (this.maxKeys.isNaN && other.maxKeys.isNaN)) && this.keysPresent == other.keysPresent && this.commentPresent == other.commentPresent;
	}

	@override
	int get hashCode => Object.hash(this.x, this.y, this.w, this.h, this.nameHeight, this.maxType, this.maxName, this.maxKeys, this.keysPresent, this.commentPresent);
}
