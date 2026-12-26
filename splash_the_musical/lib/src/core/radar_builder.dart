// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class RadarBuilder {
	final RadarDocument _document = RadarDocument();

	RadarBuilder(String? title) {
		this._document.diagramTitle = title;
	}

	RadarBuilder axis(String name, String? label) {
		if (name == null) {
			throw ArgumentError("ArgumentNullException: name");
		}
		this._document.axes.add(RadarAxis(name, label));
		return this;
	}

	RadarBuilder curve(String name, String? label, Float64List values_a, int values_o, int values_n) {
		if (name == null) {
			throw ArgumentError("ArgumentNullException: name");
		}
		RadarCurve curve = RadarCurve(name, label);
		Float64List t13921_a = values_a;
		int t13922_o = values_o;
		int t13923_n = values_n;
		for (int t13924_i = 0; t13924_i < t13923_n; t13924_i++) {
			double value = t13921_a[t13922_o + t13924_i];
			{
				curve.entries.add(RadarEntry(null, value));
			}
		}
		this._document.curves.add(curve);
		return this;
	}

	RadarBuilder max(double max) {
		this._document.max = max;
		return this;
	}

	RadarBuilder min(double min) {
		this._document.min = min;
		return this;
	}

	RadarDocument build() {
		return this._document;
	}
}
