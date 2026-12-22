// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class MermaidStyleCache implements IMermaidStyleCache {
	static const int DefaultCapacity = 64;
	final ConcurrentDictionary<MermaidStyleKey, MermaidStyles> _kept = ConcurrentDictionary<MermaidStyleKey, MermaidStyles>.ofDictionary(<MermaidStyleKey, MermaidStyles>{});
	final ConcurrentDictionary<MermaidStyleKey, MermaidStyleCacheEntry> _bounded = ConcurrentDictionary<MermaidStyleKey, MermaidStyleCacheEntry>.ofDictionary(<MermaidStyleKey, MermaidStyleCacheEntry>{});
	final Lock _adding = Lock();
	int _clock = 0;
	int capacity = 0;

	MermaidStyleCache(int capacity) {
		if (capacity < 0) {
			throw ArgumentError("ArgumentOutOfRangeException: capacity");
		}
		this.capacity = capacity;
	}

	static IMermaidStyleCache get none {
		return MermaidStyleCacheNoStyleCache.instance;
	}

	int get count {
		return this._kept.count + this._bounded.count;
	}

	MermaidStyles getOrAdd(MermaidStyleKey key, MermaidStyles Function(MermaidStyleKey) create) {
		if (key == null) {
			throw ArgumentError("ArgumentNullException: key");
		}
		if (create == null) {
			throw ArgumentError("ArgumentNullException: create");
		}
		if (!key.hasCallConfig) {
			List<MermaidStyles?> kept = List<MermaidStyles?>.filled(1, null);
			return this._kept.tryGetValue(key, kept, null) ? kept[0]! : this._kept.getOrAddTKeyFunc(key, create);
		}
		List<MermaidStyleCacheEntry?> entry = List<MermaidStyleCacheEntry?>.filled(1, null);
		if (this._bounded.tryGetValue(key, entry, null)) {
			entry[0]!.use(this._clock = this._clock + 1);
			return entry[0]!.styles;
		}
		MermaidStyles made = create(key);
		if (this.capacity == 0) {
			return made;
		}
		{
			this._adding;
			if (this._bounded.tryGetValue(key, entry, null)) {
				entry[0]!.use(this._clock = this._clock + 1);
				return entry[0]!.styles;
			}
			if (this._bounded.count >= this.capacity) {
				this.evictLeastRecent();
			}
			this._bounded.setItem(key, MermaidStyleCacheEntry(made, this._clock = this._clock + 1));
		}
		return made;
	}

	void clear() {
		{
			this._adding;
			this._kept.clear();
			this._bounded.clear();
		}
	}

	void evictLeastRecent() {
		MermaidStyleKey? oldest = null;
		int oldestUse = 9223372036854775807;
		ConcurrentDictionary<MermaidStyleKey, MermaidStyleCacheEntry> t19115_d = this._bounded;
		List<MermaidStyleKey> t19117_ks = t19115_d.keyItems();
		List<MermaidStyleCacheEntry> t19118_vs = t19115_d.valueItems();
		int t19119_n = t19115_d.count;
		for (int t19116_i = 0; t19116_i < t19119_n; t19116_i++) {
			MermaidStyleKey t19113_k = t19117_ks[t19116_i];
			MermaidStyleCacheEntry t19114_v = t19118_vs[t19116_i];
			{
				MermaidStyleKey key = t19113_k;
				MermaidStyleCacheEntry entry = t19114_v;
				if (entry.lastUse < oldestUse) {
					oldest = key;
					oldestUse = entry.lastUse;
				}
			}
		}
		if (oldest != null) {
			this._bounded.tryRemove(oldest!, List<MermaidStyleCacheEntry?>.filled(1, null), null);
		}
	}
}
