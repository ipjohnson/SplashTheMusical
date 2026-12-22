// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

abstract final class DreadSort {

	static void sort(Int32List blocks, Float64List keys, int count, bool byBlock) {
		if (count > 1) {
			DreadSort.introSort(blocks, keys, 0, count, 2 * (DreadSort.log2(count) + 1), byBlock);
		}
	}

	static int log2(int value) {
		int log = 0;
		while (value > 1) {
			value >>= 1;
			log++;
		}
		return log;
	}

	static int compare(double keyA, int blockA, double keyB, int blockB, bool byBlock) {
		int c = NumberCompare.compareToDoubleDouble(keyA, keyB);
		return ((c != 0) || (!byBlock)) ? c : blockA.compareTo(blockB);
	}

	static void introSort(Int32List blocks, Float64List keys, int lo, int size, int depthLimit, bool byBlock) {
		int partitionSize = size;
		while (partitionSize > 1) {
			if (partitionSize <= 16) {
				if (partitionSize == 2) {
					DreadSort.swapIfGreater(blocks, keys, lo, lo + 1, byBlock);
					return;
				}
				if (partitionSize == 3) {
					DreadSort.swapIfGreater(blocks, keys, lo, lo + 1, byBlock);
					DreadSort.swapIfGreater(blocks, keys, lo, lo + 2, byBlock);
					DreadSort.swapIfGreater(blocks, keys, lo + 1, lo + 2, byBlock);
					return;
				}
				DreadSort.insertionSort(blocks, keys, lo, partitionSize, byBlock);
				return;
			}
			if (depthLimit == 0) {
				DreadSort.heapSort(blocks, keys, lo, partitionSize, byBlock);
				return;
			}
			depthLimit--;
			int p = DreadSort.pickPivotAndPartition(blocks, keys, lo, partitionSize, byBlock);
			DreadSort.introSort(blocks, keys, (lo + p) + 1, partitionSize - (p + 1), depthLimit, byBlock);
			partitionSize = p;
		}
	}

	static int pickPivotAndPartition(Int32List blocks, Float64List keys, int lo, int size, bool byBlock) {
		int hi = size - 1;
		int middle = hi >> 1;
		DreadSort.swapIfGreater(blocks, keys, lo, lo + middle, byBlock);
		DreadSort.swapIfGreater(blocks, keys, lo, lo + hi, byBlock);
		DreadSort.swapIfGreater(blocks, keys, lo + middle, lo + hi, byBlock);
		double pivotKey = keys[lo + middle];
		int pivotBlock = blocks[lo + middle];
		DreadSort.swap(blocks, keys, lo + middle, (lo + hi) - 1);
		int left = 0;
		int right = hi - 1;
		while (left < right) {
			while (true) {
				left++;
				if (DreadSort.compare(keys[lo + left], blocks[lo + left], pivotKey, pivotBlock, byBlock) >= 0) {
					break;
				}
			}
			while (true) {
				right--;
				if (DreadSort.compare(pivotKey, pivotBlock, keys[lo + right], blocks[lo + right], byBlock) >= 0) {
					break;
				}
			}
			if (left >= right) {
				break;
			}
			DreadSort.swap(blocks, keys, lo + left, lo + right);
		}
		if (left != (hi - 1)) {
			DreadSort.swap(blocks, keys, lo + left, (lo + hi) - 1);
		}
		return left;
	}

	static void heapSort(Int32List blocks, Float64List keys, int lo, int n, bool byBlock) {
		for (int i = n >> 1; i >= 1; i--) {
			DreadSort.downHeap(blocks, keys, lo, i, n, byBlock);
		}
		for (int i = n; i > 1; i--) {
			DreadSort.swap(blocks, keys, lo, (lo + i) - 1);
			DreadSort.downHeap(blocks, keys, lo, 1, i - 1, byBlock);
		}
	}

	static void downHeap(Int32List blocks, Float64List keys, int lo, int i, int n, bool byBlock) {
		double key = keys[(lo + i) - 1];
		int block = blocks[(lo + i) - 1];
		while (i <= (n >> 1)) {
			int child = 2 * i;
			if ((child < n) && (DreadSort.compare(keys[(lo + child) - 1], blocks[(lo + child) - 1], keys[lo + child], blocks[lo + child], byBlock) < 0)) {
				child++;
			}
			if (DreadSort.compare(key, block, keys[(lo + child) - 1], blocks[(lo + child) - 1], byBlock) >= 0) {
				break;
			}
			keys[(lo + i) - 1] = keys[(lo + child) - 1];
			blocks[(lo + i) - 1] = blocks[(lo + child) - 1];
			i = child;
		}
		keys[(lo + i) - 1] = key;
		blocks[(lo + i) - 1] = block;
	}

	static void insertionSort(Int32List blocks, Float64List keys, int lo, int size, bool byBlock) {
		for (int i = 0; i < (size - 1); i++) {
			double key = keys[(lo + i) + 1];
			int block = blocks[(lo + i) + 1];
			int j = i;
			while ((j >= 0) && (DreadSort.compare(key, block, keys[lo + j], blocks[lo + j], byBlock) < 0)) {
				keys[(lo + j) + 1] = keys[lo + j];
				blocks[(lo + j) + 1] = blocks[lo + j];
				j--;
			}
			keys[(lo + j) + 1] = key;
			blocks[(lo + j) + 1] = block;
		}
	}

	static void swapIfGreater(Int32List blocks, Float64List keys, int i, int j, bool byBlock) {
		if (DreadSort.compare(keys[i], blocks[i], keys[j], blocks[j], byBlock) > 0) {
			DreadSort.swap(blocks, keys, i, j);
		}
	}

	static void swap(Int32List blocks, Float64List keys, int i, int j) {
		double key = keys[i];
		keys[i] = keys[j];
		keys[j] = key;
		int block = blocks[i];
		blocks[i] = blocks[j];
		blocks[j] = block;
	}
}
