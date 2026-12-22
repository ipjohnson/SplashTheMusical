// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class AnimationRoles {
	static const double GraphicContrast = 3.0;
	static const double TextContrast = 4.5;
	late final List<RolePaint?> _roles;
	late final String background;
	RolePaint neutral = RolePaint();
	late final String border;
	RolePaint node = RolePaint();

	AnimationRoles(SchemeColor background, List<RolePaint?> roles, RolePaint neutral, String border, RolePaint node) {
		this.background = background.hex;
		this.node = node;
		this._roles = roles;
		this.neutral = neutral;
		this.border = border;
	}

	static RoleColors get light {
		return RoleColors.ofStringStringStringString("#59a14f", "#e15759", "#f28e2b", "#4e79a7");
	}

	static String name(int role) {
		return (role == 0) ? "ok" : ((role == 1) ? "fail" : ((role == 2) ? "warn" : "info"));
	}

	RolePaint getItem(int role) {
		return this._roles[role]!;
	}

	RolePaint ofNullableAnimationRole(int? role) {
		return (role != null) ? this.getItem(role!) : this.neutral;
	}

	static AnimationRoles fromMermaidValueIDiagramLook(MermaidValue? themeVariables, IDiagramLook? look) {
		return AnimationRoles.fromMermaidValueNullableRoleColors(themeVariables, AnimationRoles.ofIDiagramLook(look));
	}

	static AnimationRoles fromMermaidValueNullableRoleColors(MermaidValue? themeVariables, RoleColors? own) {
		SchemeColor background = AnimationRoles.opaque(AnimationRoles.variable(themeVariables, "background"), SchemeColor.white);
		bool dark = background.luminance < 0.18;
		RoleColors colors = own ?? (dark ? AnimationRoles.brighter(AnimationRoles.light) : AnimationRoles.light);
		SchemeColor text = AnimationRoles.opaque(AnimationRoles.variable(themeVariables, "primaryTextColor") ?? AnimationRoles.variable(themeVariables, "textColor"), dark ? SchemeColor.white : SchemeColor.black);
		SchemeColor line = AnimationRoles.opaque(AnimationRoles.variable(themeVariables, "lineColor"), text);
		List<RolePaint?> roles = <RolePaint?>[AnimationRoles.paint(AnimationRoles.opaque(colors.ok, text), background), AnimationRoles.paint(AnimationRoles.opaque(colors.fail, text), background), AnimationRoles.paint(AnimationRoles.opaque(colors.warn, text), background), AnimationRoles.paint(AnimationRoles.opaque(colors.info, text), background)];
		RolePaint neutral = RolePaint.ofStringString(background.hex, SchemeColor.readable(text, <SchemeColor?>[background], 0, 1, 4.5).hex);
		SchemeColor fill = AnimationRoles.opaque(AnimationRoles.variable(themeVariables, "mainBkg") ?? AnimationRoles.variable(themeVariables, "primaryColor"), background);
		SchemeColor outline = AnimationRoles.opaque(AnimationRoles.variable(themeVariables, "nodeBorder") ?? AnimationRoles.variable(themeVariables, "primaryBorderColor"), line);
		return AnimationRoles(background, roles, neutral, SchemeColor.readable(line, <SchemeColor?>[background], 0, 1, 3.0).hex, RolePaint.ofStringString(fill.hex, outline.hex));
	}

	static RoleColors? ofIDiagramLook(IDiagramLook? look) {
		StmLook? stm = null;
		ColorSchemeLook? scheme = null;
		return ((stm = look is StmLook ? look as StmLook : null) != null) ? stm!.roles : (((scheme = look is ColorSchemeLook ? look as ColorSchemeLook : null) != null) ? scheme!.roles : null);
	}

	static String warn(bool dark) {
		return dark ? Khroma.lighten(AnimationRoles.light.warn, 18.0) : AnimationRoles.light.warn;
	}

	static RolePaint paint(SchemeColor color, SchemeColor background) {
		SchemeColor solid = SchemeColor.readable(color, <SchemeColor?>[background], 0, 1, 3.0);
		return RolePaint.ofStringString(solid.hex, SchemeColor.readable(SchemeColor.white, <SchemeColor?>[solid], 0, 1, 4.5).hex);
	}

	static RoleColors brighter(RoleColors colors) {
		return RoleColors.ofStringStringStringString(Khroma.lighten(colors.ok, 18.0), Khroma.lighten(colors.fail, 18.0), Khroma.lighten(colors.warn, 18.0), Khroma.lighten(colors.info, 18.0));
	}

	static String? variable(MermaidValue? variables, String name) {
		List<MermaidValue?> value = List<MermaidValue?>.filled(1, null);
		MermaidValue? map = null;
		return (((((map = variables) != null) && (map!.kind == 5)) && (dictionaryTryGetValue<String, MermaidValue>(map!.entries, name, value, null))) && (value[0]!.kind == 3)) ? value[0]!.string : null;
	}

	static SchemeColor opaque(String? color, SchemeColor fallback) {
		Float64List r = Float64List(1);
		Float64List g = Float64List(1);
		Float64List b = Float64List(1);
		Float64List a = Float64List(1);
		if ((color == null) || (!Khroma.tryRgba(StringTrim.trimString(color!), r, g, b, a))) {
			return fallback;
		}
		a[0] = MathClamp.clampDoubleDoubleDouble(a[0], 0.0, 1.0);
		return SchemeColor.mix(SchemeColor.fromRgb(r[0], g[0], b[0]), SchemeColor.white, a[0]);
	}
}
