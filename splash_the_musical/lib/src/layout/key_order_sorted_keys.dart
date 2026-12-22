// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class KeyOrderSortedKeys {
	List<int> Indexes = List<int>.of([], growable: false);
	Int32List Keys = Int32List.fromList([]);
	List<int> AddedIndexes = List<int>.of([], growable: false);
	Int32List AddedKeys = Int32List.fromList([]);
	int Count = 0;
	int Through = 0;
	bool Stale = true;

	void clear() {
		this.Count = 0;
		this.Through = 0;
		this.Stale = false;
	}
}
