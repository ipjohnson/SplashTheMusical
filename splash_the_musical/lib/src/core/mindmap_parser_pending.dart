// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class MindmapParserPending implements StructValue {
	late String Id;
	late String Label;
	int Shape = 0;
	int Level = 0;
	int Parent = 0;
	int Children = 0;
	String? Icon = null;
	String? Class = null;

	MindmapParserPending();

	MindmapParserPending._copy(MindmapParserPending other) {
		this.Id = other.Id;
		this.Label = other.Label;
		this.Shape = other.Shape;
		this.Level = other.Level;
		this.Parent = other.Parent;
		this.Children = other.Children;
		this.Icon = other.Icon;
		this.Class = other.Class;
	}

	MindmapParserPending copy() {
		return MindmapParserPending._copy(this);
	}
}
