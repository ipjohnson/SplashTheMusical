// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class JourneyTaskPart implements IJourneyPart {
	late String section;
	late String name;
	late String lineId;
	double center = 0.0;
	double lineTop = 0.0;
	double lineBottom = 0.0;
	late JourneyFace face;
	late JourneyRect rect;
	late List<JourneyActor> people;
	late JourneyLabel label;

	JourneyTaskPart(String Section, String Name, String LineId, double Center, double LineTop, double LineBottom, JourneyFace Face, JourneyRect Rect, List<JourneyActor> People, JourneyLabel Label) {
		this.section = Section;
		this.name = Name;
		this.lineId = LineId;
		this.center = Center;
		this.lineTop = LineTop;
		this.lineBottom = LineBottom;
		this.face = Face;
		this.rect = Rect;
		this.people = People;
		this.label = Label;
	}

	JourneyTaskPart._copy(JourneyTaskPart other) {
		this.section = other.section;
		this.name = other.name;
		this.lineId = other.lineId;
		this.center = other.center;
		this.lineTop = other.lineTop;
		this.lineBottom = other.lineBottom;
		this.face = other.face;
		this.rect = other.rect;
		this.people = other.people;
		this.label = other.label;
	}

	JourneyTaskPart copy() {
		return JourneyTaskPart._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is JourneyTaskPart && this.section == other.section && this.name == other.name && this.lineId == other.lineId && (this.center == other.center || (this.center.isNaN && other.center.isNaN)) && (this.lineTop == other.lineTop || (this.lineTop.isNaN && other.lineTop.isNaN)) && (this.lineBottom == other.lineBottom || (this.lineBottom.isNaN && other.lineBottom.isNaN)) && this.face == other.face && this.rect == other.rect && this.people == other.people && this.label == other.label;
	}

	@override
	int get hashCode => Object.hash(this.section, this.name, this.lineId, this.center, this.lineTop, this.lineBottom, this.face, this.rect, this.people, this.label);
}
