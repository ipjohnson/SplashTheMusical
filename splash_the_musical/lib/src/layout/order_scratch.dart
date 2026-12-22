// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class OrderScratch {
	final OrderScratchArena<SortSubgraphEntry> _entries = OrderScratchArena<SortSubgraphEntry>();
	final OrderScratchArena<SortSubgraphResult> _results = OrderScratchArena<SortSubgraphResult>();
	final OrderScratchArena<ResolveConflictsResolved> _resolved = OrderScratchArena<ResolveConflictsResolved>();
	final OrderScratchArena<List<int>> _intLists = OrderScratchArena<List<int>>();
	final OrderScratchArena<List<SortSubgraphEntry>> _entryLists = OrderScratchArena<List<SortSubgraphEntry>>();
	final OrderScratchArena<List<ResolveConflictsResolved>> _resolvedLists = OrderScratchArena<List<ResolveConflictsResolved>>();
	List<SortSubgraphResult?> _subgraphs = <SortSubgraphResult?>[];
	List<ResolveConflictsResolved?> _mapped = <ResolveConflictsResolved?>[];
	HandleMap? _bySource = null;
	Int32List southPositions = Int32List.fromList([]);
	final List<(int, double)> southEntries = <(int, double)>[];
	final List<(int, double)> nodeEntries = <(int, double)>[];
	Float64List tree = Float64List.fromList([]);
	final Map<int, int> previousChild = <int, int>{};
	List<(double, int, int)?> _keys = <(double, int, int)?>[];
	Int32List _counters = Int32List.fromList([]);
	List<bool> _visited = List<bool>.of([], growable: false);

	List<SortSubgraphResult?> get subgraphs {
		return this._subgraphs;
	}

	List<ResolveConflictsResolved?> get mapped {
		return this._mapped;
	}

	HandleMap get bySource {
		return this._bySource = this._bySource ?? (HandleMap());
	}

	List<(double, int, int)?> keys(int count) {
		if (this._keys.length < count) {
			this._keys = List<(double, int, int)?>.filled(math.max(count, this._keys.length * 2), null);
		}
		return this._keys;
	}

	Int32List counters(int count) {
		if (this._counters.length < count) {
			this._counters = Int32List(math.max(count, this._counters.length * 2));
		} else {
			this._counters.fillRange(0, count, 0);
		}
		return this._counters;
	}

	List<bool> visited(int count) {
		if (this._visited.length < count) {
			this._visited = List<bool>.filled(math.max(count, this._visited.length * 2), false);
		} else {
			this._visited.fillRange(0, count, false);
		}
		return this._visited;
	}

	int get size {
		return ((((((this._subgraphs.length) + (this._mapped.length)) + (this.southPositions.length)) + (this.tree.length)) + (this._keys.length)) + (this._counters.length)) + (this._visited.length);
	}

	void startRank(int handles) {
		this._entries.restart();
		this._results.restart();
		this._resolved.restart();
		this._intLists.restart();
		this._entryLists.restart();
		this._resolvedLists.restart();
		if (this._subgraphs.length < handles) {
			this._subgraphs = List<SortSubgraphResult?>.filled(math.max(handles, this._subgraphs.length * 2), null);
			this._mapped = List<ResolveConflictsResolved?>.filled(this._subgraphs.length, null);
		} else {
			this._subgraphs.fillRange(0, handles, null);
		}
	}

	Int32List southPositionsFor(int handles) {
		if (this.southPositions.length < handles) {
			this.southPositions = Int32List(math.max(handles, this.southPositions.length * 2));
			this.southPositions.fillRange(0, this.southPositions.length, -1);
		}
		return this.southPositions;
	}

	Float64List treeFor(int size) {
		if (this.tree.length < size) {
			this.tree = Float64List(math.max(size, this.tree.length * 2));
		} else {
			this.tree.fillRange(0, size, 0.0);
		}
		return this.tree;
	}

	SortSubgraphEntry entry(int v) {
		SortSubgraphEntry? entry = this._entries.next();
		if (entry == null) {
			entry = this._entries.add(SortSubgraphEntry());
		}
		entry!.reset(v);
		return entry!;
	}

	SortSubgraphResult result(List<int> vs) {
		SortSubgraphResult? result = this._results.next();
		if (result == null) {
			result = this._results.add(SortSubgraphResult());
		}
		result!.reset(vs);
		return result!;
	}

	ResolveConflictsResolved resolved(int v, int i) {
		ResolveConflictsResolved? resolved = this._resolved.next();
		if (resolved == null) {
			resolved = this._resolved.add(ResolveConflictsResolved());
		}
		resolved!.reset(this.intList(), v, i);
		return resolved!;
	}

	List<int> intList() {
		return OrderScratch.empty<int>(this._intLists);
	}

	List<SortSubgraphEntry> entryList() {
		return OrderScratch.empty<SortSubgraphEntry>(this._entryLists);
	}

	List<ResolveConflictsResolved> resolvedList() {
		return OrderScratch.empty<ResolveConflictsResolved>(this._resolvedLists);
	}

	static List<T> empty<T>(OrderScratchArena<List<T>> lists) {
		List<T>? list = lists.next();
		if (list == null) {
			list = lists.add(<T>[]);
		}
		list!.clear();
		return list!;
	}
}
