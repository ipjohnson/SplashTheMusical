// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class DiagramNotDrawnException implements Exception {
	final String message;
	late final String diagramType;

	DiagramNotDrawnException(String diagramType) : message = "STM parses and writes the ${diagramType} diagram but does not draw it yet." {
		this.diagramType = diagramType;
	}
}
