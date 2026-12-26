// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class IconRegistry implements IIconProvider {
	late final Map<String, IconPack> _packs;
	static final IconRegistry default_ = IconRegistry.makeDefault();

	IconRegistry(List<IconPack> packs) {
		if (packs == null) {
			throw ArgumentError("ArgumentNullException: packs");
		}
		Map<String, IconPack> map = <String, IconPack>{};
		List<IconPack> t19032_l = packs;
		int t19033_n = t19032_l.length;
		for (int t19034_i = 0; t19034_i < t19033_n; t19034_i++) {
			IconPack pack = t19032_l[t19034_i];
			{
				if (pack == null) {
					throw ArgumentError("ArgumentNullException: packs");
				}
				map[pack.prefix] = pack;
			}
		}
		this._packs = Map<String, IconPack>.of(map);
	}

	static IconRegistry makeDefault() {
		return IconRegistry(<IconPack>[MermaidIcons.architecture]);
	}

	List<String> get prefixes {
		return <String>[...(this._packs.keys)];
	}

	IconRegistry withPacks(List<IconPack> packs) {
		if (packs == null) {
			throw ArgumentError("ArgumentNullException: packs");
		}
		return IconRegistry(<IconPack>[...(this._packs.values), ...packs]);
	}

	MermaidIcon? getIcon(String name) {
		if (name == null) {
			throw ArgumentError("ArgumentNullException: name");
		}
		List<IconPack?> pack = List<IconPack?>.filled(1, null);
		(String, String)? t19035_p;
		return (((t19035_p = IconRegistry.split(name)) != null) && (dictionaryTryGetValue<String, IconPack>(this._packs, t19035_p!.$1, pack, null))) ? pack[0]!.getIcon(t19035_p!.$2) : null;
	}

	static (String, String)? split(String value) {
		bool t19036_t = value.startsWith(String.fromCharCode(64));
		Uint16List text_a = t19036_t ? chars(value) : chars(value);
		int text_o = t19036_t ? 1 : 0;
		int text_n = t19036_t ? (value.length - 1) : value.length;
		List<String?> parts = value.split(String.fromCharCode(58));
		if ((parts.length > 3) || (value.startsWith(String.fromCharCode(64)) && (parts.length < 3))) {
			return null;
		}
		if (parts.length > 1) {
			String? prefix = parts[parts.length - 2]!;
			String? name = parts[parts.length - 1]!;
			return ((prefix!.length > 0) && (name!.length > 0)) ? (prefix!, name!) : null;
		}
		int dash = SpanIndexOf.indexOfCharSpanChar(text_a, text_o, text_n, 45);
		return ((dash > 0) && (dash < (text_n - 1))) ? (String.fromCharCodes(text_a, text_o, text_o + dash), String.fromCharCodes(text_a, text_o + (dash + 1), (text_o + (dash + 1)) + (text_n - (dash + 1)))) : null;
	}
}
