// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class C4Builder {
	late final C4Document _document;
	late final List<C4Statement> _statements;

	C4Builder.ofC4DiagramKindString(int kind, String? title) {
		C4Document t7533_new = C4Document();
		t7533_new.kind = kind;
		t7533_new.diagramTitle = title;
		this._document = t7533_new;
		this._statements = this._document.statements;
	}

	C4Builder.ofList(List<C4Statement> statements) {
		this._document = C4Document();
		this._statements = statements;
	}

	C4Builder element(int kind, String alias, List<String?> arguments_) {
		this._statements.add(C4Element(kind, C4Builder.arguments(alias, arguments_)));
		return this;
	}

	C4Builder boundary(int kind, String alias, String label, void Function(C4Builder) inside, List<String?> arguments_) {
		if (inside == null) {
			throw ArgumentError("ArgumentNullException: inside");
		}
		C4Boundary boundary = C4Boundary(kind, C4Builder.arguments(alias, List<String?>.of(<String?>[label, ...arguments_], growable: false)));
		inside(C4Builder.ofList(boundary.statements));
		this._statements.add(boundary);
		return this;
	}

	C4Builder relation(int kind, String from, String to, String label, List<String?> arguments_) {
		this._statements.add(C4Relation(kind, C4Builder.arguments(from, List<String?>.of(<String?>[to, label, ...arguments_], growable: false))));
		return this;
	}

	C4Document build() {
		return this._document;
	}

	static List<C4Argument> arguments(String first, List<String?> rest) {
		if (rest == null) {
			throw ArgumentError("ArgumentNullException: rest");
		}
		List<C4Argument> arguments_ = <C4Argument>[C4Argument.ofString(first)];
		List<String?> t7534_a = rest;
		int t7535_o = 0;
		int t7536_n = rest.length;
		for (int t7537_i = 0; t7537_i < t7536_n; t7537_i++) {
			String value = t7534_a[t7535_o + t7537_i]!;
			{
				arguments_.add(C4Argument.ofString(value));
			}
		}
		return arguments_;
	}
}
