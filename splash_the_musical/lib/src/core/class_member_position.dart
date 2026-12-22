// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class ClassMemberPosition {
	late String member;
	int index = 0;
	int line = 0;
	int column = 0;

	ClassMemberPosition.ofStringIntIntInt(String Member, int Index, int Line, int Column) {
		this.member = Member;
		this.index = Index;
		this.line = Line;
		this.column = Column;
	}

	ClassMemberPosition();

	ClassMemberPosition._copy(ClassMemberPosition other) {
		this.member = other.member;
		this.index = other.index;
		this.line = other.line;
		this.column = other.column;
	}

	ClassMemberPosition copy() {
		return ClassMemberPosition._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is ClassMemberPosition && this.member == other.member && this.index == other.index && this.line == other.line && this.column == other.column;
	}

	@override
	int get hashCode => Object.hash(this.member, this.index, this.line, this.column);

	static (int, int) ofListInt(List<ClassMemberPosition>? positions, int index) {
		if (positions != null) {
			List<ClassMemberPosition> t7978_l = positions!;
			int t7979_n = t7978_l.length;
			for (int t7980_i = 0; t7980_i < t7979_n; t7980_i++) {
				ClassMemberPosition position = t7978_l[t7980_i];
				{
					if (position.index == index) {
						return (position.line, position.column);
					}
				}
			}
		}
		return (0, 0);
	}

	static (int, int) ofNullableClassMemberPositionString(ClassMemberPosition? position, String member) {
		return ((position != null) && (position!.member == member)) ? (position!.line, position!.column) : (0, 0);
	}
}
