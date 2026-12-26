// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class LevelFrame {
	double width = 0.0;
	double height = 0.0;
	int rows = 0;
	static final LevelFrame default_ = LevelFrame.ofDoubleDoubleInt(640.0, 360.0, 8);

	LevelFrame.ofDoubleDoubleInt(double Width, double Height, int Rows) {
		this.width = Width;
		this.height = Height;
		this.rows = Rows;
	}

	LevelFrame();

	LevelFrame._copy(LevelFrame other) {
		this.width = other.width;
		this.height = other.height;
		this.rows = other.rows;
	}

	LevelFrame copy() {
		return LevelFrame._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is LevelFrame && (this.width == other.width || (this.width.isNaN && other.width.isNaN)) && (this.height == other.height || (this.height.isNaN && other.height.isNaN)) && this.rows == other.rows;
	}

	@override
	int get hashCode => Object.hash(this.width, this.height, this.rows);
}
