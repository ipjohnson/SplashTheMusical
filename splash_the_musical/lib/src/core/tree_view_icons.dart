// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class TreeViewIcons {
	static const String Prefix = "mermaid-treeview";

	static MermaidIcon makeFolder() {
		return MermaidIcon.ofStringDoubleDoubleDoubleDoubleIntBoolBool("<path fill=\"currentColor\" d=\"M10.59 4.59A2 2 0 0 0 9.17 4H4a2 2 0 0 0-2 2v12a2 2 0 0 0 2 2h16a2 2 0 0 0 2-2V8a2 2 0 0 0-2-2h-7.17z\"/>", 24.0, 24.0, 0.0, 0.0, 0, false, false);
	}

	static MermaidIcon makeFile() {
		return MermaidIcon.ofStringDoubleDoubleDoubleDoubleIntBoolBool("<path fill=\"currentColor\" fill-rule=\"evenodd\" d=\"M6 2a2 2 0 0 0-2 2v16a2 2 0 0 0 2 2h12a2 2 0 0 0 2-2V8.83a2 2 0 0 0-.59-1.42l-4.82-4.82A2 2 0 0 0 13.17 2H6Zm7.5 1.9l4.6 4.6h-3.6a1 1 0 0 1-1-1V3.9Z\" clip-rule=\"evenodd\"/>", 24.0, 24.0, 0.0, 0.0, 0, false, false);
	}

	static IconPack get pack {
		return IconPack.treeView;
	}

	static IconPack makePack() {
		return IconPack("mermaid-treeview", <(String, MermaidIcon)>[("folder", TreeViewIcons.makeFolder()), ("file", TreeViewIcons.makeFile())]);
	}

	static (double, double, double, double) outline(MermaidIcon icon) {
		if (icon == null) {
			throw ArgumentError("ArgumentNullException: icon");
		}
		if (identical(icon, TreeViewIcons.pack.getIcon("folder"))) {
			return (2.0, 4.0, 20.0, 16.0);
		}
		if (identical(icon, TreeViewIcons.pack.getIcon("file"))) {
			return (4.0, 2.0, 16.0, 20.0);
		}
		(double, double, double, double, String?) t16033_t = icon.drawing();
		double left = t16033_t.$1;
		double top = t16033_t.$2;
		double width = t16033_t.$3;
		double height = t16033_t.$4;
		return (left, top, width, height);
	}

	static String? for_(String? icon, String name, int nodeType, TreeViewDiagramConfig config) {
		String pack = config.defaultIconPack ?? "";
		if (icon == "none") {
			return null;
		}
		if (!((icon ?? "").isEmpty)) {
			return TreeViewIcons.qualify(icon!, pack);
		}
		if (!(config.showIcons ?? false)) {
			return null;
		}
		String? detected = null;
		if ((nodeType == 0) && (((detected = TreeViewIcons.detect(name, config)) != null) && (detected!.length > 0))) {
			return (detected! == "none") ? null : TreeViewIcons.qualify(detected!, pack);
		}
		return "mermaid-treeview:${(nodeType == 1) ? "folder" : "file"}";
	}

	static String? detect(String name, TreeViewDiagramConfig config) {
		List<String?> byName = List<String?>.filled(1, null);
		Map<String, String>? names = null;
		if ((((names = config.filenameIcons) != null) && (dictionaryTryGetValue<String, String>(names!, name, byName, null))) && (byName[0]!.length > 0)) {
			return byName[0]!;
		}
		int dot = name.lastIndexOf(String.fromCharCode(46));
		Map<String, String>? extensions = null;
		if ((dot <= 0) || ((extensions = config.extensionIcons) == null)) {
			return null;
		}
		String extension = InvariantCase.toLowerInvariantString(name.substring(dot, name.length));
		List<String?> withDot = List<String?>.filled(1, null);
		List<String?> withoutDot = List<String?>.filled(1, null);
		return (dictionaryTryGetValue<String, String>(extensions!, extension, withDot, null)) ? withDot[0]! : ((dictionaryTryGetValue<String, String>(extensions!, extension.substring(1, extension.length), withoutDot, null)) ? withoutDot[0]! : null);
	}

	static String qualify(String icon, String defaultPack) {
		return icon.contains(String.fromCharCode(58)) ? icon : (((TreeViewIcons.pack.getIcon(icon) != null) || (defaultPack.length == 0)) ? "mermaid-treeview:${icon}" : "${defaultPack}:${icon}");
	}
}
