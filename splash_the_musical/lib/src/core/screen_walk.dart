// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class ScreenWalk {
	late List<ScreenControl> controls;
	double cornerX = 0.0;
	double cornerY = 0.0;

	ScreenWalk(List<ScreenControl> Controls, double CornerX, double CornerY) {
		this.controls = Controls;
		this.cornerX = CornerX;
		this.cornerY = CornerY;
	}

	ScreenWalk._copy(ScreenWalk other) {
		this.controls = other.controls;
		this.cornerX = other.cornerX;
		this.cornerY = other.cornerY;
	}

	ScreenWalk copy() {
		return ScreenWalk._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is ScreenWalk && this.controls == other.controls && (this.cornerX == other.cornerX || (this.cornerX.isNaN && other.cornerX.isNaN)) && (this.cornerY == other.cornerY || (this.cornerY.isNaN && other.cornerY.isNaN));
	}

	@override
	int get hashCode => Object.hash(this.controls, this.cornerX, this.cornerY);

	int indexOf(ScreenControl control) {
		for (int i = 0; i < this.controls.length; i++) {
			if (this.controls[i] == control) {
				return i;
			}
		}
		return -1;
	}

	ScreenControl? of(AnimationElement element) {
		List<ScreenControl> t4746_l = this.controls;
		int t4747_n = t4746_l.length;
		for (int t4748_i = 0; t4748_i < t4747_n; t4748_i++) {
			ScreenControl control = t4746_l[t4748_i];
			{
				if (control.element.element == element) {
					return control;
				}
			}
		}
		return null;
	}
}
