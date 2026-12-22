// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class ArchitectureLayout extends DiagramLayout {
	late final List<ArchitectureEdgeDrawing> edges;
	late final List<ArchitectureServiceDrawing> services;
	late final List<ArchitectureJunctionDrawing> junctions;
	late final List<ArchitectureGroupDrawing> groups;
	double fontSize = 0.0;

	ArchitectureLayout(double width, double? height, SvgViewBox viewBox, List<ArchitectureEdgeDrawing> edges, List<ArchitectureServiceDrawing> services, List<ArchitectureJunctionDrawing> junctions, List<ArchitectureGroupDrawing> groups, double fontSize) : super(width, height) {
		this.viewBox = viewBox;
		this.edges = edges;
		this.services = services;
		this.junctions = junctions;
		this.groups = groups;
		this.fontSize = fontSize;
	}
}
