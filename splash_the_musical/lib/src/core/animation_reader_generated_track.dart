// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class AnimationReaderGeneratedTrack {
	late AnimationReaderNode node;
	int property = 0;
	late List<AnimationElement> elements;

	AnimationReaderGeneratedTrack(AnimationReaderNode Node, int Property, List<AnimationElement> Elements) {
		this.node = Node;
		this.property = Property;
		this.elements = Elements;
	}

	AnimationReaderGeneratedTrack._copy(AnimationReaderGeneratedTrack other) {
		this.node = other.node;
		this.property = other.property;
		this.elements = other.elements;
	}

	AnimationReaderGeneratedTrack copy() {
		return AnimationReaderGeneratedTrack._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is AnimationReaderGeneratedTrack && this.node == other.node && this.property == other.property && this.elements == other.elements;
	}

	@override
	int get hashCode => Object.hash(this.node, this.property, this.elements);
}
