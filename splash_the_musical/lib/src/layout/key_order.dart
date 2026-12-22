// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class KeyOrder {
	static const int LookupThreshold = 16;
	static const int StackSorted = 16;
	static const int StackMerged = 64;
	Int32List _keys = Int32List.fromList([]);
	List<int> _indexes = List<int>.of([], growable: false);
	Int32List _counts = Int32List.fromList([]);
	int _length = 0;
	int _live = 0;
	int _indexed = 0;
	Map<int, int>? _positions = null;
	Int32List? _snapshot = null;
	Int32List? _spare = null;
	int _version = 0;
	KeyOrderSortedKeys? _sorted = null;

	int get count {
		return this._live;
	}

	void clear() {
		this._length = 0;
		this._live = 0;
		this._indexed = 0;
		if (this._positions != null) {
			this._positions!.clear();
		}
		this._spare = this._snapshot ?? this._spare;
		this._snapshot = null;
		if (this._sorted != null) {
			this._sorted!.clear();
		}
		this._version++;
	}

	bool contains(int key) {
		return this.find(key) >= 0;
	}

	bool add(int key, int arrayIndex) {
		if (this.find(key) >= 0) {
			return false;
		}
		this.append(key, arrayIndex, 1);
		return true;
	}

	void increment(int key, int arrayIndex) {
		int position = this.find(key);
		if (position >= 0) {
			this._counts[position]++;
		} else {
			this.append(key, arrayIndex, 1);
		}
	}

	void decrement(int key) {
		int position = this.find(key);
		if ((position >= 0) && ((--this._counts[position]) == 0)) {
			this.removeAt(position);
		}
	}

	bool remove(int key) {
		int position = this.find(key);
		if (position < 0) {
			return false;
		}
		this.removeAt(position);
		return true;
	}

	Int32List toArray() {
		if (this._snapshot == null) {
			Int32List result;
			if (this._live == 0) {
				result = Int32List.fromList([]);
			} else if ((this._spare != null) && (this._spare!.length == this._live)) {
				result = this._spare!;
				this._spare = null;
			} else {
				result = Int32List(this._live);
			}
			this.copyTo(result, 0, result.length);
			this._snapshot = result;
		}
		return this._snapshot!;
	}

	KeyOrderWalker walk() {
		return KeyOrderWalker.ofKeyOrder(this);
	}

	void copyTo(Int32List destination_a, int destination_o, int destination_n) {
		if (this._snapshot != null) {
			destination_a.setRange(destination_o, destination_o + this._snapshot!.length, this._snapshot!, 0);
			return;
		}
		int next = 0;
		if (this._indexed > 16) {
			KeyOrderSortedKeys sorted = this.merge();
			destination_a.setRange(destination_o, destination_o + sorted.Count, sorted.Keys, 0);
			next = sorted.Count;
		} else if (this._indexed > 0) {
			List<int> t524_a = List<int>.filled(16, 0);
			List<int> indexes_a = t524_a;
			int indexes_o = 0;
			int indexes_n = t524_a.length;
			int keys_n = 16;
			int keys_o = stack.allocI32(keys_n);
			Int32List keys_a = stack.i32;
			final keys_ma = keys_a;
			final keys_mo = keys_o;
			try {
				for (int i = 0; i < this._length; i++) {
					if ((this._counts[i] > 0) && (this._indexes[i] >= 0)) {
						indexes_a[indexes_o + next] = this._indexes[i];
						keys_a[keys_o + (next++)] = this._keys[i];
					}
				}
				ArraySort.sortLongSpanIntSpanBool(indexes_a, indexes_o, next, keys_a, keys_o, next, true);
				destination_a.setRange(destination_o, destination_o + next, keys_a, keys_o);
			} finally {
				stack.freeI32(keys_ma, keys_mo);
			}
		}
		for (int i = 0; i < this._length; i++) {
			if ((this._counts[i] > 0) && (this._indexes[i] < 0)) {
				destination_a[destination_o + (next++)] = this._keys[i];
			}
		}
	}

	int first() {
		if (this._live == 0) {
			return -1;
		}
		if (this._indexed > 0) {
			int best = -1;
			for (int i = 0; i < this._length; i++) {
				if (((this._counts[i] > 0) && (this._indexes[i] >= 0)) && ((best < 0) || (this._indexes[i] < this._indexes[best]))) {
					best = i;
				}
			}
			return this._keys[best];
		}
		for (int i = 0; i < this._length; i++) {
			if (this._counts[i] > 0) {
				return this._keys[i];
			}
		}
		return -1;
	}

	KeyOrderSortedKeys merge() {
		KeyOrderSortedKeys s = this._sorted = this._sorted ?? (KeyOrderSortedKeys());
		if (s.Stale) {
			s.Count = 0;
			s.Through = 0;
			s.Stale = false;
		}
		int added = this._indexed - s.Count;
		if (added > 0) {
			if ((added > 64) && (s.AddedIndexes.length < added)) {
				s.AddedIndexes = List<int>.filled(math.max(added, s.AddedIndexes.length * 2), 0);
				s.AddedKeys = Int32List(s.AddedIndexes.length);
			}
			List<int> t526_a;
			int t527_o;
			int t528_n;
			if (added <= 64) {
				List<int> t525_a = List<int>.filled(64, 0);
				t526_a = t525_a;
				t527_o = 0;
				t528_n = t525_a.length;
			} else {
				t526_a = s.AddedIndexes;
				t527_o = 0;
				t528_n = s.AddedIndexes.length;
			}
			List<int> addedIndexes_a = t526_a;
			int addedIndexes_o = t527_o;
			int addedIndexes_n = t528_n;
			Int32List t530_a;
			int t531_o;
			int t532_n;
			if (added <= 64) {
				Int32List t529_a = Int32List(64);
				t530_a = t529_a;
				t531_o = 0;
				t532_n = t529_a.length;
			} else {
				t530_a = s.AddedKeys;
				t531_o = 0;
				t532_n = s.AddedKeys.length;
			}
			Int32List addedKeys_a = t530_a;
			int addedKeys_o = t531_o;
			int addedKeys_n = t532_n;
			int count = 0;
			for (int i = s.Through; i < this._length; i++) {
				if ((this._counts[i] > 0) && (this._indexes[i] >= 0)) {
					addedIndexes_a[addedIndexes_o + count] = this._indexes[i];
					addedKeys_a[addedKeys_o + (count++)] = this._keys[i];
				}
			}
			int t533_o = addedIndexes_o;
			int t534_n = count;
			addedIndexes_a = addedIndexes_a;
			addedIndexes_o = t533_o;
			addedIndexes_n = t534_n;
			int t535_o = addedKeys_o;
			int t536_n = count;
			addedKeys_a = addedKeys_a;
			addedKeys_o = t535_o;
			addedKeys_n = t536_n;
			ArraySort.sortLongSpanIntSpanBool(addedIndexes_a, addedIndexes_o, addedIndexes_n, addedKeys_a, addedKeys_o, addedKeys_n, true);
			int total = s.Count + count;
			if (s.Indexes.length < total) {
				int size = math.max(total, s.Indexes.length * 2);
				if (size < 0) {
					throw ArgumentError("ArgumentOutOfRangeException: newSize");
				}
				if (s.Indexes.length != size) {
					List<int> t537_resized = List<int>.filled(size, 0);
					t537_resized.setRange(0, (size < s.Indexes.length) ? size : s.Indexes.length, s.Indexes, 0);
					s.Indexes = t537_resized;
				}
				if (size < 0) {
					throw ArgumentError("ArgumentOutOfRangeException: newSize");
				}
				if (s.Keys.length != size) {
					Int32List t538_resized = Int32List(size);
					t538_resized.setRange(0, (size < s.Keys.length) ? size : s.Keys.length, s.Keys, 0);
					s.Keys = t538_resized;
				}
			}
			int from = s.Count - 1;
			int write = total - 1;
			for (int j = count - 1; j >= 0; j--) {
				while ((from >= 0) && (s.Indexes[from] > addedIndexes_a[addedIndexes_o + j])) {
					s.Indexes[write] = s.Indexes[from];
					s.Keys[write--] = s.Keys[from--];
				}
				s.Indexes[write] = addedIndexes_a[addedIndexes_o + j];
				s.Keys[write--] = addedKeys_a[addedKeys_o + j];
			}
			s.Count = total;
		}
		s.Through = this._length;
		return s;
	}

	int find(int key) {
		if (this._positions != null) {
			Int32List position = Int32List(1);
			return (dictionaryTryGetValue<int, int>(this._positions!, key, position, 0)) ? position[0] : (-1);
		}
		for (int i = 0; i < this._length; i++) {
			if ((this._keys[i] == key) && (this._counts[i] > 0)) {
				return i;
			}
		}
		return -1;
	}

	void append(int key, int arrayIndex, int count) {
		this._snapshot = null;
		this._version++;
		if (this._length == this._keys.length) {
			if ((this._length > 0) && ((this._live * 2) <= this._length)) {
				this.compact();
			} else {
				int size = math.max(4, this._keys.length * 2);
				if (size < 0) {
					throw ArgumentError("ArgumentOutOfRangeException: newSize");
				}
				if (this._keys.length != size) {
					Int32List t539_resized = Int32List(size);
					t539_resized.setRange(0, (size < this._keys.length) ? size : this._keys.length, this._keys, 0);
					this._keys = t539_resized;
				}
				if (size < 0) {
					throw ArgumentError("ArgumentOutOfRangeException: newSize");
				}
				if (this._indexes.length != size) {
					List<int> t540_resized = List<int>.filled(size, 0);
					t540_resized.setRange(0, (size < this._indexes.length) ? size : this._indexes.length, this._indexes, 0);
					this._indexes = t540_resized;
				}
				if (size < 0) {
					throw ArgumentError("ArgumentOutOfRangeException: newSize");
				}
				if (this._counts.length != size) {
					Int32List t541_resized = Int32List(size);
					t541_resized.setRange(0, (size < this._counts.length) ? size : this._counts.length, this._counts, 0);
					this._counts = t541_resized;
				}
			}
		}
		this._keys[this._length] = key;
		this._indexes[this._length] = arrayIndex;
		this._counts[this._length] = count;
		if (this._positions != null) {
			dictionaryAdd(this._positions!, key, this._length);
		}
		this._length++;
		this._live++;
		if (arrayIndex >= 0) {
			this._indexed++;
		}
		if ((this._positions == null) && (this._live > 16)) {
			this.buildPositions();
		}
	}

	void removeAt(int position) {
		this._snapshot = null;
		this._version++;
		this._counts[position] = 0;
		if (this._positions != null) {
			dictionaryRemove(this._positions!, this._keys[position]);
		}
		this._live--;
		if (this._indexes[position] >= 0) {
			this._indexed--;
			if (this._sorted != null) {
				this._sorted!.Stale = true;
			}
		}
		if (position == (this._length - 1)) {
			this._length--;
			if (this._sorted != null) {
				this._sorted!.Through = math.min(this._sorted!.Through, this._length);
			}
		}
	}

	void compact() {
		int next = 0;
		for (int i = 0; i < this._length; i++) {
			if (this._counts[i] > 0) {
				this._keys[next] = this._keys[i];
				this._indexes[next] = this._indexes[i];
				this._counts[next] = this._counts[i];
				next++;
			}
		}
		this._length = next;
		if (this._sorted != null) {
			this._sorted!.Stale = true;
		}
		if (this._positions != null) {
			this.buildPositions();
		}
	}

	void buildPositions() {
		this._positions = this._positions ?? (<int, int>{});
		this._positions!.clear();
		for (int i = 0; i < this._length; i++) {
			if (this._counts[i] > 0) {
				this._positions![this._keys[i]] = i;
			}
		}
	}
}
