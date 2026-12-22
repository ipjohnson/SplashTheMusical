// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class WardleyGroup implements IWardleyShape {
	String? class_ = null;
	String? nodeId = null;
	String? _owner = null;
	final List<IWardleyShape> children = <IWardleyShape>[];
	ShapeBounds? extent = null;
	ShapeBounds? mark = null;

	WardleyGroup(String? Class, String? NodeId) {
		this.class_ = Class;
		this.nodeId = NodeId;
	}

	WardleyGroup._copy(WardleyGroup other) {
		this.class_ = other.class_;
		this.nodeId = other.nodeId;
		this._owner = other._owner;
		this.extent = other.extent;
		this.mark = other.mark;
	}

	WardleyGroup copy() {
		return WardleyGroup._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is WardleyGroup && this.class_ == other.class_ && this.nodeId == other.nodeId && this._owner == other._owner && this.children == other.children && this.extent == other.extent && this.mark == other.mark;
	}

	@override
	int get hashCode => Object.hash(this.class_, this.nodeId, this._owner, this.children, this.extent, this.mark);

	String? get owner {
		return this._owner;
	}

	set owner(String? value) {
		this._owner = value;
	}
}
