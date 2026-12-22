// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract interface class IDiagramLook {

	String get name;

	MermaidValue? get configDefaults;

	IThemeProvider? get themes;

	List<LookClass> get classes;

	LookOptions get options;
}
