// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class PeleRects {
	late final PeleArena _arena;
	late Float64List x0;
	late Float64List y0;
	late Float64List x1;
	late Float64List y1;
	int count = 0;

	PeleRects(int capacity, PeleArena arena) {
		this._arena = arena;
		this.x0 = this._arena.doubles(capacity);
		this.y0 = this._arena.doubles(capacity);
		this.x1 = this._arena.doubles(capacity);
		this.y1 = this._arena.doubles(capacity);
	}

	void add(double x0, double y0, double x1, double y1) {
		if (this.count == this.x0.length) {
			int size = math.max(8, this.count * 2);
			this.x0 = this.grown(this.x0, size);
			this.y0 = this.grown(this.y0, size);
			this.x1 = this.grown(this.x1, size);
			this.y1 = this.grown(this.y1, size);
		}
		this.x0[this.count] = x0;
		this.y0[this.count] = y0;
		this.x1[this.count] = x1;
		this.y1[this.count] = y1;
		this.count++;
	}

	void addCentred(double x, double y, double width, double height) {
		this.add(x - (width / 2.0), y - (height / 2.0), x + (width / 2.0), y + (height / 2.0));
	}

	int firstHit(double x0, double y0, double x1, double y1) {
		double Noise = 1E-06;
		for (int i = 0; i < this.count; i++) {
			if ((((x0 < (this.x1[i] - 1E-06)) && (this.x0[i] < (x1 - 1E-06))) && (y0 < (this.y1[i] - 1E-06))) && (this.y0[i] < (y1 - 1E-06))) {
				return i;
			}
		}
		return -1;
	}

	Float64List grown(Float64List from, int size) {
		Float64List to = this._arena.doubles(size);
		to.setRange(0, from.length, from, 0);
		return to;
	}
}
