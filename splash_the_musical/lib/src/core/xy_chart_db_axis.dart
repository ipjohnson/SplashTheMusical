// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class XyChartDbAxis {
	late String title;
	List<String>? categories = null;
	double min = 0.0;
	double max = 0.0;

	XyChartDbAxis(String Title, List<String>? Categories, double Min, double Max) {
		this.title = Title;
		this.categories = Categories;
		this.min = Min;
		this.max = Max;
	}

	XyChartDbAxis._copy(XyChartDbAxis other) {
		this.title = other.title;
		this.categories = other.categories;
		this.min = other.min;
		this.max = other.max;
	}

	XyChartDbAxis copy() {
		return XyChartDbAxis._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is XyChartDbAxis && this.title == other.title && this.categories == other.categories && (this.min == other.min || (this.min.isNaN && other.min.isNaN)) && (this.max == other.max || (this.max.isNaN && other.max.isNaN));
	}

	@override
	int get hashCode => Object.hash(this.title, this.categories, this.min, this.max);

	static XyChartDbAxis band(String title, List<String> categories) {
		return XyChartDbAxis(title, categories, 0.0, 0.0);
	}

	static XyChartDbAxis linear(String title, double min, double max) {
		return XyChartDbAxis(title, null, min, max);
	}
}
