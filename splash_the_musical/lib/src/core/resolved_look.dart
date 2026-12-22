// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class ResolvedLook {
	late final List<StyleClass?> _classes;
	late final IDiagramLook look;
	bool perCall = false;
	late final IThemeProvider themes;
	MermaidValue? configDefaults = null;
	ILookRules? rules = null;
	late final LookOptions options;
	RoleColors? roles = null;
	late final ConfigSite site;

	ResolvedLook(IDiagramLook look, IThemeProvider themes, MermaidValue? siteConfig, bool perCall) {
		if (look == null) {
			throw ArgumentError("ArgumentNullException: look");
		}
		String t18931_b = look.name;
		if (t18931_b == null) {
			throw ArgumentError("ArgumentNullException: look");
		}
		this.look = look;
		this.perCall = perCall;
		IThemeProvider? own = null;
		this.themes = ((own = look.themes) != null) ? (LookThemes(own!, themes)) : themes;
		this.configDefaults = look.configDefaults;
		StmLook? stm = null;
		this.rules = ((stm = look is StmLook ? look as StmLook : null) != null) ? stm!.rules : (look is ILookRules ? look as ILookRules : null);
		this.options = look.options ?? LookOptions.default_;
		this.roles = AnimationRoles.ofIDiagramLook(look);
		List<LookClass> classes = look.classes ?? (<LookClass>[]);
		this._classes = List<StyleClass?>.filled(classes.length, null);
		for (int i = 0; i < this._classes.length; i++) {
			LookClass c = classes[i];
			this._classes[i] = StyleClass(c.name, c.styles ?? (<String>[]), c.textStyles ?? (<String>[]));
		}
		this.site = this.siteOf(siteConfig);
	}

	ConfigSite siteOf(MermaidValue? siteConfig) {
		return ConfigSite(ConfigMerge.underSite(this.configDefaults, siteConfig), this.themes, this.rules, this.options.sheen != null, this.roles);
	}

	List<StyleClass> classes(List<StyleClass> diagram) {
		if (this._classes.length == 0) {
			return diagram;
		}
		List<StyleClass> merged = <StyleClass>[];
		List<StyleClass?> t18933_a = this._classes;
		int t18934_o = 0;
		int t18935_n = this._classes.length;
		for (int t18936_i = 0; t18936_i < t18935_n; t18936_i++) {
			StyleClass styleClass = t18933_a[t18934_o + t18936_i]!;
			{
				if (!ResolvedLook.hasClass(diagram, styleClass.id)) {
					merged.add(styleClass);
				}
			}
		}
		listAddRange(merged, diagram);
		return merged;
	}

	static bool hasClass(List<StyleClass> classes, String id) {
		List<StyleClass> t18937_l = classes;
		int t18938_n = t18937_l.length;
		for (int t18939_i = 0; t18939_i < t18938_n; t18939_i++) {
			StyleClass styleClass = t18937_l[t18939_i];
			{
				if (styleClass.id == id) {
					return true;
				}
			}
		}
		return false;
	}
}
