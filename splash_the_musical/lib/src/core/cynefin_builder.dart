// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class CynefinBuilder {
	final CynefinDocument _document = CynefinDocument();

	CynefinBuilder(String? title) {
		this._document.diagramTitle = title;
	}

	CynefinBuilder domain(int domain, List<String?> items) {
		if (items == null) {
			throw ArgumentError("ArgumentNullException: items");
		}
		CynefinDomainBlock block = CynefinDomainBlock();
		block.domain = domain;
		List<String?> t8418_a = items;
		int t8419_o = 0;
		int t8420_n = items.length;
		for (int t8421_i = 0; t8421_i < t8420_n; t8421_i++) {
			String item = t8418_a[t8419_o + t8421_i]!;
			{
				if (item == null) {
					throw ArgumentError("ArgumentNullException: items");
				}
				block.items.add(item);
			}
		}
		this._document.domains.add(block);
		return this;
	}

	CynefinBuilder transition(int from, int to, String? label) {
		CynefinTransition t8422_new = CynefinTransition();
		t8422_new.from = from;
		t8422_new.to = to;
		t8422_new.label = label;
		this._document.transitions.add(t8422_new);
		return this;
	}

	CynefinDocument build() {
		return this._document;
	}
}
