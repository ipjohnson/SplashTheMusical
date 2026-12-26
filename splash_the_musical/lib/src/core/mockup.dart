// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class Mockup {
	static const String DiagnosticId = "STM0001";
	static final Mermaid default_ = Mermaid(null, <IDiagramModule>[MockupModule.instance], null, null, null, null, null, null, null, null);

	static IDiagramModule get module {
		return MockupModule.instance;
	}

	static IDiagramModule moduleWith(MockupRegistry registry) {
		if (registry == null) {
			throw ArgumentError("ArgumentNullException: registry");
		}
		return (identical(registry, MockupRegistry.default_)) ? MockupModule.instance : (MockupModule(registry.files));
	}

	static String get reference {
		return MockupReference.text;
	}

	static String? fromHtml(String html, List<MermaidDiagnostic> diagnostics, double canvasWidth) {
		if (html == null) {
			throw ArgumentError("ArgumentNullException: html");
		}
		if (diagnostics == null) {
			throw ArgumentError("ArgumentNullException: diagnostics");
		}
		if (!((canvasWidth > 0.0) && (canvasWidth <= 100000.0))) {
			throw ArgumentError("ArgumentOutOfRangeException: canvasWidth");
		}
		return MockupFromHtml.convert(html, canvasWidth, diagnostics, ResourceLimits.default_);
	}
}
