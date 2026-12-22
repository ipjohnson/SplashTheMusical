// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class ResourceGuard {
	late ResourceLimits _limits;
	Checkpoint _checkpoint = Checkpoint();
	int _statements = 0;

	ResourceGuard.ofResourceLimitsCheckpoint(ResourceLimits limits, Checkpoint checkpoint) {
		this._limits = limits;
		this._checkpoint = checkpoint;
	}

	ResourceGuard();

	ResourceGuard._copy(ResourceGuard other) {
		this._limits = other._limits;
		this._checkpoint = other._checkpoint;
		this._statements = other._statements;
	}

	ResourceGuard copy() {
		return ResourceGuard._copy(this);
	}

	ResourceLimits get limits {
		return this._limits;
	}

	Checkpoint get checkpoint {
		return this._checkpoint;
	}

	static ResourceGuard startCharSpanDiagramParseContext(Uint16List source_a, int source_o, int source_n, DiagramParseContext context) {
		return ResourceGuard.startCharSpanResourceLimitsCheckpoint(source_a, source_o, source_n, context.limits, context.checkpoint);
	}

	static ResourceGuard startCharSpanResourceLimits(Uint16List source_a, int source_o, int source_n, ResourceLimits limits) {
		return ResourceGuard.startCharSpanResourceLimitsCheckpoint(source_a, source_o, source_n, limits, Checkpoint.start(limits, CancellationToken.none));
	}

	static ResourceGuard startCharSpanResourceLimitsCheckpoint(Uint16List source_a, int source_o, int source_n, ResourceLimits limits, Checkpoint checkpoint) {
		if (source_n > limits.maxInputLength) {
			throw MermaidResourceLimitException("MaxInputLength", source_n, limits.maxInputLength, 0, 0);
		}
		return ResourceGuard.ofResourceLimitsCheckpoint(limits, checkpoint);
	}

	void statement(SourceCursor cursor) {
		this._statements++;
		if (this._statements > this._limits.maxLines) {
			throw ResourceGuard.exceeded("MaxLines", this._statements, this._limits.maxLines, cursor);
		}
		int longestLine = cursor.longestLine;
		if (longestLine > this._limits.maxLineLength) {
			throw ResourceGuard.exceeded("MaxLineLength", longestLine, this._limits.maxLineLength, cursor);
		}
		this._checkpoint.check(cursor.line, cursor.column);
	}

	void elements(int count, SourceCursor cursor) {
		if (count > this._limits.maxElements) {
			throw ResourceGuard.exceeded("MaxElements", count, this._limits.maxElements, cursor);
		}
	}

	void depth(int depth, SourceCursor cursor) {
		if (depth > this._limits.maxRecursionDepth) {
			throw ResourceGuard.exceeded("MaxRecursionDepth", depth, this._limits.maxRecursionDepth, cursor);
		}
	}

	static void nodesAfterLayout(int count, ResourceLimits limits) {
		if (count > (limits.maxNodesAfterLayout)) {
			throw MermaidResourceLimitException("MaxNodesAfterLayout", count, limits.maxNodesAfterLayout, 0, 0);
		}
	}

	static void outputLength(int length, ResourceLimits limits) {
		if (length > (limits.maxOutputLength)) {
			throw MermaidResourceLimitException("MaxOutputLength", length, limits.maxOutputLength, 0, 0);
		}
	}

	static MermaidResourceLimitException exceeded(String name, int observed, int limit, SourceCursor cursor) {
		return MermaidResourceLimitException(name, observed, limit, cursor.line, cursor.column);
	}
}
