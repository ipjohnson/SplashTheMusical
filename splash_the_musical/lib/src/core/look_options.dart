// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class LookOptions {
	static final LookOptions default_ = LookOptions();
	bool opaqueEdgeLabels = false;
	bool separateEdgeLabels = false;
	bool compactOutput = false;
	double? cornerRadius = null;
	double layeredSpacing = 1.0;
	LookShadow? shadow = null;
	LookSheen? sheen = null;
	int handDrawnDetail = 0;

	LookOptions();

	LookOptions._copy(LookOptions other) {
		this.opaqueEdgeLabels = other.opaqueEdgeLabels;
		this.separateEdgeLabels = other.separateEdgeLabels;
		this.compactOutput = other.compactOutput;
		this.cornerRadius = other.cornerRadius;
		this.layeredSpacing = other.layeredSpacing;
		this.shadow = other.shadow;
		this.sheen = other.sheen;
		this.handDrawnDetail = other.handDrawnDetail;
	}

	LookOptions copy() {
		return LookOptions._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is LookOptions && this.opaqueEdgeLabels == other.opaqueEdgeLabels && this.separateEdgeLabels == other.separateEdgeLabels && this.compactOutput == other.compactOutput && (this.cornerRadius == other.cornerRadius || ((this.cornerRadius?.isNaN ?? false) && (other.cornerRadius?.isNaN ?? false))) && (this.layeredSpacing == other.layeredSpacing || (this.layeredSpacing.isNaN && other.layeredSpacing.isNaN)) && this.shadow == other.shadow && this.sheen == other.sheen && this.handDrawnDetail == other.handDrawnDetail;
	}

	@override
	int get hashCode => Object.hash(this.opaqueEdgeLabels, this.separateEdgeLabels, this.compactOutput, this.cornerRadius, this.layeredSpacing, this.shadow, this.sheen, this.handDrawnDetail);
}
