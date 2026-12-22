// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class IconPack {
	static final IconPack mermaidArchitecture = IconPack.makeMermaidArchitecture();
	static final IconPack treeView = IconPack.makeTreeView();
	late final Map<String, MermaidIcon> _icons;
	late final String prefix;

	IconPack(String prefix, List<(String, MermaidIcon)> icons) {
		if (prefix == null) {
			throw ArgumentError("ArgumentNullException: prefix");
		}
		if ((prefix ?? "").isEmpty) {
			throw ArgumentError("ArgumentException: prefix");
		}
		if (icons == null) {
			throw ArgumentError("ArgumentNullException: icons");
		}
		this.prefix = prefix;
		Map<String, MermaidIcon> map = <String, MermaidIcon>{};
		List<(String, MermaidIcon)> t18850_l = icons;
		int t18851_n = t18850_l.length;
		for (int t18852_i = 0; t18852_i < t18851_n; t18852_i++) {
			(String, MermaidIcon) pair = t18850_l[t18852_i];
			{
				String name = pair.$1;
				MermaidIcon icon = pair.$2;
				if (name == null) {
					throw ArgumentError("ArgumentNullException: icons");
				}
				if (icon == null) {
					throw ArgumentError("ArgumentNullException: icons");
				}
				map[name] = icon;
			}
		}
		this._icons = Map<String, MermaidIcon>.of(map);
	}

	static IconPack makeMermaidArchitecture() {
		return MermaidIcons.makeArchitecture();
	}

	static IconPack makeTreeView() {
		return TreeViewIcons.makePack();
	}

	List<String> get names {
		return <String>[...(this._icons.keys)];
	}

	MermaidIcon? getIcon(String name) {
		if (name == null) {
			throw ArgumentError("ArgumentNullException: name");
		}
		return this._icons[name];
	}

	static IconPack fromIconifyJsonStringString(String json, String? prefix) {
		if (json == null) {
			throw ArgumentError("ArgumentNullException: json");
		}
		Int32List t18853_a = Utf8Encoding.uTF8.getBytesString(json);
		return IconPack.fromIconifyJsonByteSpanString(t18853_a, 0, t18853_a.length, prefix);
	}

	static IconPack fromIconifyJsonByteSpanString(Int32List utf8Json_a, int utf8Json_o, int utf8Json_n, String? prefix) {
		IconifySet set;
		try {
			set = IconifyReader.read(utf8Json_a, utf8Json_o, utf8Json_n);
		} catch (t18854_e) {
			if (t18854_e is JsonException) {
				JsonException e = t18854_e;
				throw FormatException("FormatException");
			} else {
				rethrow;
			}
		}
		String? name = ((prefix ?? "").isEmpty) ? set.prefix : prefix!;
		if ((name ?? "").isEmpty) {
			throw FormatException("The Iconify JSON icon set has no prefix, and none was given.");
		}
		Map<String, MermaidIcon> icons = <String, MermaidIcon>{};
		for (final MapEntry(key: iconName, value: raw) in set.icons.entries) {
			{
				String? body = null;
				if ((body = raw.body) != null) {
					icons[iconName] = MermaidIcon.ofStringDoubleDoubleDoubleDoubleIntBoolBool(body!, raw.width ?? (set.width ?? 16.0), raw.height ?? (set.height ?? 16.0), raw.left ?? (set.left ?? 0.0), raw.top ?? (set.top ?? 0.0), raw.rotate, raw.horizontalFlip, raw.verticalFlip);
				}
			}
		}
		for (final String aliasName in set.aliases.keys) {
			{
				MermaidIcon? icon = null;
				if ((!icons.containsKey(aliasName)) && ((icon = IconPack.resolve(aliasName, set, icons, 0)) != null)) {
					icons[aliasName] = icon!;
				}
			}
		}
		return IconPack(name!, List.of(<(String, MermaidIcon)>[...(dictionaryPairs<String, MermaidIcon>(icons))]));
	}

	static MermaidIcon? resolve(String name, IconifySet set, Map<String, MermaidIcon> icons, int depth) {
		List<MermaidIcon?> icon = List<MermaidIcon?>.filled(1, null);
		if (dictionaryTryGetValue<String, MermaidIcon>(icons, name, icon, null)) {
			return icon[0]!;
		}
		List<IconifyIcon?> alias = List<IconifyIcon?>.filled(1, null);
		String? parentName = null;
		MermaidIcon? parent = null;
		if ((((depth > 24) || (!(dictionaryTryGetValue<String, IconifyIcon>(set.aliases, name, alias, null)))) || ((parentName = alias[0]!.parent) == null)) || ((parent = IconPack.resolve(parentName!, set, icons, depth + 1)) == null)) {
			return null;
		}
		return parent!.withAlias(alias[0]!.width, alias[0]!.height, alias[0]!.left, alias[0]!.top, alias[0]!.rotate, alias[0]!.horizontalFlip, alias[0]!.verticalFlip);
	}
}
