// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class MermaidBufferPool {
	static const int DefaultMaxRetainedBytes = 1048576;
	late final List<RenderScratch?> _retained;
	static final MermaidBufferPool none = MermaidBufferPool(0, 0);
	int maxRetainedBytes = 0;

	MermaidBufferPool(int? maxRetained, int maxRetainedBytes) {
		int retained = maxRetained ?? 1;
		if (retained < 0) {
			throw ArgumentError("ArgumentOutOfRangeException: maxRetained");
		}
		if (maxRetainedBytes < 0) {
			throw ArgumentError("ArgumentOutOfRangeException: maxRetainedBytes");
		}
		this._retained = List<RenderScratch?>.filled(retained, null);
		this.maxRetainedBytes = maxRetainedBytes;
	}

	int get maxRetained {
		return this._retained.length;
	}

	int get count {
		int count = 0;
		for (int i = 0; i < this._retained.length; i++) {
			if (this._retained[i] != null) {
				count++;
			}
		}
		return count;
	}

	RenderScratch rent() {
		for (int i = 0; i < this._retained.length; i++) {
			RenderScratch? scratch = null;
			if ((scratch = (() {
				List<RenderScratch?> t8_atomic = this._retained;
				RenderScratch? t9_atomic = t8_atomic[i];
				t8_atomic[i] = null;
				return t9_atomic;
			})()) != null) {
				return scratch!;
			}
		}
		return RenderScratch();
	}

	void return_(RenderScratch scratch) {
		if (this._retained.length == 0) {
			return;
		}
		scratch.release();
		if (scratch.retainedBytes > this.maxRetainedBytes) {
			scratch.trim();
		}
		for (int i = 0; i < this._retained.length; i++) {
			if ((() {
				List<RenderScratch?> t10_atomic = this._retained;
				RenderScratch? t11_atomic = t10_atomic[i];
				if (identical(t11_atomic, null)) {
					t10_atomic[i] = scratch;
				}
				return t11_atomic;
			})() == null) {
				return;
			}
		}
	}
}
