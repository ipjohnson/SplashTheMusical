// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

abstract final class PeleSort {

	static void stableByKey(Int32List items, int from, int to, Float64List key, Int32List spare) {
		int count = to - from;
		if (count < 2) {
			return;
		}
		for (int i = from + 1; i < to; i++) {
			int item = items[i];
			double k = key[item];
			int j = i - 1;
			if (!(key[items[j]] > k)) {
				continue;
			}
			if (count > 32) {
				PeleSort.merge(items, from, to, key, spare);
				return;
			}
			while ((j >= from) && (key[items[j]] > k)) {
				items[j + 1] = items[j];
				j--;
			}
			items[j + 1] = item;
		}
	}

	static void ints(Int32List items, int from, int to) {
		int count = to - from;
		int gap = 1;
		while (gap < (count ~/ 3)) {
			gap = (3 * gap) + 1;
		}
		for (; gap >= 1; gap = gap ~/ 3) {
			for (int i = from + gap; i < to; i++) {
				int item = items[i];
				int j = i - gap;
				while ((j >= from) && (items[j] > item)) {
					items[j + gap] = items[j];
					j -= gap;
				}
				items[j + gap] = item;
			}
		}
	}

	static void doubles(Float64List items, int from, int to) {
		int count = to - from;
		int gap = 1;
		while (gap < (count ~/ 3)) {
			gap = (3 * gap) + 1;
		}
		for (; gap >= 1; gap = gap ~/ 3) {
			for (int i = from + gap; i < to; i++) {
				double item = items[i];
				int j = i - gap;
				while ((j >= from) && (items[j] > item)) {
					items[j + gap] = items[j];
					j -= gap;
				}
				items[j + gap] = item;
			}
		}
	}

	static void merge(Int32List items, int from, int to, Float64List key, Int32List spare) {
		int count = to - from;
		for (int width = 1; width < count; width *= 2) {
			for (int s = 0; s < count; s += 2 * width) {
				int mid = math.min(count, s + width);
				int end = math.min(count, s + (2 * width));
				int i = s;
				int j = mid;
				int k = s;
				while ((i < mid) && (j < end)) {
					spare[k++] = (key[items[from + j]] < key[items[from + i]]) ? items[from + (j++)] : items[from + (i++)];
				}
				while (i < mid) {
					spare[k++] = items[from + (i++)];
				}
				while (j < end) {
					spare[k++] = items[from + (j++)];
				}
			}
			items.setRange(from, from + count, spare, 0);
		}
	}
}
