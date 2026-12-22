// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class SequenceMessagePlace {
	int id = 0;
	late String from;
	late String to;
	int type = 0;
	double startX = 0.0;
	double stopX = 0.0;
	double lineY = 0.0;
	late SequenceRect line;
	late List<SequenceTextLine> text;
	double? number = null;
	double x1 = 0.0;
	double x2 = 0.0;
	String? selfPath = null;
	double numberX = 0.0;
	List<double> centralCircles = <double>[];

	SequenceMessagePlace(int Id, String From, String To, int Type, double StartX, double StopX, double LineY, SequenceRect Line, List<SequenceTextLine> Text, double? Number) {
		this.id = Id;
		this.from = From;
		this.to = To;
		this.type = Type;
		this.startX = StartX;
		this.stopX = StopX;
		this.lineY = LineY;
		this.line = Line;
		this.text = Text;
		this.number = Number;
	}

	SequenceMessagePlace._copy(SequenceMessagePlace other) {
		this.id = other.id;
		this.from = other.from;
		this.to = other.to;
		this.type = other.type;
		this.startX = other.startX;
		this.stopX = other.stopX;
		this.lineY = other.lineY;
		this.line = other.line;
		this.text = other.text;
		this.number = other.number;
		this.x1 = other.x1;
		this.x2 = other.x2;
		this.selfPath = other.selfPath;
		this.numberX = other.numberX;
		this.centralCircles = other.centralCircles;
	}

	SequenceMessagePlace copy() {
		return SequenceMessagePlace._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is SequenceMessagePlace && this.id == other.id && this.from == other.from && this.to == other.to && this.type == other.type && (this.startX == other.startX || (this.startX.isNaN && other.startX.isNaN)) && (this.stopX == other.stopX || (this.stopX.isNaN && other.stopX.isNaN)) && (this.lineY == other.lineY || (this.lineY.isNaN && other.lineY.isNaN)) && this.line == other.line && this.text == other.text && (this.number == other.number || ((this.number?.isNaN ?? false) && (other.number?.isNaN ?? false))) && (this.x1 == other.x1 || (this.x1.isNaN && other.x1.isNaN)) && (this.x2 == other.x2 || (this.x2.isNaN && other.x2.isNaN)) && this.selfPath == other.selfPath && (this.numberX == other.numberX || (this.numberX.isNaN && other.numberX.isNaN)) && this.centralCircles == other.centralCircles;
	}

	@override
	int get hashCode => Object.hash(this.id, this.from, this.to, this.type, this.startX, this.stopX, this.lineY, this.line, this.text, this.number, this.x1, this.x2, this.selfPath, this.numberX, this.centralCircles);
}
