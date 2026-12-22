// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class XyChartBandScale {
	final Map<String, int> _index = <String, int>{};
	late final Float64List _values;

	XyChartBandScale(List<String> categories, double r0, double r1) {
		List<String> t17993_l = categories;
		int t17994_n = t17993_l.length;
		for (int t17995_i = 0; t17995_i < t17994_n; t17995_i++) {
			String category = t17993_l[t17995_i];
			{
				dictionaryTryAdd(this._index, category, this._index.length);
			}
		}
		int n = this._index.length;
		bool reverse = r1 < r0;
		double start = reverse ? r1 : r0;
		double stop = reverse ? r0 : r1;
		double step = (stop - start) / (math.max(1, n - 1).toDouble());
		start += ((stop - start) - (step * ((n - 1).toDouble()))) * 0.5;
		this._values = Float64List(n);
		for (int i = 0; i < n; i++) {
			this._values[reverse ? ((n - 1) - i) : i] = start + (step * (i.toDouble()));
		}
	}

	double? map(String category) {
		Int32List i = Int32List(1);
		return (dictionaryTryGetValue<String, int>(this._index, category, i, 0)) ? this._values[i[0]] : null;
	}
}
