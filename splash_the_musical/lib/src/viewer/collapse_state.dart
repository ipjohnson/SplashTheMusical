// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../viewer.dart';

final class CollapseState {
	late final List<CollapseGroup?> _groups;
	late final List<bool> _closed;
	late final Map<String, int> _index;

	CollapseState(List<CollapseGroup> groups, List<String> closed) {
		Map<String, int> index = <String, int>{};
		List<CollapseGroup> kept = <CollapseGroup>[];
		for (int i = 0; i < groups.length; i++) {
			if (!index.containsKey(groups[i].id)) {
				index[groups[i].id] = kept.length;
				kept.add(groups[i]);
			}
		}
		this._groups = List<CollapseGroup?>.filled(kept.length, null);
		for (int i = 0; i < this._groups.length; i++) {
			this._groups[i] = kept[i];
		}
		this._index = index;
		this._closed = List<bool>.filled(this._groups.length, false);
		List<String> t21979_l = closed;
		int t21980_n = t21979_l.length;
		for (int t21981_i = 0; t21981_i < t21980_n; t21981_i++) {
			String id = t21979_l[t21981_i];
			{
				Int32List at = Int32List(1);
				if (dictionaryTryGetValue<String, int>(index, id, at, 0)) {
					this._closed[at[0]] = true;
				}
			}
		}
	}

	static CollapseState fromGroups(List<DiagramGroup> groups) {
		List<CollapseGroup?> all = List<CollapseGroup?>.filled(groups.length, null);
		List<String> closed = <String>[];
		for (int i = 0; i < all.length; i++) {
			all[i] = CollapseGroup(groups[i].id, groups[i].parent);
			if (groups[i].collapsed) {
				closed.add(groups[i].id);
			}
		}
		return CollapseState(all.cast<CollapseGroup>(), closed);
	}

	List<CollapseGroup> get groups {
		return this._groups.cast<CollapseGroup>();
	}

	List<String> get closed {
		List<String> ids = <String>[];
		for (int i = 0; i < this._groups.length; i++) {
			if (this._closed[i]) {
				ids.add(this._groups[i]!.id);
			}
		}
		return ids;
	}

	bool has(String id) {
		return this._index.containsKey(id);
	}

	bool isClosed(String id) {
		Int32List at = Int32List(1);
		return (dictionaryTryGetValue<String, int>(this._index, id, at, 0)) && this._closed[at[0]];
	}

	bool isShown(String id) {
		return this._index.containsKey(id) && (this.hiddenBy(id) == null);
	}

	String? hiddenBy(String id) {
		String? outermost = null;
		int steps = 0;
		Int32List start = Int32List(1);
		int at = (dictionaryTryGetValue<String, int>(this._index, id, start, 0)) ? start[0] : (-1);
		while ((at >= 0) && ((steps++) <= this._groups.length)) {
			String? parent = this._groups[at]!.parent;
			Int32List next = Int32List(1);
			at = ((parent != null) && (dictionaryTryGetValue<String, int>(this._index, parent!, next, 0))) ? next[0] : (-1);
			if ((at >= 0) && this._closed[at]) {
				outermost = this._groups[at]!.id;
			}
		}
		return outermost;
	}

	CollapseState open(String id) {
		Int32List at = Int32List(1);
		if (!(dictionaryTryGetValue<String, int>(this._index, id, at, 0))) {
			return this;
		}
		List<bool> closed = this.copy();
		int steps = 0;
		while ((at[0] >= 0) && ((steps++) <= this._groups.length)) {
			closed[at[0]] = false;
			String? parent = this._groups[at[0]]!.parent;
			Int32List next = Int32List(1);
			at[0] = ((parent != null) && (dictionaryTryGetValue<String, int>(this._index, parent!, next, 0))) ? next[0] : (-1);
		}
		return this.with_(closed);
	}

	CollapseState close(String id) {
		Int32List at = Int32List(1);
		if ((!(dictionaryTryGetValue<String, int>(this._index, id, at, 0))) || this._closed[at[0]]) {
			return this;
		}
		List<bool> closed = this.copy();
		closed[at[0]] = true;
		return this.with_(closed);
	}

	List<bool> copy() {
		List<bool> closed = List<bool>.filled(this._closed.length, false);
		for (int i = 0; i < closed.length; i++) {
			closed[i] = this._closed[i];
		}
		return closed;
	}

	CollapseState toggle(String id) {
		return this.isClosed(id) ? this.open(id) : this.close(id);
	}

	CollapseState openAll() {
		return this.with_(List<bool>.filled(this._groups.length, false));
	}

	CollapseState closeAll() {
		List<bool> closed = List<bool>.filled(this._groups.length, false);
		for (int i = 0; i < closed.length; i++) {
			closed[i] = true;
		}
		return this.with_(closed);
	}

	CollapseState with_(List<bool> closed) {
		List<String> ids = <String>[];
		for (int i = 0; i < closed.length; i++) {
			if (closed[i]) {
				ids.add(this._groups[i]!.id);
			}
		}
		return CollapseState(this._groups.cast<CollapseGroup>(), ids);
	}
}
