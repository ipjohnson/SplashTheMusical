// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class AnimatedLayer {
	late String id;
	late String fileName;
	late String svg;
	AnimatedShape? shape = null;
	AnimationBox? box = null;

	AnimatedLayer(String Id, String FileName, String Svg) {
		this.id = Id;
		this.fileName = FileName;
		this.svg = Svg;
	}

	AnimatedLayer._copy(AnimatedLayer other) {
		this.id = other.id;
		this.fileName = other.fileName;
		this.svg = other.svg;
		this.shape = other.shape;
		this.box = other.box;
	}

	AnimatedLayer copy() {
		return AnimatedLayer._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is AnimatedLayer && this.id == other.id && this.fileName == other.fileName && this.svg == other.svg && this.shape == other.shape && this.box == other.box;
	}

	@override
	int get hashCode => Object.hash(this.id, this.fileName, this.svg, this.shape, this.box);
}
