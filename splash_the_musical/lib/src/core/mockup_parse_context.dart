// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class MockupParseContext {
	int bodyStart = 0;
	late final ResourceLimits limits;
	Checkpoint checkpoint = Checkpoint();
	late final List<MermaidDiagnostic> diagnostics;
	MockupFiles? _files = null;
	final Set<MermaidDiagnostic> _added = <MermaidDiagnostic>{};

	MockupParseContext(int bodyStart, ResourceLimits limits, Checkpoint checkpoint, List<MermaidDiagnostic> diagnostics) {
		this.bodyStart = bodyStart;
		this.limits = limits;
		this.checkpoint = checkpoint;
		this.diagnostics = diagnostics;
	}

	MockupFiles get files {
		return this._files ?? MockupFiles.own;
	}

	set files(MockupFiles value) {
		this._files = value;
	}

	void add(MermaidDiagnostic diagnostic) {
		if (this._added.add(diagnostic)) {
			this.diagnostics.add(diagnostic);
		}
	}
}
