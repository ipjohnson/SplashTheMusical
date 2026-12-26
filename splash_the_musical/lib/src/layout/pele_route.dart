// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class PeleRoute {
	Float64List values = Float64List.fromList([]);
	int count = 0;

	void clear() {
		this.count = 0;
	}

	void push(double x, double y, double axis) {
		this.room(this.count + 3);
		this.values[this.count] = x;
		this.values[this.count + 1] = y;
		this.values[this.count + 2] = axis;
		this.count += 3;
	}

	void unshift(double x, double y, double axis) {
		this.room(this.count + 3);
		for (int i = this.count - 1; i >= 0; i--) {
			this.values[i + 3] = this.values[i];
		}
		this.values[0] = x;
		this.values[1] = y;
		this.values[2] = axis;
		this.count += 3;
	}

	void append(double x, double y, double axis) {
		if (((this.count >= 3) && ((this.values[this.count - 3] - x).abs() < 0.01)) && ((this.values[this.count - 2] - y).abs() < 0.01)) {
			return;
		}
		this.push(x, y, axis);
	}

	void appendRoute(PeleRoute part_, double ox, double oy) {
		for (int i = 0; i < part_.count; i += 3) {
			this.append(part_.values[i] + ox, part_.values[i + 1] + oy, part_.values[i + 2]);
		}
	}

	void set(PeleRoute other) {
		this.room(other.count);
		this.values.setRange(0, other.count, other.values, 0);
		this.count = other.count;
	}

	void room(int count) {
		if (this.values.length >= count) {
			return;
		}
		Float64List grown = Float64List(math.max(count, math.max(12, this.values.length * 2)));
		grown.setRange(0, this.count, this.values, 0);
		this.values = grown;
	}
}
