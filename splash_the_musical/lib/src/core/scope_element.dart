// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class ScopeElement {
	late AnimationElement element;
	String? sourceId = null;
	late String label;
	String? from = null;
	String? to = null;
	late List<String> classes;
	String? with_ = null;
	(double, double)? pull = null;
	bool pullOnly = false;

	ScopeElement(AnimationElement Element, String? SourceId, String Label, String? From, String? To, List<String> Classes) {
		this.element = Element;
		this.sourceId = SourceId;
		this.label = Label;
		this.from = From;
		this.to = To;
		this.classes = Classes;
	}

	ScopeElement._copy(ScopeElement other) {
		this.element = other.element;
		this.sourceId = other.sourceId;
		this.label = other.label;
		this.from = other.from;
		this.to = other.to;
		this.classes = other.classes;
		this.with_ = other.with_;
		this.pull = other.pull;
		this.pullOnly = other.pullOnly;
	}

	ScopeElement copy() {
		return ScopeElement._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is ScopeElement && this.element == other.element && this.sourceId == other.sourceId && this.label == other.label && this.from == other.from && this.to == other.to && this.classes == other.classes && this.with_ == other.with_ && (this.pull == null ? other.pull == null : other.pull != null && ((this.pull!.$1 == other.pull!.$1 || (this.pull!.$1.isNaN && other.pull!.$1.isNaN)) && (this.pull!.$2 == other.pull!.$2 || (this.pull!.$2.isNaN && other.pull!.$2.isNaN)))) && this.pullOnly == other.pullOnly;
	}

	@override
	int get hashCode => Object.hash(this.element, this.sourceId, this.label, this.from, this.to, this.classes, this.with_, this.pull, this.pullOnly);
}
