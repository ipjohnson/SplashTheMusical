// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set

import 'dart:typed_data';

abstract final class ListMembers {

	static T? find<T>(List<T> list, bool Function(T) match) {
		int count = list.length;
		for (int i = 0; i < count; i++) {
			if (match(list[i])) {
				return list[i];
			}
		}
		return null;
	}

	static T? findLast<T>(List<T> list, bool Function(T) match) {
		for (int i = list.length - 1; i >= 0; i--) {
			if (match(list[i])) {
				return list[i];
			}
		}
		return null;
	}

	static int findIndex<T>(List<T> list, bool Function(T) match) {
		int count = list.length;
		for (int i = 0; i < count; i++) {
			if (match(list[i])) {
				return i;
			}
		}
		return -1;
	}

	static int findLastIndex<T>(List<T> list, bool Function(T) match) {
		for (int i = list.length - 1; i >= 0; i--) {
			if (match(list[i])) {
				return i;
			}
		}
		return -1;
	}

	static T findOr<T>(List<T> list, bool Function(T) match, T none) {
		int count = list.length;
		for (int i = 0; i < count; i++) {
			if (match(list[i])) {
				return list[i];
			}
		}
		return none;
	}

	static T findLastOr<T>(List<T> list, bool Function(T) match, T none) {
		for (int i = list.length - 1; i >= 0; i--) {
			if (match(list[i])) {
				return list[i];
			}
		}
		return none;
	}

	static void forEach<T>(List<T> list, void Function(T) action) {
		int count = list.length;
		for (int i = 0; i < count; i++) {
			action(list[i]);
			if (list.length != count) {
				throw StateError("The list was changed while ForEach ran over it.");
			}
		}
	}

	static int indexOfDouble(List<double> list, double value) {
		int count = list.length;
		for (int i = 0; i < count; i++) {
			double item = list[i];
			if ((item == value) || (item.isNaN && value.isNaN)) {
				return i;
			}
		}
		return -1;
	}

	static bool removeDouble(List<double> list, double value) {
		int index = ListMembers.indexOfDouble(list, value);
		if (index < 0) {
			return false;
		}
		list.removeAt(index);
		return true;
	}

	static Uint16List toCharArray(List<int> list) {
		Uint16List array = Uint16List(list.length);
		for (int i = 0; i < array.length; i++) {
			array[i] = list[i];
		}
		return array;
	}

	static List<bool> toBoolArray(List<bool> list) {
		List<bool> array = List<bool>.filled(list.length, false);
		for (int i = 0; i < array.length; i++) {
			array[i] = list[i];
		}
		return array;
	}

	static List<int> toLongArray(List<int> list) {
		List<int> array = List<int>.filled(list.length, 0);
		for (int i = 0; i < array.length; i++) {
			array[i] = list[i];
		}
		return array;
	}

	static bool remove<T>(List<T> list, T item) {
		int index = list.indexOf(item);
		if (index < 0) {
			return false;
		}
		list.removeAt(index);
		return true;
	}

	static int removeAll<T>(List<T> list, bool Function(T) match) {
		int count = list.length;
		int kept = 0;
		for (int i = 0; i < count; i++) {
			T item = list[i];
			if (match(item)) {
				continue;
			}
			list[kept] = item;
			kept++;
		}
		ListMembers.removeRange<T>(list, kept, count - kept);
		return count - kept;
	}

	static List<T> getRange<T>(List<T> list, int index, int count) {
		ListMembers.checkRange<T>(list, index, count);
		List<T> range = <T>[];
		for (int i = 0; i < count; i++) {
			range.add(list[index + i]);
		}
		return range;
	}

	static void removeRange<T>(List<T> list, int index, int count) {
		ListMembers.checkRange<T>(list, index, count);
		int end = list.length;
		for (int i = index + count; i < end; i++) {
			list[i - count] = list[i];
		}
		for (int i = 0; i < count; i++) {
			list.removeAt((end - 1) - i);
		}
	}

	static void insertRange<T>(List<T> list, int index, List<T> collection) {
		if ((index < 0) || (index > list.length)) {
			throw ArgumentError("ArgumentOutOfRangeException: index");
		}
		List<T> items = List.of(collection);
		int count = items.length;
		int end = list.length;
		for (int i = 0; i < count; i++) {
			list.add(items[i]);
		}
		for (int i = end - 1; i >= index; i--) {
			list[i + count] = list[i];
		}
		for (int i = 0; i < count; i++) {
			list[index + i] = items[i];
		}
	}

	static void reverse<T>(List<T> list, int index, int count) {
		ListMembers.checkRange<T>(list, index, count);
		int low = index;
		int high = (index + count) - 1;
		while (low < high) {
			T item = list[low];
			list[low] = list[high];
			list[high] = item;
			low++;
			high--;
		}
	}

	static int setCapacity<T>(List<T> list, int capacity) {
		if (capacity < list.length) {
			throw ArgumentError("ArgumentOutOfRangeException: capacity");
		}
		return capacity;
	}

	static void checkRange<T>(List<T> list, int index, int count) {
		if (index < 0) {
			throw ArgumentError("ArgumentOutOfRangeException: index");
		}
		if (count < 0) {
			throw ArgumentError("ArgumentOutOfRangeException: count");
		}
		if ((list.length - index) < count) {
			throw ArgumentError("The index and the count give no range of the list.");
		}
	}
}
