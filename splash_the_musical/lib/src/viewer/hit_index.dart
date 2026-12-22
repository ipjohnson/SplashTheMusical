// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../viewer.dart';

final class HitIndex {
	late final List<HitTarget?> _targets;

	HitIndex(List<HitTarget> targets) {
		this._targets = List<HitTarget?>.filled(targets.length, null);
		for (int i = 0; i < this._targets.length; i++) {
			this._targets[i] = targets[i];
		}
	}

	List<HitTarget> get targets {
		return this._targets.cast<HitTarget>();
	}

	String? at(double x, double y) {
		for (int i = this._targets.length - 1; i >= 0; i--) {
			if (this._targets[i]!.bounds.contains(x, y)) {
				return this._targets[i]!.id;
			}
		}
		return null;
	}

	List<String> within(ViewerRect box) {
		List<String> ids = <String>[];
		Set<String> seen = <String>{};
		List<HitTarget?> t21982_a = this._targets;
		int t21983_o = 0;
		int t21984_n = this._targets.length;
		for (int t21985_i = 0; t21985_i < t21984_n; t21985_i++) {
			HitTarget target = t21982_a[t21983_o + t21985_i]!;
			{
				if (target.bounds.intersects(box) && seen.add(target.id)) {
					ids.add(target.id);
				}
			}
		}
		return ids;
	}

	ViewerRect? bounds(String id) {
		ViewerRect? bounds = null;
		List<HitTarget?> t21986_a = this._targets;
		int t21987_o = 0;
		int t21988_n = this._targets.length;
		for (int t21989_i = 0; t21989_i < t21988_n; t21989_i++) {
			HitTarget target = t21986_a[t21987_o + t21989_i]!;
			{
				if (target.id == id) {
					ViewerRect? known = null;
					bounds = ((known = bounds) != null) ? known!.union(target.bounds) : target.bounds;
				}
			}
		}
		return bounds;
	}
}
