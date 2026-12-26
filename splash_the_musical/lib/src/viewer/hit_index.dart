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
		List<HitTarget?> t22983_a = this._targets;
		int t22984_o = 0;
		int t22985_n = this._targets.length;
		for (int t22986_i = 0; t22986_i < t22985_n; t22986_i++) {
			HitTarget target = t22983_a[t22984_o + t22986_i]!;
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
		List<HitTarget?> t22987_a = this._targets;
		int t22988_o = 0;
		int t22989_n = this._targets.length;
		for (int t22990_i = 0; t22990_i < t22989_n; t22990_i++) {
			HitTarget target = t22987_a[t22988_o + t22990_i]!;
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
