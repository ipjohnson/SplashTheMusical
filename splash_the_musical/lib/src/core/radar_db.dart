// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class RadarDb {

	static Float64List values(RadarDocument document, RadarCurve curve) {
		List<RadarEntry> entries = curve.entries;
		if ((entries.length == 0) || (entries[0].axis == null)) {
			Float64List values = Float64List(entries.length);
			for (int i = 0; i < values.length; i++) {
				values[i] = entries[i].value;
			}
			return values;
		}
		Float64List byAxis = Float64List(document.axes.length);
		for (int i = 0; i < byAxis.length; i++) {
			byAxis[i] = double.nan;
			List<RadarEntry> t13756_l = entries;
			int t13757_n = t13756_l.length;
			for (int t13758_i = 0; t13758_i < t13757_n; t13758_i++) {
				RadarEntry entry = t13756_l[t13758_i];
				{
					if (entry.axis == document.axes[i].name) {
						byAxis[i] = entry.value;
						break;
					}
				}
			}
		}
		return byAxis;
	}

	static String label(String name, String? label) {
		return label ?? name;
	}
}
