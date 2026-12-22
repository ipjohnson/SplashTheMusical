// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class ResolvedLookCache {
	static const int DefaultCapacity = 64;
	final ConcurrentDictionary<IDiagramLook, ResolvedLookCacheEntry> _entries = ConcurrentDictionary<IDiagramLook, ResolvedLookCacheEntry>.ofKeyComparer(LookKey.comparer);
	final Lock _adding = Lock();
	late final IThemeProvider _themes;
	MermaidValue? _siteConfig = null;
	int _clock = 0;
	int capacity = 0;

	ResolvedLookCache(IThemeProvider themes, MermaidValue? siteConfig, int capacity) {
		if (capacity <= 0) {
			throw ArgumentError("ArgumentOutOfRangeException: capacity");
		}
		this._themes = themes;
		this._siteConfig = siteConfig;
		this.capacity = capacity;
	}

	int get count {
		return this._entries.count;
	}

	ResolvedLook getOrAdd(IDiagramLook look) {
		List<ResolvedLookCacheEntry?> entry = List<ResolvedLookCacheEntry?>.filled(1, null);
		if (this._entries.tryGetValue(look, entry, null)) {
			entry[0]!.use(this._clock = this._clock + 1);
			return entry[0]!.look;
		}
		ResolvedLook made = ResolvedLook(look, this._themes, this._siteConfig, true);
		{
			this._adding;
			if (this._entries.tryGetValue(look, entry, null)) {
				entry[0]!.use(this._clock = this._clock + 1);
				return entry[0]!.look;
			}
			if (this._entries.count >= this.capacity) {
				this.evictLeastRecent();
			}
			this._entries.setItem(look, ResolvedLookCacheEntry(made, this._clock = this._clock + 1));
		}
		return made;
	}

	void evictLeastRecent() {
		IDiagramLook? oldest = null;
		int oldestUse = 9223372036854775807;
		ConcurrentDictionary<IDiagramLook, ResolvedLookCacheEntry> t18942_d = this._entries;
		List<IDiagramLook> t18944_ks = t18942_d.keyItems();
		List<ResolvedLookCacheEntry> t18945_vs = t18942_d.valueItems();
		int t18946_n = t18942_d.count;
		for (int t18943_i = 0; t18943_i < t18946_n; t18943_i++) {
			IDiagramLook t18940_k = t18944_ks[t18943_i];
			ResolvedLookCacheEntry t18941_v = t18945_vs[t18943_i];
			{
				IDiagramLook look = t18940_k;
				ResolvedLookCacheEntry entry = t18941_v;
				if (entry.lastUse < oldestUse) {
					oldest = look;
					oldestUse = entry.lastUse;
				}
			}
		}
		if (oldest != null) {
			this._entries.tryRemove(oldest!, List<ResolvedLookCacheEntry?>.filled(1, null), null);
		}
	}
}
