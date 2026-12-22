// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class VennBuilder {
	final VennDocument _document = VennDocument();

	VennBuilder(String? title) {
		this._document.diagramTitle = title;
	}

	VennBuilder set(String id, String? label, double? size) {
		if (id == null) {
			throw ArgumentError("ArgumentNullException: id");
		}
		this._document.subsets.add(VennSubset(<String>[id], label, size));
		return this;
	}

	VennBuilder union(List<String> sets, String? label, double? size) {
		if (sets == null) {
			throw ArgumentError("ArgumentNullException: sets");
		}
		this._document.subsets.add(VennSubset(<String>[...sets], label, size));
		return this;
	}

	VennBuilder text(List<String> sets, String id, String? label) {
		if (sets == null) {
			throw ArgumentError("ArgumentNullException: sets");
		}
		if (id == null) {
			throw ArgumentError("ArgumentNullException: id");
		}
		this._document.texts.add(VennText(<String>[...sets], id, label));
		return this;
	}

	VennBuilder style(List<String> targets, List<(String, String)?> properties) {
		if (targets == null) {
			throw ArgumentError("ArgumentNullException: targets");
		}
		if (properties == null) {
			throw ArgumentError("ArgumentNullException: properties");
		}
		List<VennStyleProperty> styleProperties = <VennStyleProperty>[];
		List<(String, String)?> t17100_l = properties;
		int t17101_n = t17100_l.length;
		for (int t17102_i = 0; t17102_i < t17101_n; t17102_i++) {
			(String, String) t17103_e = t17100_l[t17102_i]!;
			String name = t17103_e.$1;
			String value = t17103_e.$2;
			{
				styleProperties.add(VennStyleProperty(name!, value!));
			}
		}
		this._document.styles.add(VennStyle(<String>[...targets], styleProperties));
		return this;
	}

	VennDocument build() {
		return this._document;
	}
}
