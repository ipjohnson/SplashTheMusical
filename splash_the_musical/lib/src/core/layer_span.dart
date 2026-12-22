// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class LayerSpan {
	int layer = 0;
	int start = 0;
	int end = 0;
	late Affine parent;

	LayerSpan.ofIntIntIntAffine(int Layer, int Start, int End, Affine Parent) {
		this.layer = Layer;
		this.start = Start;
		this.end = End;
		this.parent = Parent;
	}

	LayerSpan();

	LayerSpan._copy(LayerSpan other) {
		this.layer = other.layer;
		this.start = other.start;
		this.end = other.end;
		this.parent = other.parent;
	}

	LayerSpan copy() {
		return LayerSpan._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is LayerSpan && this.layer == other.layer && this.start == other.start && this.end == other.end && this.parent == other.parent;
	}

	@override
	int get hashCode => Object.hash(this.layer, this.start, this.end, this.parent);
}
