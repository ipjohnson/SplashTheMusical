// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class ArchitectureIconText {
	late List<String> lines;
	double centerX = 0.0;
	double firstBaseline = 0.0;
	double lineHeight = 0.0;
	double fontSize = 0.0;

	ArchitectureIconText(List<String> Lines, double CenterX, double FirstBaseline, double LineHeight, double FontSize) {
		this.lines = Lines;
		this.centerX = CenterX;
		this.firstBaseline = FirstBaseline;
		this.lineHeight = LineHeight;
		this.fontSize = FontSize;
	}

	ArchitectureIconText._copy(ArchitectureIconText other) {
		this.lines = other.lines;
		this.centerX = other.centerX;
		this.firstBaseline = other.firstBaseline;
		this.lineHeight = other.lineHeight;
		this.fontSize = other.fontSize;
	}

	ArchitectureIconText copy() {
		return ArchitectureIconText._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is ArchitectureIconText && this.lines == other.lines && (this.centerX == other.centerX || (this.centerX.isNaN && other.centerX.isNaN)) && (this.firstBaseline == other.firstBaseline || (this.firstBaseline.isNaN && other.firstBaseline.isNaN)) && (this.lineHeight == other.lineHeight || (this.lineHeight.isNaN && other.lineHeight.isNaN)) && (this.fontSize == other.fontSize || (this.fontSize.isNaN && other.fontSize.isNaN));
	}

	@override
	int get hashCode => Object.hash(this.lines, this.centerX, this.firstBaseline, this.lineHeight, this.fontSize);
}
