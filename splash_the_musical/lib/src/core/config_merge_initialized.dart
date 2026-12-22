// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class ConfigMergeInitialized {
	late MermaidValue siteWithoutVariables;
	late String themeName;
	MermaidValue? themeOverrides = null;
	late IThemeProvider themes;
	ConfigMergeInitializedVariables? _variables = null;
	late final MermaidValue siteCopy;
	late final MermaidValue delta;
	MermaidValue? initializedVariables = null;
	late final List<String> secure;
	MermaidValue? theme = null;

	ConfigMergeInitialized(MermaidValue siteWithoutVariables, MermaidValue siteCopy, MermaidValue delta, MermaidValue? initializedVariables, List<String> secure, String themeName, MermaidValue? themeOverrides, IThemeProvider themes) {
		this.siteWithoutVariables = siteWithoutVariables;
		this.themeName = themeName;
		this.themeOverrides = themeOverrides;
		this.themes = themes;
		this.siteCopy = siteCopy;
		this.delta = delta;
		this.initializedVariables = initializedVariables;
		this.secure = secure;
		this.theme = siteWithoutVariables.getItem("theme");
	}

	MermaidValue get site {
		MermaidValue? variables = null;
		return ((variables = this.siteVariables().site) != null) ? ConfigMerge.with_(this.siteWithoutVariables, "themeVariables", variables!) : ConfigMerge.without(this.siteWithoutVariables, "themeVariables");
	}

	MermaidValue? get copiedVariables {
		return this.siteVariables().copied;
	}

	ConfigMergeInitializedVariables siteVariables() {
		ConfigMergeInitializedVariables? variables = null;
		if ((variables = this._variables) != null) {
			return variables!;
		}
		MermaidValue computed = this.themes.getThemeVariables(this.themeName, this.themeOverrides);
		MermaidValue? site = (computed == null) ? null : ConfigMerge.assignKey(null, computed, 2);
		ConfigMergeInitializedVariables made = ConfigMergeInitializedVariables(site, (site == null) ? null : ConfigMerge.assignKey(null, site!, 2));
		return (() {
			ConfigMergeInitializedVariables? t1_atomic = this._variables;
			if (identical(t1_atomic, null)) {
				this._variables = made;
			}
			return t1_atomic;
		})() ?? made;
	}
}
