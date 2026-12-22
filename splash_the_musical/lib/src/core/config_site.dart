// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class ConfigSite {
	ConfigMergeInitialized? _initialized = null;
	ConditionalWeakTable<MermaidValue, ThemeStyles>? _themeStyles = null;
	MermaidValue? options = null;
	late final IThemeProvider themes;
	ILookRules? lookRules = null;
	bool lookSheen = false;
	RoleColors? lookRoles = null;
	int hash = 0;

	ConfigSite(MermaidValue? options, IThemeProvider themes, ILookRules? lookRules, bool lookSheen, RoleColors? lookRoles) {
		this.options = options;
		this.themes = themes;
		this.lookRules = lookRules;
		this.lookSheen = lookSheen;
		this.lookRoles = lookRoles;
		this.hash = ConfigHash.of(options);
	}

	ConfigMergeInitialized get initialized {
		ConfigMergeInitialized? initialized = null;
		if ((initialized = this._initialized) != null) {
			return initialized!;
		}
		ConfigMergeInitialized made = ConfigMerge.initialize(this.options, this.themes);
		return (() {
			ConfigMergeInitialized? t2_atomic = this._initialized;
			if (identical(t2_atomic, null)) {
				this._initialized = made;
			}
			return t2_atomic;
		})() ?? made;
	}

	ThemeStyles themeStyles(MermaidValue? themeVariables) {
		if (themeVariables == null) {
			return ThemeStyles(null);
		}
		ConditionalWeakTable<MermaidValue, ThemeStyles>? table = this._themeStyles;
		if (table == null) {
			{
				ConditionalWeakTable<MermaidValue, ThemeStyles> t3_atomic = ConditionalWeakTable<MermaidValue, ThemeStyles>((MermaidValue t5942_a, MermaidValue t5943_b) => identical(t5942_a, t5943_b), (MermaidValue t5944_k) => identityHashCode(t5944_k));
				if (identical(this._themeStyles, null)) {
					this._themeStyles = t3_atomic;
				}
			}
			table = this._themeStyles!;
		}
		return table!.getValue(themeVariables!, (MermaidValue variables) => ThemeStyles(variables));
	}

	bool sameAs(ConfigSite other) {
		return (identical(this, other)) || ((((((this.hash == other.hash) && (identical(this.themes, other.themes))) && (identical(this.lookRules, other.lookRules))) && (this.lookSheen == other.lookSheen)) && ((this.lookRoles == null) ? (other.lookRoles == null) : ((other.lookRoles != null) && (this.lookRoles! == other.lookRoles!)))) && ((this.options == null) ? (other.options == null) : ((other.options != null) && (this.options! == other.options!))));
	}
}
