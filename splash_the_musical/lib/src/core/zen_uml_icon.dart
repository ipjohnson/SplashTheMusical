// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class ZenUmlIcon {
	double width = 0.0;
	double height = 0.0;
	late List<ZenUmlIconPath?> paths;

	ZenUmlIcon(double Width, double Height, List<ZenUmlIconPath?> Paths) {
		this.width = Width;
		this.height = Height;
		this.paths = Paths;
	}

	ZenUmlIcon._copy(ZenUmlIcon other) {
		this.width = other.width;
		this.height = other.height;
		this.paths = other.paths;
	}

	ZenUmlIcon copy() {
		return ZenUmlIcon._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is ZenUmlIcon && (this.width == other.width || (this.width.isNaN && other.width.isNaN)) && (this.height == other.height || (this.height.isNaN && other.height.isNaN)) && this.paths == other.paths;
	}

	@override
	int get hashCode => Object.hash(this.width, this.height, this.paths);
}
