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
		List<ScopedMarkup?> t21595_r = List<ScopedMarkup?>.filled(1, null);
		t21595_r[0] = this._before;
		ScopedMarkup t21596_v;
		try {
			t21596_v = ThemeStyles.once<ScopedMarkup>(t21595_r, this.themeVariables, (MermaidValue? variables) => SvgWriter.scopeStyle(MermaidStylesheet.before(variables)));
		} finally {
			this._before = t21595_r[0];
		}
		return t21596_v;
	}

	ScopedMarkup get after {
		List<ScopedMarkup?> t21598_r = List<ScopedMarkup?>.filled(1, null);
		t21598_r[0] = this._after;
		ScopedMarkup t21599_v;
		try {
			t21599_v = ThemeStyles.once<ScopedMarkup>(t21598_r, this.themeVariables, (MermaidValue? variables) => SvgWriter.scopeStyle(MermaidStylesheet.after(variables)));
		} finally {
			this._after = t21598_r[0];
		}
		return t21599_v;
	}

	AttributeStylesCompiledRules get beforeRules {
		List<AttributeStylesCompiledRules?> t21601_r = List<AttributeStylesCompiledRules?>.filled(1, null);
		t21601_r[0] = this._beforeRules;
		AttributeStylesCompiledRules t21602_v;
		try {
			t21602_v = ThemeStyles.once<AttributeStylesCompiledRules>(t21601_r, this.themeVariables, (MermaidValue? variables) => AttributeStylesCompiledRules.compile(MermaidStylesheet.before(variables), 0));
		} finally {
			this._beforeRules = t21601_r[0];
		}
		return t21602_v;
	}

	AttributeStylesCompiledRules get afterRules {
		List<AttributeStylesCompiledRules?> t21604_r = List<AttributeStylesCompiledRules?>.filled(1, null);
		t21604_r[0] = this._afterRules;
		AttributeStylesCompiledRules t21605_v;
		try {
			t21605_v = ThemeStyles.once<AttributeStylesCompiledRules>(t21604_r, this.themeVariables, (MermaidValue? variables) => AttributeStylesCompiledRules.compile(MermaidStylesheet.after(variables), 131072));
		} finally {
			this._afterRules = t21604_r[0];
		}
		return t21605_v;
	}

	static T once<T>(List<T?> field, MermaidValue? variables, T Function(MermaidValue?) make) {
		T? made = null;
		if ((made = field[0]) != null) {
			return (made as T);
		}
		{
			T t13_atomic = make(variables);
			if (identical(field[0], null)) {
				field[0] = t13_atomic;
			}
		}
		return (field[0] as T);
	}
}
