// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class RequirementKind {
	static const int Requirement = 0;
	static const int FunctionalRequirement = 1;
	static const int InterfaceRequirement = 2;
	static const int PerformanceRequirement = 3;
	static const int PhysicalRequirement = 4;
	static const int DesignConstraint = 5;
}
