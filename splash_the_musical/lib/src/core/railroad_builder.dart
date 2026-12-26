// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class RailroadBuilder {
	late final RailroadDocument _document;

	RailroadBuilder(int notation, String? title) {
		RailroadDocument t14071_new = RailroadDocument();
		t14071_new.notation = notation;
		t14071_new.diagramTitle = title;
		this._document = t14071_new;
	}

	RailroadBuilder rule(String name, RailroadExpression definition) {
		if (name == null) {
			throw ArgumentError("ArgumentNullException: name");
		}
		if (definition == null) {
			throw ArgumentError("ArgumentNullException: definition");
		}
		RailroadRule t14072_new = RailroadRule();
		t14072_new.name = name;
		t14072_new.definition = definition;
		this._document.rules.add(t14072_new);
		return this;
	}

	RailroadDocument build() {
		return this._document;
	}

	static RailroadTerminal terminal(String value) {
		RailroadTerminal t14073_new = RailroadTerminal();
		t14073_new.value = value ?? (throw ArgumentError("ArgumentNullException: value"));
		return t14073_new;
	}

	static RailroadNonterminal nonterminal(String name) {
		RailroadNonterminal t14074_new = RailroadNonterminal();
		t14074_new.name = name ?? (throw ArgumentError("ArgumentNullException: name"));
		return t14074_new;
	}

	static RailroadSpecial special(String text) {
		RailroadSpecial t14075_new = RailroadSpecial();
		t14075_new.text = text ?? (throw ArgumentError("ArgumentNullException: text"));
		return t14075_new;
	}

	static RailroadSequence sequence(List<RailroadExpression?> elements) {
		RailroadSequence sequence = RailroadSequence();
		listAddRange(sequence.elements, RailroadBuilder.checked(elements).cast<RailroadExpression>());
		return sequence;
	}

	static RailroadChoice choice(List<RailroadExpression?> alternatives) {
		RailroadChoice choice = RailroadChoice();
		listAddRange(choice.alternatives, RailroadBuilder.checked(alternatives).cast<RailroadExpression>());
		return choice;
	}

	static RailroadOptional optional(RailroadExpression element) {
		RailroadOptional t14076_new = RailroadOptional();
		t14076_new.element = element ?? (throw ArgumentError("ArgumentNullException: element"));
		return t14076_new;
	}

	static RailroadRepetition zeroOrMore(RailroadExpression element) {
		RailroadRepetition t14077_new = RailroadRepetition();
		t14077_new.element = element ?? (throw ArgumentError("ArgumentNullException: element"));
		t14077_new.min = 0;
		return t14077_new;
	}

	static RailroadRepetition oneOrMore(RailroadExpression element) {
		RailroadRepetition t14078_new = RailroadRepetition();
		t14078_new.element = element ?? (throw ArgumentError("ArgumentNullException: element"));
		t14078_new.min = 1;
		return t14078_new;
	}

	static RailroadRepetition repeat(RailroadExpression element, int min, int? max) {
		RailroadRepetition t14079_new = RailroadRepetition();
		t14079_new.element = element ?? (throw ArgumentError("ArgumentNullException: element"));
		t14079_new.min = min;
		t14079_new.max = max;
		return t14079_new;
	}

	static RailroadLookahead and(RailroadExpression element) {
		RailroadLookahead t14080_new = RailroadLookahead();
		t14080_new.element = element ?? (throw ArgumentError("ArgumentNullException: element"));
		return t14080_new;
	}

	static RailroadLookahead not(RailroadExpression element) {
		RailroadLookahead t14081_new = RailroadLookahead();
		t14081_new.element = element ?? (throw ArgumentError("ArgumentNullException: element"));
		t14081_new.negative = true;
		return t14081_new;
	}

	static RailroadExclusion except(RailroadExpression element, RailroadExpression except) {
		RailroadExclusion t14082_new = RailroadExclusion();
		t14082_new.element = element ?? (throw ArgumentError("ArgumentNullException: element"));
		t14082_new.except = except ?? (throw ArgumentError("ArgumentNullException: except"));
		return t14082_new;
	}

	static List<RailroadExpression?> checked(List<RailroadExpression?> items) {
		if (items == null) {
			throw ArgumentError("ArgumentNullException: items");
		}
		List<RailroadExpression?> t14083_a = items;
		int t14084_o = 0;
		int t14085_n = items.length;
		for (int t14086_i = 0; t14086_i < t14085_n; t14086_i++) {
			RailroadExpression item = t14083_a[t14084_o + t14086_i]!;
			{
				if (item == null) {
					throw ArgumentError("ArgumentNullException: items");
				}
			}
		}
		return items;
	}
}
