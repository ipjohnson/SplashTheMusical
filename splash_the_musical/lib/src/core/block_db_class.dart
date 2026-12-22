// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class BlockDbClass {
	late String id;
	late List<String> styles;
	late List<String> textStyles;

	BlockDbClass(String Id, List<String> Styles, List<String> TextStyles) {
		this.id = Id;
		this.styles = Styles;
		this.textStyles = TextStyles;
	}

	BlockDbClass._copy(BlockDbClass other) {
		this.id = other.id;
		this.styles = other.styles;
		this.textStyles = other.textStyles;
	}

	BlockDbClass copy() {
		return BlockDbClass._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is BlockDbClass && this.id == other.id && this.styles == other.styles && this.textStyles == other.textStyles;
	}

	@override
	int get hashCode => Object.hash(this.id, this.styles, this.textStyles);
}
