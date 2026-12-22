// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class RenderedSvg {
	List<String>? _states = null;
	late String svg;
	AnimatedSvg? animation = null;

	RenderedSvg.ofStringAnimatedSvgIReadOnlyList(String svg, AnimatedSvg? animation, List<String>? states) {
		this.svg = svg;
		this.animation = animation;
		this._states = states;
	}

	RenderedSvg();

	RenderedSvg._copy(RenderedSvg other) {
		this._states = other._states;
		this.svg = other.svg;
		this.animation = other.animation;
	}

	RenderedSvg copy() {
		return RenderedSvg._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is RenderedSvg && this._states == other._states && this.svg == other.svg && this.animation == other.animation;
	}

	@override
	int get hashCode => Object.hash(this._states, this.svg, this.animation);

	List<String> get states {
		return this._states ?? (<String>[]);
	}

	bool get isAnimated {
		return this.animation != null;
	}
}
