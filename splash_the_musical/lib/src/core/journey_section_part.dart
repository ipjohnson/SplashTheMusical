// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class JourneySectionPart implements IJourneyPart {
	late String name;
	late JourneyRect rect;
	late JourneyLabel label;

	JourneySectionPart(String Name, JourneyRect Rect, JourneyLabel Label) {
		this.name = Name;
		this.rect = Rect;
		this.label = Label;
	}

	JourneySectionPart._copy(JourneySectionPart other) {
		this.name = other.name;
		this.rect = other.rect;
		this.label = other.label;
	}

	JourneySectionPart copy() {
		return JourneySectionPart._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is JourneySectionPart && this.name == other.name && this.rect == other.rect && this.label == other.label;
	}

	@override
	int get hashCode => Object.hash(this.name, this.rect, this.label);
}
