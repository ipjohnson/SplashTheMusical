// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class RailroadRuleDrawing {
	late String name;
	double y = 0.0;
	double definitionX = 0.0;
	double definitionY = 0.0;
	double baselineY = 0.0;
	double startX = 0.0;
	double endX = 0.0;
	double markerRadius = 0.0;
	late RailroadItem definition;
	String owner = "";

	RailroadRuleDrawing(String Name, double Y, double DefinitionX, double DefinitionY, double BaselineY, double StartX, double EndX, double MarkerRadius, RailroadItem Definition) {
		this.name = Name;
		this.y = Y;
		this.definitionX = DefinitionX;
		this.definitionY = DefinitionY;
		this.baselineY = BaselineY;
		this.startX = StartX;
		this.endX = EndX;
		this.markerRadius = MarkerRadius;
		this.definition = Definition;
	}

	RailroadRuleDrawing._copy(RailroadRuleDrawing other) {
		this.name = other.name;
		this.y = other.y;
		this.definitionX = other.definitionX;
		this.definitionY = other.definitionY;
		this.baselineY = other.baselineY;
		this.startX = other.startX;
		this.endX = other.endX;
		this.markerRadius = other.markerRadius;
		this.definition = other.definition;
		this.owner = other.owner;
	}

	RailroadRuleDrawing copy() {
		return RailroadRuleDrawing._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is RailroadRuleDrawing && this.name == other.name && (this.y == other.y || (this.y.isNaN && other.y.isNaN)) && (this.definitionX == other.definitionX || (this.definitionX.isNaN && other.definitionX.isNaN)) && (this.definitionY == other.definitionY || (this.definitionY.isNaN && other.definitionY.isNaN)) && (this.baselineY == other.baselineY || (this.baselineY.isNaN && other.baselineY.isNaN)) && (this.startX == other.startX || (this.startX.isNaN && other.startX.isNaN)) && (this.endX == other.endX || (this.endX.isNaN && other.endX.isNaN)) && (this.markerRadius == other.markerRadius || (this.markerRadius.isNaN && other.markerRadius.isNaN)) && this.definition == other.definition && this.owner == other.owner;
	}

	@override
	int get hashCode => Object.hash(this.name, this.y, this.definitionX, this.definitionY, this.baselineY, this.startX, this.endX, this.markerRadius, this.definition, this.owner);
}
