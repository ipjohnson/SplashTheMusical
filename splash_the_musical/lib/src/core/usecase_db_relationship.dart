// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class UsecaseDbRelationship {
	late String id;
	bool explicitId = false;
	late String source;
	late String target;
	int type = 0;
	int arrow = 0;
	UsecaseText? label = null;
	int minlen = 0;
	bool animate = false;
	String? animation = null;
	late List<String> classes;
	late List<String> styles;

	UsecaseDbRelationship(String Id, bool ExplicitId, String Source, String Target, int Type, int Arrow, UsecaseText? Label, int Minlen, bool Animate, String? Animation, List<String> Classes, List<String> Styles) {
		this.id = Id;
		this.explicitId = ExplicitId;
		this.source = Source;
		this.target = Target;
		this.type = Type;
		this.arrow = Arrow;
		this.label = Label;
		this.minlen = Minlen;
		this.animate = Animate;
		this.animation = Animation;
		this.classes = Classes;
		this.styles = Styles;
	}

	UsecaseDbRelationship._copy(UsecaseDbRelationship other) {
		this.id = other.id;
		this.explicitId = other.explicitId;
		this.source = other.source;
		this.target = other.target;
		this.type = other.type;
		this.arrow = other.arrow;
		this.label = other.label;
		this.minlen = other.minlen;
		this.animate = other.animate;
		this.animation = other.animation;
		this.classes = other.classes;
		this.styles = other.styles;
	}

	UsecaseDbRelationship copy() {
		return UsecaseDbRelationship._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is UsecaseDbRelationship && this.id == other.id && this.explicitId == other.explicitId && this.source == other.source && this.target == other.target && this.type == other.type && this.arrow == other.arrow && this.label == other.label && this.minlen == other.minlen && this.animate == other.animate && this.animation == other.animation && this.classes == other.classes && this.styles == other.styles;
	}

	@override
	int get hashCode => Object.hash(this.id, this.explicitId, this.source, this.target, this.type, this.arrow, this.label, this.minlen, this.animate, this.animation, this.classes, this.styles);
}
