// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class YamlAnchors {
	final List<YamlAnchor> _anchors = <YamlAnchor>[];
	final List<YamlAlias> _aliases = <YamlAlias>[];
	final Map<int, List<YamlMark>> _marks = <int, List<YamlMark>>{};

	List<YamlAnchor> get anchors {
		return this._anchors;
	}

	List<YamlAlias> get aliases {
		return this._aliases;
	}

	YamlAlias? alias(MermaidValue collection, int index) {
		YamlMark? t21300_b = this.find(collection, index);
		return t21300_b is YamlAlias ? t21300_b as YamlAlias : null;
	}

	YamlAnchor? anchor(MermaidValue collection, int index) {
		YamlMark? t21301_b = this.find(collection, index);
		return t21301_b is YamlAnchor ? t21301_b as YamlAnchor : null;
	}

	YamlAnchor? rootAnchor(int document) {
		List<YamlAnchor> t21302_l = this._anchors;
		int t21303_n = t21302_l.length;
		for (int t21304_i = 0; t21304_i < t21303_n; t21304_i++) {
			YamlAnchor anchor = t21302_l[t21304_i];
			{
				if ((((anchor.parent == null) && (anchor.index < 0)) && (anchor.document == document)) && (anchor.node != null)) {
					return anchor;
				}
			}
		}
		return null;
	}

	void addYamlAnchor(YamlAnchor anchor) {
		this._anchors.add(anchor);
	}

	void addYamlAlias(YamlAlias alias) {
		this._aliases.add(alias);
	}

	void addMermaidValueList(MermaidValue collection, List<YamlMark> marks) {
		int hash = identityHashCode(collection);
		List<List<YamlMark>?> kept = List<List<YamlMark>?>.filled(1, null);
		if (!(dictionaryTryGetValue<int, List<YamlMark>>(this._marks, hash, kept, null))) {
			kept[0] = <YamlMark>[];
			this._marks[hash] = kept[0]!;
		}
		List<YamlMark> t21305_l = marks;
		int t21306_n = t21305_l.length;
		for (int t21307_i = 0; t21307_i < t21306_n; t21307_i++) {
			YamlMark mark = t21305_l[t21307_i];
			{
				mark.parent = collection;
				kept[0]!.add(mark);
			}
		}
	}

	YamlMark? find(MermaidValue collection, int index) {
		List<List<YamlMark>?> marks = List<List<YamlMark>?>.filled(1, null);
		if (!(dictionaryTryGetValue<int, List<YamlMark>>(this._marks, identityHashCode(collection), marks, null))) {
			return null;
		}
		List<YamlMark> t21308_l = marks[0]!;
		int t21309_n = t21308_l.length;
		for (int t21310_i = 0; t21310_i < t21309_n; t21310_i++) {
			YamlMark mark = t21308_l[t21310_i];
			{
				if ((identical(mark.parent, collection)) && (mark.index == index)) {
					return mark;
				}
			}
		}
		return null;
	}
}
