// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class ThemeStyles {
	MermaidValue? themeVariables = null;
	ScopedMarkup? _before = null;
	ScopedMarkup? _after = null;
	AttributeStylesCompiledRules? _beforeRules = null;
	AttributeStylesCompiledRules? _afterRules = null;

	ThemeStyles(MermaidValue? themeVariables) {
		this.themeVariables = themeVariables;
	}

	ScopedMarkup get before {
		List<ScopedMarkup?> t22541_r = List<ScopedMarkup?>.filled(1, null);
		t22541_r[0] = this._before;
		ScopedMarkup t22542_v;
		try {
			t22542_v = ThemeStyles.once<ScopedMarkup>(t22541_r, this.themeVariables, (MermaidValue? variables) => SvgWriter.scopeStyle(MermaidStylesheet.before(variables)));
		} finally {
			this._before = t22541_r[0];
		}
		return t22542_v;
	}

	ScopedMarkup get after {
		List<ScopedMarkup?> t22544_r = List<ScopedMarkup?>.filled(1, null);
		t22544_r[0] = this._after;
		ScopedMarkup t22545_v;
		try {
			t22545_v = ThemeStyles.once<ScopedMarkup>(t22544_r, this.themeVariables, (MermaidValue? variables) => SvgWriter.scopeStyle(MermaidStylesheet.after(variables)));
		} finally {
			this._after = t22544_r[0];
		}
		return t22545_v;
	}

	AttributeStylesCompiledRules get beforeRules {
		List<AttributeStylesCompiledRules?> t22547_r = List<AttributeStylesCompiledRules?>.filled(1, null);
		t22547_r[0] = this._beforeRules;
		AttributeStylesCompiledRules t22548_v;
		try {
			t22548_v = ThemeStyles.once<AttributeStylesCompiledRules>(t22547_r, this.themeVariables, (MermaidValue? variables) => AttributeStylesCompiledRules.compile(MermaidStylesheet.before(variables), 0));
		} finally {
			this._beforeRules = t22547_r[0];
		}
		return t22548_v;
	}

	AttributeStylesCompiledRules get afterRules {
		List<AttributeStylesCompiledRules?> t22550_r = List<AttributeStylesCompiledRules?>.filled(1, null);
		t22550_r[0] = this._afterRules;
		AttributeStylesCompiledRules t22551_v;
		try {
			t22551_v = ThemeStyles.once<AttributeStylesCompiledRules>(t22550_r, this.themeVariables, (MermaidValue? variables) => AttributeStylesCompiledRules.compile(MermaidStylesheet.after(variables), 131072));
		} finally {
			this._afterRules = t22550_r[0];
		}
		return t22551_v;
	}

	static T once<T>(List<T?> field, MermaidValue? variables, T Function(MermaidValue?) make) {
		T? made = null;
		if ((made = field[0]) != null) {
			return (made as T);
		}
		{
			T t15_atomic = make(variables);
			if (identical(field[0], null)) {
				field[0] = t15_atomic;
			}
		}
		return (field[0] as T);
	}
}
