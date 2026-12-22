// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class DagreOptions {
	String? rankDir = null;
	double? nodeSep = null;
	double? edgeSep = null;
	double? rankSep = null;
	double? marginX = null;
	double? marginY = null;
	String? align = null;
	String? acyclicer = null;
	String? ranker = null;

	DagreOptions(String? RankDir, double? NodeSep, double? EdgeSep, double? RankSep, double? MarginX, double? MarginY, String? Align, String? Acyclicer, String? Ranker) {
		this.rankDir = RankDir;
		this.nodeSep = NodeSep;
		this.edgeSep = EdgeSep;
		this.rankSep = RankSep;
		this.marginX = MarginX;
		this.marginY = MarginY;
		this.align = Align;
		this.acyclicer = Acyclicer;
		this.ranker = Ranker;
	}

	DagreOptions._copy(DagreOptions other) {
		this.rankDir = other.rankDir;
		this.nodeSep = other.nodeSep;
		this.edgeSep = other.edgeSep;
		this.rankSep = other.rankSep;
		this.marginX = other.marginX;
		this.marginY = other.marginY;
		this.align = other.align;
		this.acyclicer = other.acyclicer;
		this.ranker = other.ranker;
	}

	DagreOptions copy() {
		return DagreOptions._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is DagreOptions && this.rankDir == other.rankDir && (this.nodeSep == other.nodeSep || ((this.nodeSep?.isNaN ?? false) && (other.nodeSep?.isNaN ?? false))) && (this.edgeSep == other.edgeSep || ((this.edgeSep?.isNaN ?? false) && (other.edgeSep?.isNaN ?? false))) && (this.rankSep == other.rankSep || ((this.rankSep?.isNaN ?? false) && (other.rankSep?.isNaN ?? false))) && (this.marginX == other.marginX || ((this.marginX?.isNaN ?? false) && (other.marginX?.isNaN ?? false))) && (this.marginY == other.marginY || ((this.marginY?.isNaN ?? false) && (other.marginY?.isNaN ?? false))) && this.align == other.align && this.acyclicer == other.acyclicer && this.ranker == other.ranker;
	}

	@override
	int get hashCode => Object.hash(this.rankDir, this.nodeSep, this.edgeSep, this.rankSep, this.marginX, this.marginY, this.align, this.acyclicer, this.ranker);
}
