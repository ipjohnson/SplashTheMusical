// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class RailroadText {

	static bool isQuoted(Uint16List title_a, int title_o, int title_n) {
		int t14126_p = 0;
		return ((!(title_n == 0)) && (((t14126_p = title_a[title_o]) == 34) || (t14126_p == 39))) && (title_a[title_o + (title_n - 1)] == title_a[title_o]);
	}

	static void unquote(Uint16List quoted_a, int quoted_o, int quoted_n, int notation, PooledChars output) {
		if (notation != 2) {
			RailroadText.unescape(quoted_a, quoted_o, quoted_n, output);
		} else if (quoted_n >= 2) {
			output.addRange(quoted_a, quoted_o + 1, (quoted_n - 1) - 1);
		}
	}

	static String lookaheadText(RailroadLookahead lookahead) {
		if (lookahead == null) {
			throw ArgumentError("ArgumentNullException: lookahead");
		}
		RailroadTerminal? terminal = null;
		RailroadNonterminal? nonterminal = null;
		RailroadSpecial? special = null;
		RailroadLookahead? inner = null;
		RailroadExpression t14127_s;
		String label = ((terminal = ((t14127_s = lookahead.element) is RailroadTerminal) ? (t14127_s as RailroadTerminal?) : null) != null) ? "\"${terminal!.value}\"" : (((nonterminal = t14127_s is RailroadNonterminal ? t14127_s as RailroadNonterminal : null) != null) ? nonterminal!.name : (((special = t14127_s is RailroadSpecial ? t14127_s as RailroadSpecial : null) != null) ? special!.text : (((inner = t14127_s is RailroadLookahead ? t14127_s as RailroadLookahead : null) != null) ? RailroadText.lookaheadText(inner!) : "(...)")));
		return "${lookahead.negative ? "!" : "&"}${label}";
	}

	static void unescape(Uint16List quoted_a, int quoted_o, int quoted_n, PooledChars output) {
		Uint16List content_a = (quoted_n < 2) ? (Uint16List.fromList([])) : quoted_a;
		int content_o = (quoted_n < 2) ? 0 : (quoted_o + 1);
		int content_n = (quoted_n < 2) ? 0 : ((quoted_n - 1) - 1);
		for (int at = 0; at < content_n; at++) {
			int c = content_a[content_o + at];
			if ((c == 92) && ((at + 1) < content_n)) {
				at++;
				int escaped = content_a[content_o + at];
				output.add((escaped == 110) ? 10 : ((escaped == 114) ? 13 : ((escaped == 116) ? 9 : escaped)));
				continue;
			}
			output.add(c);
		}
	}
}
