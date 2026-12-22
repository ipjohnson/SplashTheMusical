// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class VennLayoutStepInlineStyle {
	final List<CssDeclaration> _declarations = <CssDeclaration>[];

	void set(String property, String? value) {
		int at = this._declarations.indexWhere((CssDeclaration d) => d.property == property);
		if ((value ?? "").isEmpty) {
			if (at >= 0) {
				this._declarations.removeAt(at);
			}
			return;
		}
		CssDeclaration? declaration = CssDeclaration.fromSource(chars("${property}:${value!}"), 0, "${property}:${value!}".length, false) ?? (value!.contains(String.fromCharCode(40)) ? CssDeclaration.fromThemeStringStringBool(property, value!, false) : null);
		if (declaration == null) {
			return;
		}
		if (at >= 0) {
			this._declarations[at] = declaration!;
		} else {
			this._declarations.add(declaration!);
		}
	}

	List<CssDeclaration?> get declarations {
		return List<CssDeclaration?>.of(<CssDeclaration?>[...this._declarations], growable: false);
	}

	bool get isEmpty {
		return this._declarations.length == 0;
	}
}
