// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class DiagramParseContext {
	late final List<MermaidDiagnostic> _diagnostics;
	late final String diagramType;
	int bodyStart = 0;
	late final ResourceLimits limits;
	Checkpoint checkpoint = Checkpoint();

	DiagramParseContext.ofStringIntResourceLimitsListCancellationToken(String diagramType, int bodyStart, ResourceLimits limits, List<MermaidDiagnostic> diagnostics, CancellationToken cancellationToken) {
		this.initOfStringIntResourceLimitsListCheckpoint(diagramType, bodyStart, limits, diagnostics, Checkpoint.start(limits, cancellationToken));
	}

	DiagramParseContext.ofStringIntResourceLimitsListCheckpoint(String diagramType, int bodyStart, ResourceLimits limits, List<MermaidDiagnostic> diagnostics, Checkpoint checkpoint) {
		this.initOfStringIntResourceLimitsListCheckpoint(diagramType, bodyStart, limits, diagnostics, checkpoint);
	}

	CancellationToken get cancellationToken {
		return this.checkpoint.cancellationToken;
	}

	List<MermaidDiagnostic> get diagnostics {
		return this._diagnostics;
	}

	List<MermaidDiagnostic> get diagnosticList {
		return this._diagnostics;
	}

	void add(MermaidDiagnostic diagnostic) {
		this._diagnostics.add(diagnostic);
	}

	void addErrorStringIntInt(String message, int line, int column) {
		this._diagnostics.add(MermaidDiagnostic.ofDiagnosticSeverityStringIntInt(0, message, line, column));
	}

	void addErrorStringIntIntInt(String message, int line, int column, int length) {
		MermaidDiagnostic t8535_new = MermaidDiagnostic.ofDiagnosticSeverityStringIntInt(0, message, line, column);
		t8535_new.length = length;
		this._diagnostics.add(t8535_new);
	}

	static int tokenLength(Uint16List text_a, int text_o, int text_n, int start, int length) {
		if (start >= text_n) {
			return 0;
		}
		int t8536_s = length.clamp(0, text_n - start);
		Uint16List token_a = text_a;
		int token_o = text_o + start;
		int token_n = t8536_s;
		int t8537_p = CharSpan.trimEndCharSpan(token_a, token_o, token_n);
		int t8538_o = t8537_p ~/ 67108864;
		int t8539_n = t8537_p % 67108864;
		Uint16List trimmed_a = token_a;
		int trimmed_o = t8538_o;
		int trimmed_n = t8539_n;
		return (trimmed_n == 0) ? token_n : trimmed_n;
	}

	void initOfStringIntResourceLimitsListCheckpoint(String diagramType, int bodyStart, ResourceLimits limits, List<MermaidDiagnostic> diagnostics, Checkpoint checkpoint) {
		if (diagramType == null) {
			throw ArgumentError("ArgumentNullException: diagramType");
		}
		if (limits == null) {
			throw ArgumentError("ArgumentNullException: limits");
		}
		if (diagnostics == null) {
			throw ArgumentError("ArgumentNullException: diagnostics");
		}
		this.diagramType = diagramType;
		this.bodyStart = bodyStart;
		this.limits = limits;
		this._diagnostics = diagnostics;
		this.checkpoint = checkpoint;
	}
}
