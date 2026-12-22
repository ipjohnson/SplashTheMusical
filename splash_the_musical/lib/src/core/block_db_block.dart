// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class BlockDbBlock {
	String? id = null;
	String? label = null;
	String? type = null;
	int? widthInColumns = null;
	int? width = null;
	List<BlockDbBlock>? children = null;
	int? columns = null;
	List<String>? classes = null;
	List<String>? styles = null;
	List<String>? directions = null;
	int? colorIndex = null;
	String? start = null;
	String? end = null;
	String? arrowTypeStart = null;
	String? arrowTypeEnd = null;
	String? thickness = null;
	String? pattern = null;
	String? css = null;
	String? styleClass = null;
	String? stylesStr = null;
	BlockSize? size = null;

	BlockDbBlock();

	BlockDbBlock._copy(BlockDbBlock other) {
		this.id = other.id;
		this.label = other.label;
		this.type = other.type;
		this.widthInColumns = other.widthInColumns;
		this.width = other.width;
		this.children = other.children;
		this.columns = other.columns;
		this.classes = other.classes;
		this.styles = other.styles;
		this.directions = other.directions;
		this.colorIndex = other.colorIndex;
		this.start = other.start;
		this.end = other.end;
		this.arrowTypeStart = other.arrowTypeStart;
		this.arrowTypeEnd = other.arrowTypeEnd;
		this.thickness = other.thickness;
		this.pattern = other.pattern;
		this.css = other.css;
		this.styleClass = other.styleClass;
		this.stylesStr = other.stylesStr;
		this.size = other.size;
	}

	BlockDbBlock copy() {
		return BlockDbBlock._copy(this);
	}

	BlockDbBlock clone() {
		return this.copy();
	}
}
