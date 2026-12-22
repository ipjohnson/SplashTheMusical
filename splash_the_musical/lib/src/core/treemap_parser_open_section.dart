// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class TreemapParserOpenSection {
	late TreemapNode node;
	int level = 0;
	int start = 0;

	TreemapParserOpenSection.ofTreemapNodeIntInt(TreemapNode Node, int Level, int Start) {
		this.node = Node;
		this.level = Level;
		this.start = Start;
	}

	TreemapParserOpenSection();

	TreemapParserOpenSection._copy(TreemapParserOpenSection other) {
		this.node = other.node;
		this.level = other.level;
		this.start = other.start;
	}

	TreemapParserOpenSection copy() {
		return TreemapParserOpenSection._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is TreemapParserOpenSection && this.node == other.node && this.level == other.level && this.start == other.start;
	}

	@override
	int get hashCode => Object.hash(this.node, this.level, this.start);
}
