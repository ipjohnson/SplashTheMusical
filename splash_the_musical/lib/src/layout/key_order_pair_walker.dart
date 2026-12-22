// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class KeyOrderPairWalker {
	KeyOrder? skip = null;
	KeyOrderWalker _first = KeyOrderWalker();
	KeyOrderWalker _second = KeyOrderWalker();
	bool _inSecond = false;
	int current = 0;

	KeyOrderPairWalker.ofKeyOrderWalkerKeyOrderWalkerKeyOrder(KeyOrderWalker first, KeyOrderWalker second, KeyOrder? skip) {
		this._first = first.copy();
		this._second = second.copy();
		this.skip = skip;
	}

	KeyOrderPairWalker();

	KeyOrderPairWalker._copy(KeyOrderPairWalker other) {
		this.skip = other.skip;
		this._first = other._first.copy();
		this._second = other._second.copy();
		this._inSecond = other._inSecond;
		this.current = other.current;
	}

	KeyOrderPairWalker copy() {
		return KeyOrderPairWalker._copy(this);
	}

	KeyOrderPairWalker getEnumerator() {
		return this.copy();
	}

	bool moveNext() {
		if (!this._inSecond) {
			if (this._first.moveNext()) {
				this.current = this._first.current;
				return true;
			}
			this._inSecond = true;
		}
		while (this._second.moveNext()) {
			int key = this._second.current;
			if ((this.skip == null) || (!this.skip!.contains(key))) {
				this.current = key;
				return true;
			}
		}
		return false;
	}
}
