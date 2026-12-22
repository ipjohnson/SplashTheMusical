// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class Mockup {
	static const String DiagnosticId = "STM0001";
	static final Mermaid default_ = Mermaid(null, <IDiagramModule>[MockupModule.instance], null, null, null, null, null, null, null, null);

	static IDiagramModule get module {
		return MockupModule.instance;
	}

	static String get reference {
		return MockupReference.text;
	}
}
