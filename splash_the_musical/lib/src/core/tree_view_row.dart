// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class TreeViewRow extends TreeViewPart {
	TreeViewNode? node = null;
	late final String name;
	late final String classes;
	TreeViewBox box = TreeViewBox();
	double labelX = 0.0;
	double centerY = 0.0;
	MermaidIcon? icon = null;
	double iconX = 0.0;
	double iconY = 0.0;
	String? description = null;
	double descriptionX = 0.0;
	TreeViewBox? highlight = null;
	TreeViewBox? drawn = null;

	TreeViewRow(TreeViewNode? node, String name, String classes, TreeViewBox box, double labelX, double centerY, MermaidIcon? icon, double iconX, double iconY, String? description, double descriptionX, TreeViewBox? highlight, TreeViewBox? drawn) {
		this.node = node;
		this.name = name;
		this.classes = classes;
		this.box = box;
		this.labelX = labelX;
		this.centerY = centerY;
		this.icon = icon;
		this.iconX = iconX;
		this.iconY = iconY;
		this.description = description;
		this.descriptionX = descriptionX;
		this.highlight = highlight;
		this.drawn = drawn;
	}

	bool equals(Object? obj) {
		TreeViewRow? other = null;
		return ((((((((((((((other = obj is TreeViewRow ? obj as TreeViewRow : null) != null) && (identical(this.node, other!.node))) && (this.name == other!.name)) && (this.classes == other!.classes)) && (this.box == other!.box)) && DoubleTests.equals(this.labelX, other!.labelX)) && DoubleTests.equals(this.centerY, other!.centerY)) && (identical(this.icon, other!.icon))) && DoubleTests.equals(this.iconX, other!.iconX)) && DoubleTests.equals(this.iconY, other!.iconY)) && (this.description == other!.description)) && DoubleTests.equals(this.descriptionX, other!.descriptionX)) && ((this.highlight == null) ? (other!.highlight == null) : ((other!.highlight != null) && (this.highlight! == other!.highlight!)))) && ((this.drawn == null) ? (other!.drawn == null) : ((other!.drawn != null) && (this.drawn! == other!.drawn!)));
	}

	@override
	bool operator ==(Object other) => equals(other);

	int getHashCode() {
		HashCode hash = HashCode();
		hash.add((this.node == null) ? 0 : (identityHashCode(this.node!)));
		hash.add(HashCodeCombine.hashString(this.name));
		hash.add(HashCodeCombine.hashString(this.classes));
		hash.add(HashCodeCombine.combineIntIntIntInt(HashCodeCombine.hashDouble(this.box.x), HashCodeCombine.hashDouble(this.box.y), HashCodeCombine.hashDouble(this.box.width), HashCodeCombine.hashDouble(this.box.height)));
		hash.add(HashCodeCombine.hashDouble(this.labelX));
		hash.add(HashCodeCombine.hashDouble(this.centerY));
		hash.add((this.icon == null) ? 0 : (identityHashCode(this.icon!)));
		hash.add(HashCodeCombine.hashDouble(this.iconX));
		hash.add(HashCodeCombine.hashDouble(this.iconY));
		hash.add(HashCodeCombine.hashString(this.description));
		hash.add(HashCodeCombine.hashDouble(this.descriptionX));
		hash.add((this.highlight == null) ? 0 : HashCodeCombine.combineIntIntIntInt(HashCodeCombine.hashDouble(this.highlight!.x), HashCodeCombine.hashDouble(this.highlight!.y), HashCodeCombine.hashDouble(this.highlight!.width), HashCodeCombine.hashDouble(this.highlight!.height)));
		hash.add((this.drawn == null) ? 0 : HashCodeCombine.combineIntIntIntInt(HashCodeCombine.hashDouble(this.drawn!.x), HashCodeCombine.hashDouble(this.drawn!.y), HashCodeCombine.hashDouble(this.drawn!.width), HashCodeCombine.hashDouble(this.drawn!.height)));
		return hash.toHashCode();
	}

	@override
	int get hashCode => getHashCode();
}
