// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

abstract final class JsSort {

	static void sort<T>(List<T> items, double Function(T, T) compare) {
		int length = items.length;
		if (length < 2) {
			return;
		}
		int run = JsSort.countAndMakeRun<T>(items, length, compare);
		for (int start = run; start < length; start++) {
			T pivot = items[start];
			int left = 0;
			int right = start;
			while (left < right) {
				int mid = left + ((right - left) >> 1);
				if (JsSort.order(compare(pivot, items[mid])) < 0.0) {
					right = mid;
				} else {
					left = mid + 1;
				}
			}
			for (int p = start; p > left; p--) {
				items[p] = items[p - 1];
			}
			items[left] = pivot;
		}
	}

	static int countAndMakeRun<T>(List<T> items, int length, double Function(T, T) compare) {
		if (length == 1) {
			return 1;
		}
		int runLength = 2;
		T previous = items[1];
		bool descending = JsSort.order(compare(previous, items[0])) < 0.0;
		for (int i = 2; i < length; i++) {
			T current = items[i];
			double order = JsSort.order(compare(current, previous));
			if (descending ? (order >= 0.0) : (order < 0.0)) {
				break;
			}
			previous = current;
			runLength++;
		}
		if (descending) {
			ListMembers.reverse<T>(items, 0, runLength);
		}
		return runLength;
	}

	static double order(double value) {
		return value.isNaN ? 0.0 : value;
	}
}
