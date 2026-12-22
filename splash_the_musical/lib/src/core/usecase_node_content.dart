// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class UsecaseNodeContent {
	int kind = 0;
	late String actorType;
	bool business = false;
	String? stereotype = null;
	List<UsecaseJsonRow>? rows = null;
	String? boundaryType = null;
	String? icon = null;
	double cellWrapWidth = 200.0;

	UsecaseNodeContent(int Kind, String ActorType, bool Business, String? Stereotype, List<UsecaseJsonRow>? Rows, String? BoundaryType, String? Icon) {
		this.kind = Kind;
		this.actorType = ActorType;
		this.business = Business;
		this.stereotype = Stereotype;
		this.rows = Rows;
		this.boundaryType = BoundaryType;
		this.icon = Icon;
	}

	UsecaseNodeContent._copy(UsecaseNodeContent other) {
		this.kind = other.kind;
		this.actorType = other.actorType;
		this.business = other.business;
		this.stereotype = other.stereotype;
		this.rows = other.rows;
		this.boundaryType = other.boundaryType;
		this.icon = other.icon;
		this.cellWrapWidth = other.cellWrapWidth;
	}

	UsecaseNodeContent copy() {
		return UsecaseNodeContent._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is UsecaseNodeContent && this.kind == other.kind && this.actorType == other.actorType && this.business == other.business && this.stereotype == other.stereotype && this.rows == other.rows && this.boundaryType == other.boundaryType && this.icon == other.icon && (this.cellWrapWidth == other.cellWrapWidth || (this.cellWrapWidth.isNaN && other.cellWrapWidth.isNaN));
	}

	@override
	int get hashCode => Object.hash(this.kind, this.actorType, this.business, this.stereotype, this.rows, this.boundaryType, this.icon, this.cellWrapWidth);
}
