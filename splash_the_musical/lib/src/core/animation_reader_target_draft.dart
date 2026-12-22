// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class AnimationReaderTargetDraft {
	late String target;
	late List<ScopeElement> elements;
	ScopeRoute? route = null;
	int hop = 0;
	bool reply = false;
	AnimationReaderTargetShare share = AnimationReaderTargetShare.ofIntInt(0, 1);

	AnimationReaderTargetDraft(String Target, List<ScopeElement> Elements, ScopeRoute? Route, int Hop, bool Reply) {
		this.target = Target;
		this.elements = Elements;
		this.route = Route;
		this.hop = Hop;
		this.reply = Reply;
	}

	AnimationReaderTargetDraft._copy(AnimationReaderTargetDraft other) {
		this.target = other.target;
		this.elements = other.elements;
		this.route = other.route;
		this.hop = other.hop;
		this.reply = other.reply;
		this.share = other.share;
	}

	AnimationReaderTargetDraft copy() {
		return AnimationReaderTargetDraft._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is AnimationReaderTargetDraft && this.target == other.target && this.elements == other.elements && this.route == other.route && this.hop == other.hop && this.reply == other.reply && this.share == other.share;
	}

	@override
	int get hashCode => Object.hash(this.target, this.elements, this.route, this.hop, this.reply, this.share);

	(String?, String?) get ends {
		ScopeRoute? route = null;
		return ((route = this.route) != null) ? (route!.first.sourceId, route!.last.sourceId) : (this.reply ? (this.elements[0].to, this.elements[0].from) : (this.elements[0].from, this.elements[0].to));
	}
}
