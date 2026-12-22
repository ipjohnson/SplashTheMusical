// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class PreambleParserFrontMatterSpans {
	late MermaidValue root;
	late YamlSpans spans;
	int indentLength = 0;
	int yamlStart = 0;
	int yamlEnd = 0;

	PreambleParserFrontMatterSpans(MermaidValue Root, YamlSpans Spans, int IndentLength, int YamlStart, int YamlEnd) {
		this.root = Root;
		this.spans = Spans;
		this.indentLength = IndentLength;
		this.yamlStart = YamlStart;
		this.yamlEnd = YamlEnd;
	}

	PreambleParserFrontMatterSpans._copy(PreambleParserFrontMatterSpans other) {
		this.root = other.root;
		this.spans = other.spans;
		this.indentLength = other.indentLength;
		this.yamlStart = other.yamlStart;
		this.yamlEnd = other.yamlEnd;
	}

	PreambleParserFrontMatterSpans copy() {
		return PreambleParserFrontMatterSpans._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is PreambleParserFrontMatterSpans && this.root == other.root && this.spans == other.spans && this.indentLength == other.indentLength && this.yamlStart == other.yamlStart && this.yamlEnd == other.yamlEnd;
	}

	@override
	int get hashCode => Object.hash(this.root, this.spans, this.indentLength, this.yamlStart, this.yamlEnd);
}
