// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class RailroadLayoutStepPathBuilder {
	final StringBuffer _commands = StringBuffer();
	final List<double> _values = <double>[];

	RailroadLayoutStepPathBuilder moveTo(double x, double y) {
		(this._commands..writeCharCode(77));
		this._values.add(x);
		this._values.add(y);
		return this;
	}

	RailroadLayoutStepPathBuilder lineTo(double x, double y) {
		(this._commands..writeCharCode(76));
		this._values.add(x);
		this._values.add(y);
		return this;
	}

	RailroadLayoutStepPathBuilder arcTo(double radius, bool largeArc, bool sweep, double x, double y) {
		(this._commands..writeCharCode(65));
		this._values.add(radius);
		this._values.add(radius);
		this._values.add(0.0);
		this._values.add((largeArc ? 1 : 0).toDouble());
		this._values.add((sweep ? 1 : 0).toDouble());
		this._values.add(x);
		this._values.add(y);
		return this;
	}

	RailroadPathData build() {
		return RailroadPathData.ofStringDoubleArray(this._commands.toString(), Float64List.fromList(<double>[...this._values]));
	}
}
