// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class SequenceDbActor {
	late final String name;
	late final String description;
	bool wrap = false;
	late final String type;
	SequenceDbBox? box = null;
	String? prevActor = null;
	String? nextActor = null;
	final List<String> links = <String>[];

	SequenceDbActor(String name, String description, bool wrap, String type) {
		this.name = name;
		this.description = description;
		this.wrap = wrap;
		this.type = type;
	}

	void addLink(String label) {
		if (this.links.contains(label)) {
			return;
		}
		List<int> index = List<int>.filled(1, 0);
		if (!SequenceDbActor.isArrayIndex(label, index)) {
			this.links.add(label);
			return;
		}
		int at = 0;
		List<int> other = List<int>.filled(1, 0);
		while (((at < this.links.length) && SequenceDbActor.isArrayIndex(this.links[at], other)) && (other[0] < index[0])) {
			at++;
		}
		this.links.insert(at, label);
	}

	static bool isArrayIndex(String key, List<int> index) {
		index[0] = 0;
		return ((((key.length > 0) && ((key.length == 1) || (key.codeUnitAt(0) != 48))) && SequenceDbActor.isAsciiDigits(key)) && IntParse.tryParseUIntStringIntOutUInt(key, 0, index)) && (index[0] != 4294967295);
	}

	static bool isAsciiDigits(String key) {
		String t14588_l = key;
		int t14589_n = t14588_l.length;
		for (int t14590_i = 0; t14590_i < t14589_n; t14590_i++) {
			int c = t14588_l.codeUnitAt(t14590_i);
			{
				if (!CharIsAscii.isAsciiDigit(c)) {
					return false;
				}
			}
		}
		return true;
	}
}
