// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class RailroadItem {
	int kind = 0;
	double width = 0.0;
	double height = 0.0;
	double up = 0.0;
	double down = 0.0;
	bool placed = false;
	double x = 0.0;
	double y = 0.0;
	String text = "";
	String owner = "";
	List<RailroadItem> children = <RailroadItem>[];
	List<RailroadPath> paths = <RailroadPath>[];

	RailroadItem(int Kind, double Width, double Height, double Up, double Down) {
		this.kind = Kind;
		this.width = Width;
		this.height = Height;
		this.up = Up;
		this.down = Down;
	}

	RailroadItem._copy(RailroadItem other) {
		this.kind = other.kind;
		this.width = other.width;
		this.height = other.height;
		this.up = other.up;
		this.down = other.down;
		this.placed = other.placed;
		this.x = other.x;
		this.y = other.y;
		this.text = other.text;
		this.owner = other.owner;
		this.children = other.children;
		this.paths = other.paths;
	}

	RailroadItem copy() {
		return RailroadItem._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is RailroadItem && this.kind == other.kind && (this.width == other.width || (this.width.isNaN && other.width.isNaN)) && (this.height == other.height || (this.height.isNaN && other.height.isNaN)) && (this.up == other.up || (this.up.isNaN && other.up.isNaN)) && (this.down == other.down || (this.down.isNaN && other.down.isNaN)) && this.placed == other.placed && (this.x == other.x || (this.x.isNaN && other.x.isNaN)) && (this.y == other.y || (this.y.isNaN && other.y.isNaN)) && this.text == other.text && this.owner == other.owner && this.children == other.children && this.paths == other.paths;
	}

	@override
	int get hashCode => Object.hash(this.kind, this.width, this.height, this.up, this.down, this.placed, this.x, this.y, this.text, this.owner, this.children, this.paths);
}
