// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class ColorSchemeLook implements IDiagramLook {
	static const String BuiltInPrefix = "scheme-";
	late final ColorSchemeTheme _theme;
	RoleColors _roles = RoleColors();
	late String _name;
	late final ColorScheme colors;
	MermaidValue? _configDefaults = null;
	late List<LookClass> _classes;
	LookOptions _options = LookOptions.default_;
	static const int BuiltInCount = 15;
	static final List<ColorSchemeLook?> BuiltInLooks = ColorSchemeLook.buildBuiltInLooks();
	static final List<ColorSchemeLook> BuiltInReadOnly = ColorSchemeLook.BuiltInLooks.cast<ColorSchemeLook>();

	ColorSchemeLook(String name, ColorScheme colors) {
		if (name == null) {
			throw ArgumentError("ArgumentNullException: name");
		}
		if ((name ?? "").isEmpty) {
			throw ArgumentError("ArgumentException: name");
		}
		if (colors == null) {
			throw ArgumentError("ArgumentNullException: colors");
		}
		SchemePalette palette = SchemePalette.from(colors);
		this._name = name;
		this.colors = colors;
		this._theme = ColorSchemeTheme(name, palette);
		Map<String, MermaidValue> t18918_new = <String, MermaidValue>{};
		t18918_new["theme"] = MermaidValue.fromString(name);
		this._configDefaults = MermaidValue.fromEntries(t18918_new);
		this._classes = StatusClasses.for_(palette);
		this._roles = RoleColors.ofStringStringStringString(palette.done.hex, palette.blocked.hex, AnimationRoles.warn(palette.dark), palette.accent.hex);
	}

	RoleColors get roles {
		return this._roles;
	}

	String get name {
		return this._name;
	}

	MermaidValue? get configDefaults {
		return this._configDefaults;
	}

	IThemeProvider get themes {
		return this._theme;
	}

	List<LookClass> get classes {
		return this._classes;
	}

	LookOptions get options {
		return this._options;
	}

	set options(LookOptions value) {
		this._options = value;
	}

	static List<ColorSchemeLook> get builtIn {
		return ColorSchemeLook.BuiltInReadOnly;
	}

	static int builtInIndex(String name) {
		if (!name.startsWith("scheme-")) {
			return -1;
		}
		List<ColorSchemeLook?> looks = ColorSchemeLook.BuiltInLooks;
		for (int i = 0; i < looks.length; i++) {
			if (looks[i]!.name == name) {
				return i;
			}
		}
		return -1;
	}

	static List<ColorSchemeLook?> buildBuiltInLooks() {
		return <ColorSchemeLook?>[ColorSchemeLook.scheme("zinc-light", "#FFFFFF", "#27272A", "#3b82f6", null, "#546072"), ColorSchemeLook.scheme("zinc-dark", "#18181B", "#FAFAFA", "#60a5fa", null, "#AFBAC9"), ColorSchemeLook.scheme("tokyo-night", "#1a1b26", "#a9b1d6", "#7aa2f7", "#7982aa", "#858EB5"), ColorSchemeLook.scheme("tokyo-night-storm", "#24283b", "#a9b1d6", "#7aa2f7", "#7982aa", "#858EB5"), ColorSchemeLook.scheme("tokyo-night-light", "#d5d6db", "#343b58", "#34548a", "#9699a3", "#5D617D"), ColorSchemeLook.scheme("catppuccin-mocha", "#1e1e2e", "#cdd6f4", "#cba6f7", "#9399b2", "#A2A9C3"), ColorSchemeLook.scheme("catppuccin-latte", "#eff1f5", "#4c4f69", "#8839ef", "#9ca0b0", "#707388"), ColorSchemeLook.scheme("nord", "#2e3440", "#d8dee9", "#88c0d0", "#8896af", "#9DA9BE"), ColorSchemeLook.scheme("nord-light", "#eceff4", "#2e3440", "#5e81ac", "#7b88a1", "#677288"), ColorSchemeLook.scheme("dracula", "#282a36", "#f8f8f2", "#bd93f9", "#8899c7", "#A5B2D2"), ColorSchemeLook.scheme("github-light", "#ffffff", "#1f2328", "#0969da", "#59636e", "#4A525C"), ColorSchemeLook.scheme("github-dark", "#0d1117", "#e6edf3", "#4493f8", "#9198a1", "#A7AEB6"), ColorSchemeLook.scheme("solarized-light", "#fdf6e3", "#657b83", "#268bd2", "#93a1a1", "#7B8E91"), ColorSchemeLook.scheme("solarized-dark", "#002b36", "#839496", "#268bd2", "#839496", "#8F9E9E"), ColorSchemeLook.scheme("one-dark", "#282c34", "#abb2bf", "#c678dd", "#828997", "#8D94A1")];
	}

	static ColorSchemeLook scheme(String name, String background, String foreground, String accent, String? muted, String line) {
		ColorScheme t18919_new = ColorScheme(background, foreground);
		t18919_new.accent = accent;
		t18919_new.muted = muted;
		t18919_new.line = line;
		return ColorSchemeLook("scheme-${name}", t18919_new);
	}
}
