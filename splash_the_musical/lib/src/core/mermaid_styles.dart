// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class MermaidStyles {
	ScopedStylesheet? _stylesheet = null;
	ScopedMarkup? _markers = null;
	ScopedMarkup? _lookDefinitions = null;
	Object? _layoutValue = null;
	List<AttributeStylesCompiledRules?>? _compiledRules = null;
	ThemeStyles? _ownTheme = null;
	late final MermaidStyleKey key;
	late final MermaidConfig config;

	MermaidStyles(MermaidStyleKey key, MermaidConfig config) {
		this.key = key;
		this.config = config;
	}

	static MermaidStyleKey get unkeyed {
		return MermaidStyleKey.unkeyed;
	}

	String get diagramType {
		return this.key.diagramType;
	}

	static MermaidStyles resolve(MermaidStyleKey key) {
		return MermaidStyles(key, MermaidConfig.fromMerged(ConfigMerge.applyConfigSiteMermaidValueString(key.site, key.documentConfig, key.diagramType)));
	}

	static MermaidStyles forConfig(MermaidConfig config) {
		return MermaidStyles(MermaidStyles.unkeyed, config);
	}

	ScopedStylesheet get stylesheet {
		ScopedStylesheet? stylesheet = null;
		if ((stylesheet = this._stylesheet) != null) {
			return stylesheet!;
		}
		ThemeStyles theme = this.theme();
		ScopedStylesheet made = ScopedStylesheet(theme.before, SvgWriter.scopeStyle(this.typeRules()), theme.after, SvgWriter.scopeStyle(MermaidStylesheet.fonts(this.config)));
		{
			if (identical(this._stylesheet, null)) {
				this._stylesheet = made;
			}
		}
		return this._stylesheet!;
	}

	ScopedMarkup markers<TState>(TState state, void Function(SvgWriter, TState) write) {
		ScopedMarkup? markers = null;
		if ((markers = this._markers) != null) {
			return markers!;
		}
		{
			ScopedMarkup t10_atomic = SvgWriter.recordFragment<TState>(state, write);
			if (identical(this._markers, null)) {
				this._markers = t10_atomic;
			}
		}
		return this._markers!;
	}

	ScopedMarkup lookDefinitions<TState>(TState state, void Function(SvgWriter, TState) write) {
		ScopedMarkup? definitions = null;
		if ((definitions = this._lookDefinitions) != null) {
			return definitions!;
		}
		{
			ScopedMarkup t11_atomic = SvgWriter.recordFragment<TState>(state, write);
			if (identical(this._lookDefinitions, null)) {
				this._lookDefinitions = t11_atomic;
			}
		}
		return this._lookDefinitions!;
	}

	T layoutValue<TState, T>(TState state, T Function(TState) create, T? Function(Object) read) {
		Object? kept = null;
		T? value = null;
		if (((kept = this._layoutValue) != null) && ((value = read(kept!)) != null)) {
			return (value as T);
		}
		{
			T t12_atomic = create(state);
			if (identical(this._layoutValue, null)) {
				this._layoutValue = t12_atomic;
			}
		}
		return read(this._layoutValue!) ?? (throw StateError("The styles keep a layout value of another class."));
	}

	List<AttributeStylesCompiledRules?> get compiledRules {
		List<AttributeStylesCompiledRules?>? rules = null;
		if ((rules = this._compiledRules) != null) {
			return rules!;
		}
		ThemeStyles theme = this.theme();
		List<AttributeStylesCompiledRules?> made = <AttributeStylesCompiledRules?>[theme.beforeRules, AttributeStylesCompiledRules.compile(this.typeRules(), 65536), theme.afterRules, AttributeStylesCompiledRules.compile(MermaidStylesheet.fonts(this.config), 196608)];
		{
			if (identical(this._compiledRules, null)) {
				this._compiledRules = made;
			}
		}
		return this._compiledRules!;
	}

	List<CssRule> typeRules() {
		List<CssRule> own = (this.key.module == null) ? (<CssRule>[]) : this.key.module!.styleRules(this.config);
		if ((this.key.site.lookRules == null) && (!this.key.site.lookSheen)) {
			return own;
		}
		List<CssRule> rules = List.of(own);
		ILookRules? look = null;
		if ((look = this.key.site.lookRules) != null) {
			listAddRange(rules, look!.typeRules(this.diagramType, this.config));
		}
		if (this.key.site.lookSheen) {
			rules.add(MermaidStylesheet.lookSheen);
		}
		return rules;
	}

	ThemeStyles theme() {
		return (identical(this.key, MermaidStyles.unkeyed)) ? (this._ownTheme = this._ownTheme ?? (ThemeStyles(this.config.themeVariables))) : this.key.site.themeStyles(this.config.themeVariables);
	}
}
