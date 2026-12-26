// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class PeleArena {
	static final Float64List NoDoubles = Float64List.fromList([]);
	static final Int32List NoInts = Int32List.fromList([]);
	static final List<bool> NoBools = List<bool>.of([], growable: false);
	List<Float64List?> _doubles = List<Float64List?>.filled(32, null);
	List<Int32List?> _ints = List<Int32List?>.filled(32, null);
	List<List<bool>?> _bools = List<List<bool>?>.filled(16, null);
	List<PeleRoute?> _routes = List<PeleRoute?>.filled(16, null);
	List<PeleLevel?> _levels = List<PeleLevel?>.filled(4, null);
	int _doubleAt = 0;
	int _intAt = 0;
	int _boolAt = 0;
	int _routeAt = 0;
	int _levelAt = 0;
	int _doubleCount = 0;
	int _intCount = 0;
	int _boolCount = 0;
	int _routeCount = 0;
	int _levelCount = 0;

	void reset() {
		this._doubleAt = 0;
		this._intAt = 0;
		this._boolAt = 0;
		this._routeAt = 0;
		this._levelAt = 0;
	}

	Float64List doubles(int count) {
		if (count == 0) {
			return PeleArena.NoDoubles;
		}
		if ((this._doubleAt < this._doubleCount) && (this._doubles[this._doubleAt]!.length == count)) {
			Float64List? kept = this._doubles[this._doubleAt++];
			kept!.fillRange(0, count, 0.0);
			return kept!;
		}
		if (this._doubleAt == this._doubles.length) {
			List<Float64List?> grown = List<Float64List?>.filled(this._doubles.length * 2, null);
			grown.setRange(0, this._doubles.length, this._doubles, 0);
			this._doubles = grown;
		}
		Float64List made = Float64List(count);
		this._doubles[this._doubleAt++] = made;
		this._doubleCount = math.max(this._doubleCount, this._doubleAt);
		return made;
	}

	Int32List ints(int count) {
		if (count == 0) {
			return PeleArena.NoInts;
		}
		if ((this._intAt < this._intCount) && (this._ints[this._intAt]!.length == count)) {
			Int32List? kept = this._ints[this._intAt++];
			kept!.fillRange(0, count, 0);
			return kept!;
		}
		if (this._intAt == this._ints.length) {
			List<Int32List?> grown = List<Int32List?>.filled(this._ints.length * 2, null);
			grown.setRange(0, this._ints.length, this._ints, 0);
			this._ints = grown;
		}
		Int32List made = Int32List(count);
		this._ints[this._intAt++] = made;
		this._intCount = math.max(this._intCount, this._intAt);
		return made;
	}

	List<bool> bools(int count) {
		if (count == 0) {
			return PeleArena.NoBools;
		}
		if ((this._boolAt < this._boolCount) && (this._bools[this._boolAt]!.length == count)) {
			List<bool>? kept = this._bools[this._boolAt++];
			kept!.fillRange(0, count, false);
			return kept!;
		}
		if (this._boolAt == this._bools.length) {
			List<List<bool>?> grown = List<List<bool>?>.filled(this._bools.length * 2, null);
			grown.setRange(0, this._bools.length, this._bools, 0);
			this._bools = grown;
		}
		List<bool> made = List<bool>.filled(count, false);
		this._bools[this._boolAt++] = made;
		this._boolCount = math.max(this._boolCount, this._boolAt);
		return made;
	}

	PeleRoute route() {
		if (this._routeAt < this._routeCount) {
			PeleRoute? kept = this._routes[this._routeAt++];
			kept!.clear();
			return kept!;
		}
		if (this._routeAt == this._routes.length) {
			List<PeleRoute?> grown = List<PeleRoute?>.filled(this._routes.length * 2, null);
			grown.setRange(0, this._routes.length, this._routes, 0);
			this._routes = grown;
		}
		PeleRoute made = PeleRoute();
		this._routes[this._routeAt++] = made;
		this._routeCount = this._routeAt;
		return made;
	}

	PeleLevel level(int nodes, int edges) {
		if (((this._levelAt < this._levelCount) && (this._levels[this._levelAt]!.nodeCount == nodes)) && (this._levels[this._levelAt]!.edgeCount == edges)) {
			PeleLevel? kept = this._levels[this._levelAt++];
			kept!.reset();
			return kept!;
		}
		if (this._levelAt == this._levels.length) {
			List<PeleLevel?> grown = List<PeleLevel?>.filled(this._levels.length * 2, null);
			grown.setRange(0, this._levels.length, this._levels, 0);
			this._levels = grown;
		}
		PeleLevel made = PeleLevel(nodes, edges);
		this._levels[this._levelAt++] = made;
		this._levelCount = math.max(this._levelCount, this._levelAt);
		return made;
	}

	int get size {
		int size = 0;
		for (int i = 0; i < this._doubleCount; i++) {
			size += this._doubles[i]!.length;
		}
		for (int i = 0; i < this._intCount; i++) {
			size += this._ints[i]!.length;
		}
		for (int i = 0; i < this._boolCount; i++) {
			size += this._bools[i]!.length;
		}
		for (int i = 0; i < this._routeCount; i++) {
			size += this._routes[i]!.values.length;
		}
		for (int i = 0; i < this._levelCount; i++) {
			size += this._levels[i]!.size;
		}
		return size;
	}
}
