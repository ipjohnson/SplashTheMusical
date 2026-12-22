// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class LookDesign {
	late String name;
	late LookPalette palette;
	late LookShape shape;
	bool dark = false;
	LookShadow? shadow = null;
	LookSheen? sheen = null;

	LookDesign(String Name, LookPalette Palette, LookShape Shape) {
		this.name = Name;
		this.palette = Palette;
		this.shape = Shape;
	}

	LookDesign._copy(LookDesign other) {
		this.name = other.name;
		this.palette = other.palette;
		this.shape = other.shape;
		this.dark = other.dark;
		this.shadow = other.shadow;
		this.sheen = other.sheen;
	}

	LookDesign copy() {
		return LookDesign._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is LookDesign && this.name == other.name && this.palette == other.palette && this.shape == other.shape && this.dark == other.dark && this.shadow == other.shadow && this.sheen == other.sheen;
	}

	@override
	int get hashCode => Object.hash(this.name, this.palette, this.shape, this.dark, this.shadow, this.sheen);

	StmLook toLook() {
		return StmLook(this);
	}
}
