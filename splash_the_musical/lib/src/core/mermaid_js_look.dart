// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class MermaidJsLook implements IDiagramLook {
	static final MermaidJsLook default_ = MermaidJsLook();

	MermaidJsLook() {
	}

	String get name {
		return "mermaid";
	}

	MermaidValue? get configDefaults {
		return null;
	}

	IThemeProvider? get themes {
		return null;
	}

	List<LookClass> get classes {
		return <LookClass>[];
	}

	LookOptions get options {
		return LookOptions.default_;
	}
}
