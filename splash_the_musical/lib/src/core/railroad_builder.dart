// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class RailroadBuilder {
	late final RailroadDocument _document;

	RailroadBuilder(int notation, String? title) {
		RailroadDocument t13902_new = RailroadDocument();
		t13902_new.notation = notation;
		t13902_new.diagramTitle = title;
		this._document = t13902_new;
	}

	RailroadBuilder rule(String name, RailroadExpression definition) {
		if (name == null) {
			throw ArgumentError("ArgumentNullException: name");
		}
		if (definition == null) {
			throw ArgumentError("ArgumentNullException: definition");
		}
		RailroadRule t13903_new = RailroadRule();
		t13903_new.name = name;
		t13903_new.definition = definition;
		this._document.rules.add(t13903_new);
		return this;
	}

	RailroadDocument build() {
		return this._document;
	}

	static RailroadTerminal terminal(String value) {
		RailroadTerminal t13904_new = RailroadTerminal();
		t13904_new.value = value ?? (throw ArgumentError("ArgumentNullException: value"));
		return t13904_new;
	}

	static RailroadNonterminal nonterminal(String name) {
		RailroadNonterminal t13905_new = RailroadNonterminal();
		t13905_new.name = name ?? (throw ArgumentError("ArgumentNullException: name"));
		return t13905_new;
	}

	static RailroadSpecial special(String text) {
		RailroadSpecial t13906_new = RailroadSpecial();
		t13906_new.text = text ?? (throw ArgumentError("ArgumentNullException: text"));
		return t13906_new;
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
		RailroadOptional t13907_new = RailroadOptional();
		t13907_new.element = element ?? (throw ArgumentError("ArgumentNullException: element"));
		return t13907_new;
	}

	static RailroadRepetition zeroOrMore(RailroadExpression element) {
		RailroadRepetition t13908_new = RailroadRepetition();
		t13908_new.element = element ?? (throw ArgumentError("ArgumentNullException: element"));
		t13908_new.min = 0;
		return t13908_new;
	}

	static RailroadRepetition oneOrMore(RailroadExpression element) {
		RailroadRepetition t13909_new = RailroadRepetition();
		t13909_new.element = element ?? (throw ArgumentError("ArgumentNullException: element"));
		t13909_new.min = 1;
		return t13909_new;
	}

	static RailroadRepetition repeat(RailroadExpression element, int min, int? max) {
		RailroadRepetition t13910_new = RailroadRepetition();
		t13910_new.element = element ?? (throw ArgumentError("ArgumentNullException: element"));
		t13910_new.min = min;
		t13910_new.max = max;
		return t13910_new;
	}

	static RailroadLookahead and(RailroadExpression element) {
		RailroadLookahead t13911_new = RailroadLookahead();
		t13911_new.element = element ?? (throw ArgumentError("ArgumentNullException: element"));
		return t13911_new;
	}

	static RailroadLookahead not(RailroadExpression element) {
		RailroadLookahead t13912_new = RailroadLookahead();
		t13912_new.element = element ?? (throw ArgumentError("ArgumentNullException: element"));
		t13912_new.negative = true;
		return t13912_new;
	}

	static RailroadExclusion except(RailroadExpression element, RailroadExpression except) {
		RailroadExclusion t13913_new = RailroadExclusion();
		t13913_new.element = element ?? (throw ArgumentError("ArgumentNullException: element"));
		t13913_new.except = except ?? (throw ArgumentError("ArgumentNullException: except"));
		return t13913_new;
	}

	static List<RailroadExpression?> checked(List<RailroadExpression?> items) {
		if (items == null) {
			throw ArgumentError("ArgumentNullException: items");
		}
		List<RailroadExpression?> t13914_a = items;
		int t13915_o = 0;
		int t13916_n = items.length;
		for (int t13917_i = 0; t13917_i < t13916_n; t13917_i++) {
			RailroadExpression item = t13914_a[t13915_o + t13917_i]!;
			{
				if (item == null) {
					throw ArgumentError("ArgumentNullException: items");
				}
			}
		}
		return items;
	}
}
