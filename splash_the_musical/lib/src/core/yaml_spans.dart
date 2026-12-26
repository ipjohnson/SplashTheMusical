// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class YamlSpans {
	final Map<int, int> _last = <int, int>{};
	final List<YamlSpansChild> _children = <YamlSpansChild>[];
	int columnShift = 0;
	final List<YamlSpan> _documents = <YamlSpan>[];
	YamlSpan root = YamlSpan();

	YamlSpans(int columnShift) {
		this.columnShift = columnShift;
	}

	List<YamlSpan> get documents {
		return this._documents;
	}

	void addDocument(YamlSpan root) {
		this._documents.add(root);
	}

	void add(MermaidValue collection, List<YamlSpan> spans) {
		int hash = identityHashCode(collection);
		int index = this.indexOf(collection, hash);
		if (index >= 0) {
			YamlSpansChild child = this._children[index];
			this._children[index] = YamlSpansChild.ofMermaidValueYamlSpanArrayInt(child.collection, List<YamlSpan?>.of(<YamlSpan?>[...spans], growable: false), child.previous);
			return;
		}
		Int32List previous = Int32List(1);
		this._children.add(YamlSpansChild.ofMermaidValueYamlSpanArrayInt(collection, List<YamlSpan?>.of(<YamlSpan?>[...spans], growable: false), (dictionaryTryGetValue<int, int>(this._last, hash, previous, 0)) ? previous[0] : (-1)));
		this._last[hash] = this._children.length - 1;
	}

	int indexOf(MermaidValue collection, int hash) {
		Int32List last = Int32List(1);
		int index = (dictionaryTryGetValue<int, int>(this._last, hash, last, 0)) ? last[0] : (-1);
		while ((index >= 0) && (!(identical(this._children[index].collection, collection)))) {
			index = this._children[index].previous;
		}
		return index;
	}

	List<YamlSpan?> spansOf(MermaidValue collection) {
		int index = this.indexOf(collection, identityHashCode(collection));
		return (index < 0) ? (<YamlSpan?>[]) : this._children[index].spans;
	}

	YamlSpan item(MermaidValue sequence, int index) {
		List<YamlSpan?> t21519_p;
		return (((identical(t21519_p = this.spansOf(sequence), t21519_p)) || true) && (index < t21519_p.length)) ? t21519_p[index]! : (YamlSpan());
	}

	YamlSpan key(MermaidValue mapping, int index) {
		List<YamlSpan?> t21520_p;
		return (((identical(t21520_p = this.spansOf(mapping), t21520_p)) || true) && ((2 * index) < t21520_p.length)) ? t21520_p[2 * index]! : (YamlSpan());
	}

	YamlSpan value(MermaidValue mapping, int index) {
		List<YamlSpan?> t21521_p;
		return (((identical(t21521_p = this.spansOf(mapping), t21521_p)) || true) && (((2 * index) + 1) < t21521_p.length)) ? t21521_p[(2 * index) + 1]! : (YamlSpan());
	}
}
