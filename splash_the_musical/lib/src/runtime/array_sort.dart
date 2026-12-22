// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set

import 'dart:typed_data';

abstract final class ArraySort {

	static void sortIntSpan(Int32List keys_a, int keys_o, int keys_n) {
		if (keys_n > 1) {
			ArraySort.introSortIntSpanInt(keys_a, keys_o, keys_n, 2 * (ArraySort.log2(keys_n) + 1));
		}
	}

	static void sortDoubleSpan(Float64List keys_a, int keys_o, int keys_n) {
		if (keys_n <= 1) {
			return;
		}
		int nanLeft = 0;
		for (int i = 0; i < keys_n; i++) {
			if (keys_a[keys_o + i].isNaN) {
				double temp = keys_a[keys_o + nanLeft];
				keys_a[keys_o + nanLeft] = keys_a[keys_o + i];
				keys_a[keys_o + i] = temp;
				nanLeft++;
			}
		}
		if (nanLeft == keys_n) {
			return;
		}
		Float64List rest_a = keys_a;
		int rest_o = keys_o + nanLeft;
		int rest_n = keys_n - nanLeft;
		ArraySort.introSortDoubleSpanInt(rest_a, rest_o, rest_n, 2 * (ArraySort.log2(rest_n) + 1));
	}

	static int log2(int value) {
		int log = 0;
		while (value > 1) {
			value >>= 1;
			log++;
		}
		return log;
	}

	static void introSortIntSpanInt(Int32List keys_a, int keys_o, int keys_n, int depthLimit) {
		int partitionSize = keys_n;
		while (partitionSize > 1) {
			if (partitionSize <= 16) {
				if (partitionSize == 2) {
					ArraySort.swapIfGreaterIntSpanIntInt(keys_a, keys_o, keys_n, 0, 1);
					return;
				}
				if (partitionSize == 3) {
					ArraySort.swapIfGreaterIntSpanIntInt(keys_a, keys_o, keys_n, 0, 1);
					ArraySort.swapIfGreaterIntSpanIntInt(keys_a, keys_o, keys_n, 0, 2);
					ArraySort.swapIfGreaterIntSpanIntInt(keys_a, keys_o, keys_n, 1, 2);
					return;
				}
				ArraySort.insertionSortIntSpan(keys_a, keys_o, partitionSize);
				return;
			}
			if (depthLimit == 0) {
				ArraySort.heapSortIntSpan(keys_a, keys_o, partitionSize);
				return;
			}
			depthLimit--;
			int p = ArraySort.pickPivotAndPartitionIntSpan(keys_a, keys_o, partitionSize);
			ArraySort.introSortIntSpanInt(keys_a, keys_o + (p + 1), partitionSize - (p + 1), depthLimit);
			partitionSize = p;
		}
	}

	static void introSortDoubleSpanInt(Float64List keys_a, int keys_o, int keys_n, int depthLimit) {
		int partitionSize = keys_n;
		while (partitionSize > 1) {
			if (partitionSize <= 16) {
				if (partitionSize == 2) {
					ArraySort.swapIfGreaterDoubleSpanIntInt(keys_a, keys_o, keys_n, 0, 1);
					return;
				}
				if (partitionSize == 3) {
					ArraySort.swapIfGreaterDoubleSpanIntInt(keys_a, keys_o, keys_n, 0, 1);
					ArraySort.swapIfGreaterDoubleSpanIntInt(keys_a, keys_o, keys_n, 0, 2);
					ArraySort.swapIfGreaterDoubleSpanIntInt(keys_a, keys_o, keys_n, 1, 2);
					return;
				}
				ArraySort.insertionSortDoubleSpan(keys_a, keys_o, partitionSize);
				return;
			}
			if (depthLimit == 0) {
				ArraySort.heapSortDoubleSpan(keys_a, keys_o, partitionSize);
				return;
			}
			depthLimit--;
			int p = ArraySort.pickPivotAndPartitionDoubleSpan(keys_a, keys_o, partitionSize);
			ArraySort.introSortDoubleSpanInt(keys_a, keys_o + (p + 1), partitionSize - (p + 1), depthLimit);
			partitionSize = p;
		}
	}

	static int pickPivotAndPartitionIntSpan(Int32List keys_a, int keys_o, int keys_n) {
		int last = keys_n - 1;
		int middle = (keys_n - 1) >> 1;
		ArraySort.swapIfGreaterIntSpanIntInt(keys_a, keys_o, keys_n, 0, middle);
		ArraySort.swapIfGreaterIntSpanIntInt(keys_a, keys_o, keys_n, 0, last);
		ArraySort.swapIfGreaterIntSpanIntInt(keys_a, keys_o, keys_n, middle, last);
		int nextToLast = keys_n - 2;
		int pivot = keys_a[keys_o + middle];
		ArraySort.swapIntSpanIntInt(keys_a, keys_o, keys_n, middle, nextToLast);
		int left = 0;
		int right = nextToLast;
		while (left < right) {
			while (left < nextToLast) {
				left++;
				if (!(pivot > keys_a[keys_o + left])) {
					break;
				}
			}
			while (right > 0) {
				right--;
				if (!(pivot < keys_a[keys_o + right])) {
					break;
				}
			}
			if (left >= right) {
				break;
			}
			ArraySort.swapIntSpanIntInt(keys_a, keys_o, keys_n, left, right);
		}
		if (left != nextToLast) {
			ArraySort.swapIntSpanIntInt(keys_a, keys_o, keys_n, left, nextToLast);
		}
		return left;
	}

	static int pickPivotAndPartitionDoubleSpan(Float64List keys_a, int keys_o, int keys_n) {
		int last = keys_n - 1;
		int middle = (keys_n - 1) >> 1;
		ArraySort.swapIfGreaterDoubleSpanIntInt(keys_a, keys_o, keys_n, 0, middle);
		ArraySort.swapIfGreaterDoubleSpanIntInt(keys_a, keys_o, keys_n, 0, last);
		ArraySort.swapIfGreaterDoubleSpanIntInt(keys_a, keys_o, keys_n, middle, last);
		int nextToLast = keys_n - 2;
		double pivot = keys_a[keys_o + middle];
		ArraySort.swapDoubleSpanIntInt(keys_a, keys_o, keys_n, middle, nextToLast);
		int left = 0;
		int right = nextToLast;
		while (left < right) {
			while (left < nextToLast) {
				left++;
				if (!(pivot > keys_a[keys_o + left])) {
					break;
				}
			}
			while (right > 0) {
				right--;
				if (!(pivot < keys_a[keys_o + right])) {
					break;
				}
			}
			if (left >= right) {
				break;
			}
			ArraySort.swapDoubleSpanIntInt(keys_a, keys_o, keys_n, left, right);
		}
		if (left != nextToLast) {
			ArraySort.swapDoubleSpanIntInt(keys_a, keys_o, keys_n, left, nextToLast);
		}
		return left;
	}

	static void heapSortIntSpan(Int32List keys_a, int keys_o, int keys_n) {
		int n = keys_n;
		for (int i = n >> 1; i >= 1; i--) {
			ArraySort.downHeapIntSpanIntInt(keys_a, keys_o, keys_n, i, n);
		}
		for (int i = n; i > 1; i--) {
			ArraySort.swapIntSpanIntInt(keys_a, keys_o, keys_n, 0, i - 1);
			ArraySort.downHeapIntSpanIntInt(keys_a, keys_o, keys_n, 1, i - 1);
		}
	}

	static void heapSortDoubleSpan(Float64List keys_a, int keys_o, int keys_n) {
		int n = keys_n;
		for (int i = n >> 1; i >= 1; i--) {
			ArraySort.downHeapDoubleSpanIntInt(keys_a, keys_o, keys_n, i, n);
		}
		for (int i = n; i > 1; i--) {
			ArraySort.swapDoubleSpanIntInt(keys_a, keys_o, keys_n, 0, i - 1);
			ArraySort.downHeapDoubleSpanIntInt(keys_a, keys_o, keys_n, 1, i - 1);
		}
	}

	static void downHeapIntSpanIntInt(Int32List keys_a, int keys_o, int keys_n, int i, int n) {
		int d = keys_a[keys_o + (i - 1)];
		while (i <= (n >> 1)) {
			int child = 2 * i;
			if ((child < n) && (keys_a[keys_o + (child - 1)] < keys_a[keys_o + child])) {
				child++;
			}
			if (!(d < keys_a[keys_o + (child - 1)])) {
				break;
			}
			keys_a[keys_o + (i - 1)] = keys_a[keys_o + (child - 1)];
			i = child;
		}
		keys_a[keys_o + (i - 1)] = d;
	}

	static void downHeapDoubleSpanIntInt(Float64List keys_a, int keys_o, int keys_n, int i, int n) {
		double d = keys_a[keys_o + (i - 1)];
		while (i <= (n >> 1)) {
			int child = 2 * i;
			if ((child < n) && (keys_a[keys_o + (child - 1)] < keys_a[keys_o + child])) {
				child++;
			}
			if (!(d < keys_a[keys_o + (child - 1)])) {
				break;
			}
			keys_a[keys_o + (i - 1)] = keys_a[keys_o + (child - 1)];
			i = child;
		}
		keys_a[keys_o + (i - 1)] = d;
	}

	static void insertionSortIntSpan(Int32List keys_a, int keys_o, int keys_n) {
		for (int i = 0; i < (keys_n - 1); i++) {
			int t = keys_a[keys_o + (i + 1)];
			int j = i;
			while ((j >= 0) && (t < keys_a[keys_o + j])) {
				keys_a[keys_o + (j + 1)] = keys_a[keys_o + j];
				j--;
			}
			keys_a[keys_o + (j + 1)] = t;
		}
	}

	static void insertionSortDoubleSpan(Float64List keys_a, int keys_o, int keys_n) {
		for (int i = 0; i < (keys_n - 1); i++) {
			double t = keys_a[keys_o + (i + 1)];
			int j = i;
			while ((j >= 0) && (t < keys_a[keys_o + j])) {
				keys_a[keys_o + (j + 1)] = keys_a[keys_o + j];
				j--;
			}
			keys_a[keys_o + (j + 1)] = t;
		}
	}

	static void swapIfGreaterIntSpanIntInt(Int32List keys_a, int keys_o, int keys_n, int i, int j) {
		if (keys_a[keys_o + i] > keys_a[keys_o + j]) {
			ArraySort.swapIntSpanIntInt(keys_a, keys_o, keys_n, i, j);
		}
	}

	static void swapIfGreaterDoubleSpanIntInt(Float64List keys_a, int keys_o, int keys_n, int i, int j) {
		if (keys_a[keys_o + i] > keys_a[keys_o + j]) {
			ArraySort.swapDoubleSpanIntInt(keys_a, keys_o, keys_n, i, j);
		}
	}

	static void swapIntSpanIntInt(Int32List keys_a, int keys_o, int keys_n, int i, int j) {
		int t = keys_a[keys_o + i];
		keys_a[keys_o + i] = keys_a[keys_o + j];
		keys_a[keys_o + j] = t;
	}

	static void swapDoubleSpanIntInt(Float64List keys_a, int keys_o, int keys_n, int i, int j) {
		double t = keys_a[keys_o + i];
		keys_a[keys_o + i] = keys_a[keys_o + j];
		keys_a[keys_o + j] = t;
	}

	static void sortTSpanComparison<T>(List<T?> keys_a, int keys_o, int keys_n, int Function(T, T) comparer) {
		if (keys_n > 1) {
			ArraySort.introSortTSpanIntComparison<T>(keys_a, keys_o, keys_n, 2 * (ArraySort.log2(keys_n) + 1), comparer);
		}
	}

	static void sortIntSpanComparison(Int32List keys_a, int keys_o, int keys_n, int Function(int, int) comparer) {
		if (keys_n > 1) {
			ArraySort.introSortIntSpanIntComparison(keys_a, keys_o, keys_n, 2 * (ArraySort.log2(keys_n) + 1), comparer);
		}
	}

	static void sortDoubleSpanIntSpanBool(Float64List keys_a, int keys_o, int keys_n, Int32List items_a, int items_o, int items_n, bool sameLength) {
		ArraySort.checkItems(keys_n, items_n, sameLength);
		if (keys_n <= 1) {
			return;
		}
		int nanLeft = 0;
		for (int i = 0; i < keys_n; i++) {
			if (keys_a[keys_o + i].isNaN) {
				ArraySort.swapDoubleSpanIntSpanIntInt(keys_a, keys_o, keys_n, items_a, items_o, items_n, nanLeft, i);
				nanLeft++;
			}
		}
		if (nanLeft == keys_n) {
			return;
		}
		Float64List rest_a = keys_a;
		int rest_o = keys_o + nanLeft;
		int rest_n = keys_n - nanLeft;
		ArraySort.introSortDoubleSpanIntSpanInt(rest_a, rest_o, rest_n, items_a, items_o + nanLeft, rest_n, 2 * (ArraySort.log2(rest_n) + 1));
	}

	static void sortLongSpanIntSpanBool(List<int> keys_a, int keys_o, int keys_n, Int32List items_a, int items_o, int items_n, bool sameLength) {
		ArraySort.checkItems(keys_n, items_n, sameLength);
		if (keys_n > 1) {
			ArraySort.introSortLongSpanIntSpanInt(keys_a, keys_o, keys_n, items_a, items_o, keys_n, 2 * (ArraySort.log2(keys_n) + 1));
		}
	}

	static void checkItems(int keys, int items, bool sameLength) {
		if (sameLength ? (items != keys) : (items < keys)) {
			throw ArgumentError("The items and the keys differ in length.");
		}
	}

	static void introSortIntSpanIntComparison(Int32List keys_a, int keys_o, int keys_n, int depthLimit, int Function(int, int) comparer) {
		int partitionSize = keys_n;
		while (partitionSize > 1) {
			if (partitionSize <= 16) {
				if (partitionSize == 2) {
					ArraySort.swapIfGreaterIntSpanComparisonIntInt(keys_a, keys_o, keys_n, comparer, 0, 1);
					return;
				}
				if (partitionSize == 3) {
					ArraySort.swapIfGreaterIntSpanComparisonIntInt(keys_a, keys_o, keys_n, comparer, 0, 1);
					ArraySort.swapIfGreaterIntSpanComparisonIntInt(keys_a, keys_o, keys_n, comparer, 0, 2);
					ArraySort.swapIfGreaterIntSpanComparisonIntInt(keys_a, keys_o, keys_n, comparer, 1, 2);
					return;
				}
				ArraySort.insertionSortIntSpanComparison(keys_a, keys_o, partitionSize, comparer);
				return;
			}
			if (depthLimit == 0) {
				ArraySort.heapSortIntSpanComparison(keys_a, keys_o, partitionSize, comparer);
				return;
			}
			depthLimit--;
			int p = ArraySort.pickPivotAndPartitionIntSpanComparison(keys_a, keys_o, partitionSize, comparer);
			ArraySort.introSortIntSpanIntComparison(keys_a, keys_o + (p + 1), partitionSize - (p + 1), depthLimit, comparer);
			partitionSize = p;
		}
	}

	static int pickPivotAndPartitionIntSpanComparison(Int32List keys_a, int keys_o, int keys_n, int Function(int, int) comparer) {
		int hi = keys_n - 1;
		int middle = hi >> 1;
		ArraySort.swapIfGreaterIntSpanComparisonIntInt(keys_a, keys_o, keys_n, comparer, 0, middle);
		ArraySort.swapIfGreaterIntSpanComparisonIntInt(keys_a, keys_o, keys_n, comparer, 0, hi);
		ArraySort.swapIfGreaterIntSpanComparisonIntInt(keys_a, keys_o, keys_n, comparer, middle, hi);
		int pivot = keys_a[keys_o + middle];
		ArraySort.swapIntSpanIntInt(keys_a, keys_o, keys_n, middle, hi - 1);
		int left = 0;
		int right = hi - 1;
		while (left < right) {
			while (left < (hi - 1)) {
				left++;
				if (!(comparer(keys_a[keys_o + left], pivot) < 0)) {
					break;
				}
			}
			while (right > 0) {
				right--;
				if (!(comparer(pivot, keys_a[keys_o + right]) < 0)) {
					break;
				}
			}
			if (left >= right) {
				break;
			}
			ArraySort.swapIntSpanIntInt(keys_a, keys_o, keys_n, left, right);
		}
		if (left != (hi - 1)) {
			ArraySort.swapIntSpanIntInt(keys_a, keys_o, keys_n, left, hi - 1);
		}
		return left;
	}

	static void heapSortIntSpanComparison(Int32List keys_a, int keys_o, int keys_n, int Function(int, int) comparer) {
		int n = keys_n;
		for (int i = n >> 1; i >= 1; i--) {
			ArraySort.downHeapIntSpanIntIntComparison(keys_a, keys_o, keys_n, i, n, comparer);
		}
		for (int i = n; i > 1; i--) {
			ArraySort.swapIntSpanIntInt(keys_a, keys_o, keys_n, 0, i - 1);
			ArraySort.downHeapIntSpanIntIntComparison(keys_a, keys_o, keys_n, 1, i - 1, comparer);
		}
	}

	static void downHeapIntSpanIntIntComparison(Int32List keys_a, int keys_o, int keys_n, int i, int n, int Function(int, int) comparer) {
		int d = keys_a[keys_o + (i - 1)];
		while (i <= (n >> 1)) {
			int child = 2 * i;
			if ((child < n) && (comparer(keys_a[keys_o + (child - 1)], keys_a[keys_o + child]) < 0)) {
				child++;
			}
			if (!(comparer(d, keys_a[keys_o + (child - 1)]) < 0)) {
				break;
			}
			keys_a[keys_o + (i - 1)] = keys_a[keys_o + (child - 1)];
			i = child;
		}
		keys_a[keys_o + (i - 1)] = d;
	}

	static void insertionSortIntSpanComparison(Int32List keys_a, int keys_o, int keys_n, int Function(int, int) comparer) {
		for (int i = 0; i < (keys_n - 1); i++) {
			int t = keys_a[keys_o + (i + 1)];
			int j = i;
			while ((j >= 0) && (comparer(t, keys_a[keys_o + j]) < 0)) {
				keys_a[keys_o + (j + 1)] = keys_a[keys_o + j];
				j--;
			}
			keys_a[keys_o + (j + 1)] = t;
		}
	}

	static void swapIfGreaterIntSpanComparisonIntInt(Int32List keys_a, int keys_o, int keys_n, int Function(int, int) comparer, int i, int j) {
		if (comparer(keys_a[keys_o + i], keys_a[keys_o + j]) > 0) {
			ArraySort.swapIntSpanIntInt(keys_a, keys_o, keys_n, i, j);
		}
	}

	static void introSortTSpanIntComparison<T>(List<T?> keys_a, int keys_o, int keys_n, int depthLimit, int Function(T, T) comparer) {
		int partitionSize = keys_n;
		while (partitionSize > 1) {
			if (partitionSize <= 16) {
				if (partitionSize == 2) {
					ArraySort.swapIfGreaterTSpanComparisonIntInt<T>(keys_a, keys_o, keys_n, comparer, 0, 1);
					return;
				}
				if (partitionSize == 3) {
					ArraySort.swapIfGreaterTSpanComparisonIntInt<T>(keys_a, keys_o, keys_n, comparer, 0, 1);
					ArraySort.swapIfGreaterTSpanComparisonIntInt<T>(keys_a, keys_o, keys_n, comparer, 0, 2);
					ArraySort.swapIfGreaterTSpanComparisonIntInt<T>(keys_a, keys_o, keys_n, comparer, 1, 2);
					return;
				}
				ArraySort.insertionSortTSpanComparison<T>(keys_a, keys_o, partitionSize, comparer);
				return;
			}
			if (depthLimit == 0) {
				ArraySort.heapSortTSpanComparison<T>(keys_a, keys_o, partitionSize, comparer);
				return;
			}
			depthLimit--;
			int p = ArraySort.pickPivotAndPartitionTSpanComparison<T>(keys_a, keys_o, partitionSize, comparer);
			ArraySort.introSortTSpanIntComparison<T>(keys_a, keys_o + (p + 1), partitionSize - (p + 1), depthLimit, comparer);
			partitionSize = p;
		}
	}

	static int pickPivotAndPartitionTSpanComparison<T>(List<T?> keys_a, int keys_o, int keys_n, int Function(T, T) comparer) {
		int hi = keys_n - 1;
		int middle = hi >> 1;
		ArraySort.swapIfGreaterTSpanComparisonIntInt<T>(keys_a, keys_o, keys_n, comparer, 0, middle);
		ArraySort.swapIfGreaterTSpanComparisonIntInt<T>(keys_a, keys_o, keys_n, comparer, 0, hi);
		ArraySort.swapIfGreaterTSpanComparisonIntInt<T>(keys_a, keys_o, keys_n, comparer, middle, hi);
		T pivot = (keys_a[keys_o + middle] as T);
		ArraySort.swapTSpanIntInt<T>(keys_a, keys_o, keys_n, middle, hi - 1);
		int left = 0;
		int right = hi - 1;
		while (left < right) {
			while (left < (hi - 1)) {
				left++;
				if (!(comparer((keys_a[keys_o + left] as T), pivot) < 0)) {
					break;
				}
			}
			while (right > 0) {
				right--;
				if (!(comparer(pivot, (keys_a[keys_o + right] as T)) < 0)) {
					break;
				}
			}
			if (left >= right) {
				break;
			}
			ArraySort.swapTSpanIntInt<T>(keys_a, keys_o, keys_n, left, right);
		}
		if (left != (hi - 1)) {
			ArraySort.swapTSpanIntInt<T>(keys_a, keys_o, keys_n, left, hi - 1);
		}
		return left;
	}

	static void heapSortTSpanComparison<T>(List<T?> keys_a, int keys_o, int keys_n, int Function(T, T) comparer) {
		int n = keys_n;
		for (int i = n >> 1; i >= 1; i--) {
			ArraySort.downHeapTSpanIntIntComparison<T>(keys_a, keys_o, keys_n, i, n, comparer);
		}
		for (int i = n; i > 1; i--) {
			ArraySort.swapTSpanIntInt<T>(keys_a, keys_o, keys_n, 0, i - 1);
			ArraySort.downHeapTSpanIntIntComparison<T>(keys_a, keys_o, keys_n, 1, i - 1, comparer);
		}
	}

	static void downHeapTSpanIntIntComparison<T>(List<T?> keys_a, int keys_o, int keys_n, int i, int n, int Function(T, T) comparer) {
		T d = (keys_a[keys_o + (i - 1)] as T);
		while (i <= (n >> 1)) {
			int child = 2 * i;
			if ((child < n) && (comparer((keys_a[keys_o + (child - 1)] as T), (keys_a[keys_o + child] as T)) < 0)) {
				child++;
			}
			if (!(comparer(d, (keys_a[keys_o + (child - 1)] as T)) < 0)) {
				break;
			}
			keys_a[keys_o + (i - 1)] = (keys_a[keys_o + (child - 1)] as T);
			i = child;
		}
		keys_a[keys_o + (i - 1)] = d;
	}

	static void insertionSortTSpanComparison<T>(List<T?> keys_a, int keys_o, int keys_n, int Function(T, T) comparer) {
		for (int i = 0; i < (keys_n - 1); i++) {
			T t = (keys_a[keys_o + (i + 1)] as T);
			int j = i;
			while ((j >= 0) && (comparer(t, (keys_a[keys_o + j] as T)) < 0)) {
				keys_a[keys_o + (j + 1)] = (keys_a[keys_o + j] as T);
				j--;
			}
			keys_a[keys_o + (j + 1)] = t;
		}
	}

	static void swapIfGreaterTSpanComparisonIntInt<T>(List<T?> keys_a, int keys_o, int keys_n, int Function(T, T) comparer, int i, int j) {
		if (comparer((keys_a[keys_o + i] as T), (keys_a[keys_o + j] as T)) > 0) {
			ArraySort.swapTSpanIntInt<T>(keys_a, keys_o, keys_n, i, j);
		}
	}

	static void swapTSpanIntInt<T>(List<T?> keys_a, int keys_o, int keys_n, int i, int j) {
		T t = (keys_a[keys_o + i] as T);
		keys_a[keys_o + i] = (keys_a[keys_o + j] as T);
		keys_a[keys_o + j] = t;
	}

	static void introSortDoubleSpanIntSpanInt(Float64List keys_a, int keys_o, int keys_n, Int32List items_a, int items_o, int items_n, int depthLimit) {
		int partitionSize = keys_n;
		while (partitionSize > 1) {
			if (partitionSize <= 16) {
				if (partitionSize == 2) {
					ArraySort.swapIfGreaterDoubleSpanIntSpanIntInt(keys_a, keys_o, keys_n, items_a, items_o, items_n, 0, 1);
					return;
				}
				if (partitionSize == 3) {
					ArraySort.swapIfGreaterDoubleSpanIntSpanIntInt(keys_a, keys_o, keys_n, items_a, items_o, items_n, 0, 1);
					ArraySort.swapIfGreaterDoubleSpanIntSpanIntInt(keys_a, keys_o, keys_n, items_a, items_o, items_n, 0, 2);
					ArraySort.swapIfGreaterDoubleSpanIntSpanIntInt(keys_a, keys_o, keys_n, items_a, items_o, items_n, 1, 2);
					return;
				}
				ArraySort.insertionSortDoubleSpanIntSpan(keys_a, keys_o, partitionSize, items_a, items_o, partitionSize);
				return;
			}
			if (depthLimit == 0) {
				ArraySort.heapSortDoubleSpanIntSpan(keys_a, keys_o, partitionSize, items_a, items_o, partitionSize);
				return;
			}
			depthLimit--;
			int p = ArraySort.pickPivotAndPartitionDoubleSpanIntSpan(keys_a, keys_o, partitionSize, items_a, items_o, partitionSize);
			ArraySort.introSortDoubleSpanIntSpanInt(keys_a, keys_o + (p + 1), partitionSize - (p + 1), items_a, items_o + (p + 1), partitionSize - (p + 1), depthLimit);
			partitionSize = p;
		}
	}

	static int pickPivotAndPartitionDoubleSpanIntSpan(Float64List keys_a, int keys_o, int keys_n, Int32List items_a, int items_o, int items_n) {
		int hi = keys_n - 1;
		int middle = hi >> 1;
		ArraySort.swapIfGreaterDoubleSpanIntSpanIntInt(keys_a, keys_o, keys_n, items_a, items_o, items_n, 0, middle);
		ArraySort.swapIfGreaterDoubleSpanIntSpanIntInt(keys_a, keys_o, keys_n, items_a, items_o, items_n, 0, hi);
		ArraySort.swapIfGreaterDoubleSpanIntSpanIntInt(keys_a, keys_o, keys_n, items_a, items_o, items_n, middle, hi);
		double pivot = keys_a[keys_o + middle];
		ArraySort.swapDoubleSpanIntSpanIntInt(keys_a, keys_o, keys_n, items_a, items_o, items_n, middle, hi - 1);
		int left = 0;
		int right = hi - 1;
		while (left < right) {
			while (left < (hi - 1)) {
				left++;
				if (!(pivot > keys_a[keys_o + left])) {
					break;
				}
			}
			while (right > 0) {
				right--;
				if (!(pivot < keys_a[keys_o + right])) {
					break;
				}
			}
			if (left >= right) {
				break;
			}
			ArraySort.swapDoubleSpanIntSpanIntInt(keys_a, keys_o, keys_n, items_a, items_o, items_n, left, right);
		}
		if (left != (hi - 1)) {
			ArraySort.swapDoubleSpanIntSpanIntInt(keys_a, keys_o, keys_n, items_a, items_o, items_n, left, hi - 1);
		}
		return left;
	}

	static void heapSortDoubleSpanIntSpan(Float64List keys_a, int keys_o, int keys_n, Int32List items_a, int items_o, int items_n) {
		int n = keys_n;
		for (int i = n >> 1; i >= 1; i--) {
			ArraySort.downHeapDoubleSpanIntSpanIntInt(keys_a, keys_o, keys_n, items_a, items_o, items_n, i, n);
		}
		for (int i = n; i > 1; i--) {
			ArraySort.swapDoubleSpanIntSpanIntInt(keys_a, keys_o, keys_n, items_a, items_o, items_n, 0, i - 1);
			ArraySort.downHeapDoubleSpanIntSpanIntInt(keys_a, keys_o, keys_n, items_a, items_o, items_n, 1, i - 1);
		}
	}

	static void downHeapDoubleSpanIntSpanIntInt(Float64List keys_a, int keys_o, int keys_n, Int32List items_a, int items_o, int items_n, int i, int n) {
		double d = keys_a[keys_o + (i - 1)];
		int dItem = items_a[items_o + (i - 1)];
		while (i <= (n >> 1)) {
			int child = 2 * i;
			if ((child < n) && (keys_a[keys_o + (child - 1)] < keys_a[keys_o + child])) {
				child++;
			}
			if (!(d < keys_a[keys_o + (child - 1)])) {
				break;
			}
			keys_a[keys_o + (i - 1)] = keys_a[keys_o + (child - 1)];
			items_a[items_o + (i - 1)] = items_a[items_o + (child - 1)];
			i = child;
		}
		keys_a[keys_o + (i - 1)] = d;
		items_a[items_o + (i - 1)] = dItem;
	}

	static void insertionSortDoubleSpanIntSpan(Float64List keys_a, int keys_o, int keys_n, Int32List items_a, int items_o, int items_n) {
		for (int i = 0; i < (keys_n - 1); i++) {
			double t = keys_a[keys_o + (i + 1)];
			int tItem = items_a[items_o + (i + 1)];
			int j = i;
			while ((j >= 0) && (t < keys_a[keys_o + j])) {
				keys_a[keys_o + (j + 1)] = keys_a[keys_o + j];
				items_a[items_o + (j + 1)] = items_a[items_o + j];
				j--;
			}
			keys_a[keys_o + (j + 1)] = t;
			items_a[items_o + (j + 1)] = tItem;
		}
	}

	static void swapIfGreaterDoubleSpanIntSpanIntInt(Float64List keys_a, int keys_o, int keys_n, Int32List items_a, int items_o, int items_n, int i, int j) {
		if (keys_a[keys_o + i] > keys_a[keys_o + j]) {
			ArraySort.swapDoubleSpanIntSpanIntInt(keys_a, keys_o, keys_n, items_a, items_o, items_n, i, j);
		}
	}

	static void swapDoubleSpanIntSpanIntInt(Float64List keys_a, int keys_o, int keys_n, Int32List items_a, int items_o, int items_n, int i, int j) {
		double t = keys_a[keys_o + i];
		keys_a[keys_o + i] = keys_a[keys_o + j];
		keys_a[keys_o + j] = t;
		int item = items_a[items_o + i];
		items_a[items_o + i] = items_a[items_o + j];
		items_a[items_o + j] = item;
	}

	static void introSortLongSpanIntSpanInt(List<int> keys_a, int keys_o, int keys_n, Int32List items_a, int items_o, int items_n, int depthLimit) {
		int partitionSize = keys_n;
		while (partitionSize > 1) {
			if (partitionSize <= 16) {
				if (partitionSize == 2) {
					ArraySort.swapIfGreaterLongSpanIntSpanIntInt(keys_a, keys_o, keys_n, items_a, items_o, items_n, 0, 1);
					return;
				}
				if (partitionSize == 3) {
					ArraySort.swapIfGreaterLongSpanIntSpanIntInt(keys_a, keys_o, keys_n, items_a, items_o, items_n, 0, 1);
					ArraySort.swapIfGreaterLongSpanIntSpanIntInt(keys_a, keys_o, keys_n, items_a, items_o, items_n, 0, 2);
					ArraySort.swapIfGreaterLongSpanIntSpanIntInt(keys_a, keys_o, keys_n, items_a, items_o, items_n, 1, 2);
					return;
				}
				ArraySort.insertionSortLongSpanIntSpan(keys_a, keys_o, partitionSize, items_a, items_o, partitionSize);
				return;
			}
			if (depthLimit == 0) {
				ArraySort.heapSortLongSpanIntSpan(keys_a, keys_o, partitionSize, items_a, items_o, partitionSize);
				return;
			}
			depthLimit--;
			int p = ArraySort.pickPivotAndPartitionLongSpanIntSpan(keys_a, keys_o, partitionSize, items_a, items_o, partitionSize);
			ArraySort.introSortLongSpanIntSpanInt(keys_a, keys_o + (p + 1), partitionSize - (p + 1), items_a, items_o + (p + 1), partitionSize - (p + 1), depthLimit);
			partitionSize = p;
		}
	}

	static int pickPivotAndPartitionLongSpanIntSpan(List<int> keys_a, int keys_o, int keys_n, Int32List items_a, int items_o, int items_n) {
		int hi = keys_n - 1;
		int middle = hi >> 1;
		ArraySort.swapIfGreaterLongSpanIntSpanIntInt(keys_a, keys_o, keys_n, items_a, items_o, items_n, 0, middle);
		ArraySort.swapIfGreaterLongSpanIntSpanIntInt(keys_a, keys_o, keys_n, items_a, items_o, items_n, 0, hi);
		ArraySort.swapIfGreaterLongSpanIntSpanIntInt(keys_a, keys_o, keys_n, items_a, items_o, items_n, middle, hi);
		int pivot = keys_a[keys_o + middle];
		ArraySort.swapLongSpanIntSpanIntInt(keys_a, keys_o, keys_n, items_a, items_o, items_n, middle, hi - 1);
		int left = 0;
		int right = hi - 1;
		while (left < right) {
			while (left < (hi - 1)) {
				left++;
				if (!(pivot > keys_a[keys_o + left])) {
					break;
				}
			}
			while (right > 0) {
				right--;
				if (!(pivot < keys_a[keys_o + right])) {
					break;
				}
			}
			if (left >= right) {
				break;
			}
			ArraySort.swapLongSpanIntSpanIntInt(keys_a, keys_o, keys_n, items_a, items_o, items_n, left, right);
		}
		if (left != (hi - 1)) {
			ArraySort.swapLongSpanIntSpanIntInt(keys_a, keys_o, keys_n, items_a, items_o, items_n, left, hi - 1);
		}
		return left;
	}

	static void heapSortLongSpanIntSpan(List<int> keys_a, int keys_o, int keys_n, Int32List items_a, int items_o, int items_n) {
		int n = keys_n;
		for (int i = n >> 1; i >= 1; i--) {
			ArraySort.downHeapLongSpanIntSpanIntInt(keys_a, keys_o, keys_n, items_a, items_o, items_n, i, n);
		}
		for (int i = n; i > 1; i--) {
			ArraySort.swapLongSpanIntSpanIntInt(keys_a, keys_o, keys_n, items_a, items_o, items_n, 0, i - 1);
			ArraySort.downHeapLongSpanIntSpanIntInt(keys_a, keys_o, keys_n, items_a, items_o, items_n, 1, i - 1);
		}
	}

	static void downHeapLongSpanIntSpanIntInt(List<int> keys_a, int keys_o, int keys_n, Int32List items_a, int items_o, int items_n, int i, int n) {
		int d = keys_a[keys_o + (i - 1)];
		int dItem = items_a[items_o + (i - 1)];
		while (i <= (n >> 1)) {
			int child = 2 * i;
			if ((child < n) && (keys_a[keys_o + (child - 1)] < keys_a[keys_o + child])) {
				child++;
			}
			if (!(d < keys_a[keys_o + (child - 1)])) {
				break;
			}
			keys_a[keys_o + (i - 1)] = keys_a[keys_o + (child - 1)];
			items_a[items_o + (i - 1)] = items_a[items_o + (child - 1)];
			i = child;
		}
		keys_a[keys_o + (i - 1)] = d;
		items_a[items_o + (i - 1)] = dItem;
	}

	static void insertionSortLongSpanIntSpan(List<int> keys_a, int keys_o, int keys_n, Int32List items_a, int items_o, int items_n) {
		for (int i = 0; i < (keys_n - 1); i++) {
			int t = keys_a[keys_o + (i + 1)];
			int tItem = items_a[items_o + (i + 1)];
			int j = i;
			while ((j >= 0) && (t < keys_a[keys_o + j])) {
				keys_a[keys_o + (j + 1)] = keys_a[keys_o + j];
				items_a[items_o + (j + 1)] = items_a[items_o + j];
				j--;
			}
			keys_a[keys_o + (j + 1)] = t;
			items_a[items_o + (j + 1)] = tItem;
		}
	}

	static void swapIfGreaterLongSpanIntSpanIntInt(List<int> keys_a, int keys_o, int keys_n, Int32List items_a, int items_o, int items_n, int i, int j) {
		if (keys_a[keys_o + i] > keys_a[keys_o + j]) {
			ArraySort.swapLongSpanIntSpanIntInt(keys_a, keys_o, keys_n, items_a, items_o, items_n, i, j);
		}
	}

	static void swapLongSpanIntSpanIntInt(List<int> keys_a, int keys_o, int keys_n, Int32List items_a, int items_o, int items_n, int i, int j) {
		int t = keys_a[keys_o + i];
		keys_a[keys_o + i] = keys_a[keys_o + j];
		keys_a[keys_o + j] = t;
		int item = items_a[items_o + i];
		items_a[items_o + i] = items_a[items_o + j];
		items_a[items_o + j] = item;
	}

	static void sortLongSpan(List<int> keys_a, int keys_o, int keys_n) {
		if (keys_n > 1) {
			ArraySort.introSortLongSpanInt(keys_a, keys_o, keys_n, 2 * (ArraySort.log2(keys_n) + 1));
		}
	}

	static void introSortLongSpanInt(List<int> keys_a, int keys_o, int keys_n, int depthLimit) {
		int partitionSize = keys_n;
		while (partitionSize > 1) {
			if (partitionSize <= 16) {
				if (partitionSize == 2) {
					ArraySort.swapIfGreaterLongSpanIntInt(keys_a, keys_o, keys_n, 0, 1);
					return;
				}
				if (partitionSize == 3) {
					ArraySort.swapIfGreaterLongSpanIntInt(keys_a, keys_o, keys_n, 0, 1);
					ArraySort.swapIfGreaterLongSpanIntInt(keys_a, keys_o, keys_n, 0, 2);
					ArraySort.swapIfGreaterLongSpanIntInt(keys_a, keys_o, keys_n, 1, 2);
					return;
				}
				ArraySort.insertionSortLongSpan(keys_a, keys_o, partitionSize);
				return;
			}
			if (depthLimit == 0) {
				ArraySort.heapSortLongSpan(keys_a, keys_o, partitionSize);
				return;
			}
			depthLimit--;
			int p = ArraySort.pickPivotAndPartitionLongSpan(keys_a, keys_o, partitionSize);
			ArraySort.introSortLongSpanInt(keys_a, keys_o + (p + 1), partitionSize - (p + 1), depthLimit);
			partitionSize = p;
		}
	}

	static int pickPivotAndPartitionLongSpan(List<int> keys_a, int keys_o, int keys_n) {
		int last = keys_n - 1;
		int middle = (keys_n - 1) >> 1;
		ArraySort.swapIfGreaterLongSpanIntInt(keys_a, keys_o, keys_n, 0, middle);
		ArraySort.swapIfGreaterLongSpanIntInt(keys_a, keys_o, keys_n, 0, last);
		ArraySort.swapIfGreaterLongSpanIntInt(keys_a, keys_o, keys_n, middle, last);
		int nextToLast = keys_n - 2;
		int pivot = keys_a[keys_o + middle];
		ArraySort.swapLongSpanIntInt(keys_a, keys_o, keys_n, middle, nextToLast);
		int left = 0;
		int right = nextToLast;
		while (left < right) {
			while (left < nextToLast) {
				left++;
				if (!(pivot > keys_a[keys_o + left])) {
					break;
				}
			}
			while (right > 0) {
				right--;
				if (!(pivot < keys_a[keys_o + right])) {
					break;
				}
			}
			if (left >= right) {
				break;
			}
			ArraySort.swapLongSpanIntInt(keys_a, keys_o, keys_n, left, right);
		}
		if (left != nextToLast) {
			ArraySort.swapLongSpanIntInt(keys_a, keys_o, keys_n, left, nextToLast);
		}
		return left;
	}

	static void heapSortLongSpan(List<int> keys_a, int keys_o, int keys_n) {
		int n = keys_n;
		for (int i = n >> 1; i >= 1; i--) {
			ArraySort.downHeapLongSpanIntInt(keys_a, keys_o, keys_n, i, n);
		}
		for (int i = n; i > 1; i--) {
			ArraySort.swapLongSpanIntInt(keys_a, keys_o, keys_n, 0, i - 1);
			ArraySort.downHeapLongSpanIntInt(keys_a, keys_o, keys_n, 1, i - 1);
		}
	}

	static void downHeapLongSpanIntInt(List<int> keys_a, int keys_o, int keys_n, int i, int n) {
		int d = keys_a[keys_o + (i - 1)];
		while (i <= (n >> 1)) {
			int child = 2 * i;
			if ((child < n) && (keys_a[keys_o + (child - 1)] < keys_a[keys_o + child])) {
				child++;
			}
			if (!(d < keys_a[keys_o + (child - 1)])) {
				break;
			}
			keys_a[keys_o + (i - 1)] = keys_a[keys_o + (child - 1)];
			i = child;
		}
		keys_a[keys_o + (i - 1)] = d;
	}

	static void insertionSortLongSpan(List<int> keys_a, int keys_o, int keys_n) {
		for (int i = 0; i < (keys_n - 1); i++) {
			int t = keys_a[keys_o + (i + 1)];
			int j = i;
			while ((j >= 0) && (t < keys_a[keys_o + j])) {
				keys_a[keys_o + (j + 1)] = keys_a[keys_o + j];
				j--;
			}
			keys_a[keys_o + (j + 1)] = t;
		}
	}

	static void swapIfGreaterLongSpanIntInt(List<int> keys_a, int keys_o, int keys_n, int i, int j) {
		if (keys_a[keys_o + i] > keys_a[keys_o + j]) {
			ArraySort.swapLongSpanIntInt(keys_a, keys_o, keys_n, i, j);
		}
	}

	static void swapLongSpanIntInt(List<int> keys_a, int keys_o, int keys_n, int i, int j) {
		int t = keys_a[keys_o + i];
		keys_a[keys_o + i] = keys_a[keys_o + j];
		keys_a[keys_o + j] = t;
	}
}
