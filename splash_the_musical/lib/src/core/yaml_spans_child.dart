// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class YamlSpansChild {
	late MermaidValue collection;
	late List<YamlSpan?> spans;
	int previous = 0;

	YamlSpansChild.ofMermaidValueYamlSpanArrayInt(MermaidValue Collection, List<YamlSpan?> Spans, int Previous) {
		this.collection = Collection;
		this.spans = Spans;
		this.previous = Previous;
	}

	YamlSpansChild();

	YamlSpansChild._copy(YamlSpansChild other) {
		this.collection = other.collection;
		this.spans = other.spans;
		this.previous = other.previous;
	}

	YamlSpansChild copy() {
		return YamlSpansChild._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is YamlSpansChild && this.collection == other.collection && this.spans == other.spans && this.previous == other.previous;
	}

	@override
	int get hashCode => Object.hash(this.collection, this.spans, this.previous);
}
