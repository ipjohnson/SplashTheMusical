// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class MockupFiles {
	late final Map<String, MockupFile> _ownPresets;
	late final Map<String, MockupFile> _ownLibraries;
	late final Map<String, MockupFile> _presets;
	late final Map<String, MockupLibrary> _libraries;
	static final MockupFiles own = MockupFiles.makeOwn();
	MockupFiles? under = null;
	late final String version;
	late final String defaultPreset;
	late final List<String?> defaultLibraries;
	late final List<MermaidDiagnostic> warnings;

	MockupFiles(MockupFiles? under, Map<String, MockupFile> ownPresets, Map<String, MockupFile> ownLibraries, Map<String, MockupFile> presets, Map<String, MockupLibrary> libraries, String defaultPreset, List<String?> defaultLibraries, List<MermaidDiagnostic> warnings) {
		this.under = under;
		this._ownPresets = ownPresets;
		this._ownLibraries = ownLibraries;
		this._presets = presets;
		this._libraries = libraries;
		this.defaultPreset = defaultPreset;
		this.defaultLibraries = defaultLibraries;
		this.warnings = warnings;
		this.version = MockupFiles.versionOf(under, ownPresets, ownLibraries, defaultPreset, defaultLibraries);
	}

	static MockupFiles makeOwn() {
		Map<String, MockupFile> presets = <String, MockupFile>{};
		(List<String?>, int, int) t19585_r = MockupPresets.names;
		List<String?> t19582_a = t19585_r.$1;
		int t19583_o = t19585_r.$2;
		int t19584_n = t19585_r.$3;
		List<String?> t19586_a = t19582_a;
		int t19587_o = t19583_o;
		int t19588_n = t19584_n;
		for (int t19589_i = 0; t19589_i < t19588_n; t19589_i++) {
			String name = t19586_a[t19587_o + t19589_i]!;
			{
				presets[name] = MockupPresets.own(name)!;
			}
		}
		ResourceLimits limits = ResourceLimits.default_;
		Checkpoint checkpoint = Checkpoint.start(limits, CancellationToken());
		List<MermaidDiagnostic> problems = <MermaidDiagnostic>[];
		Map<String, MockupFile> libraries = <String, MockupFile>{};
		Map<String, MockupLibrary> resolved = <String, MockupLibrary>{};
		List<MermaidDiagnostic> warnings = <MermaidDiagnostic>[];
		MockupFile? standard = null;
		if ((standard = MockupFiles.parseFile("standard", "mockup\ncomponents:\n  AppBar:\n    props:\n      text: \"\"\n      subtitle: \"\"\n      leading_icon: \"\"\n    body:\n      - header.app-bar.toolbar:\n          - IconButton.app-bar-leading-button: { icon: \$leading_icon, if: leading_icon }\n          - .app-bar-text:\n              - h1.app-bar-headline: { text: \$text, if: text }\n              - p.app-bar-subtitle: { text: \$subtitle, if: subtitle }\n          - slot:\n  NavigationRail:\n    props:\n      menu_icon: \"\"\n    body:\n      - nav.navigation-rail:\n          - IconButton.navigation-rail-menu: { icon: \$menu_icon, if: menu_icon }\n          - slot: fab\n          - slot:\n  NavigationBar:\n    body:\n      - nav.navigation-bar:\n          - slot:\n  NavigationDrawer:\n    props:\n      text: \"\"\n    body:\n      - nav.navigation-drawer.sidebar:\n          - h2.navigation-drawer-headline: { text: \$text, if: text }\n          - slot:\n  NavigationDestination:\n    props:\n      text: \"\"\n      icon: \"\"\n      badge: \"\"\n      small_badge: \"false\"\n    body:\n      - .navigation-destination:\n          - .navigation-destination-active-indicator:\n              - icon.navigation-destination-icon: { name: \$icon, if: icon }\n              - Badge.navigation-destination-badge: { text: \$badge, if: badge }\n              - Badge.small.navigation-destination-badge: { if: small_badge }\n          - span.navigation-destination-label-text: { text: \$text, if: text }\n  Tabs:\n    body:\n      - .tabs:\n          - slot:\n  Tab:\n    props:\n      text: \"\"\n      icon: \"\"\n      badge: \"\"\n      small_badge: \"false\"\n    body:\n      - .tab:\n          - icon.tab-icon: { name: \$icon, if: icon }\n          - span.tab-label: { text: \$text, if: text }\n          - Badge.tab-badge: { text: \$badge, if: badge }\n          - Badge.small.tab-badge: { if: small_badge }\n  Card:\n    props:\n      text: \"\"\n      subhead: \"\"\n      supporting_text: \"\"\n      image: \"\"\n    body:\n      - .card:\n          - img.card-image: { alt: \$image, if: image }\n          - h3.card-headline: { text: \$text, if: text }\n          - p.card-subhead: { text: \$subhead, if: subhead }\n          - p.card-supporting-text: { text: \$supporting_text, if: supporting_text }\n          - slot:\n          - .card-buttons:\n              - slot: buttons\n  List:\n    body:\n      - .list:\n          - slot:\n  ListItem:\n    props:\n      text:\n      supporting_text: \"\"\n      trailing_supporting_text: \"\"\n      leading_icon: \"\"\n      leading_avatar: \"\"\n      leading_video_thumbnail: \"\"\n      trailing_icon: \"\"\n    body:\n      - .list-item.item:\n          - img.list-item-leading-video-thumbnail: { alt: \$leading_video_thumbnail, if: leading_video_thumbnail }\n          - .list-item-leading-avatar-container.avatar: { text: \$leading_avatar, if: leading_avatar }\n          - icon.list-item-leading-icon: { name: \$leading_icon, if: leading_icon }\n          - slot: leading\n          - .list-item-text:\n              - span.list-item-headline: \$text\n              - span.list-item-supporting-text: { text: \$supporting_text, if: supporting_text }\n          - span.list-item-trailing-supporting-text: { text: \$trailing_supporting_text, if: trailing_supporting_text }\n          - icon.list-item-trailing-icon: { name: \$trailing_icon, if: trailing_icon }\n          - slot:\n  Dialog:\n    props:\n      text: \"\"\n      icon: \"\"\n      supporting_text: \"\"\n      divider: \"false\"\n    body:\n      - .dialog-scrim.overlay:\n          - .dialog-container.dialog:\n              - icon.dialog-icon: { name: \$icon, if: icon }\n              - h2.dialog-headline: { text: \$text, if: text }\n              - p.dialog-supporting-text: { text: \$supporting_text, if: supporting_text }\n              - slot:\n              - hr.dialog-divider: { if: divider }\n              - .dialog-buttons:\n                  - slot: buttons\n  Menu:\n    body:\n      - .menu:\n          - slot:\n  Divider:\n    body:\n      - hr.divider:\n  DataTable:\n    props:\n      pagination: \"\"\n    body:\n      - .data-table:\n          - table.data-table-table:\n              - slot:\n          - p.data-table-pagination: { text: \$pagination, if: pagination }\n  Button:\n    props:\n      text:\n      icon: \"\"\n    body:\n      - button.button:\n          - icon.button-icon: { name: \$icon, if: icon }\n          - span.button-label-text: \$text\n  IconButton:\n    props:\n      icon:\n      badge: \"\"\n      small_badge: \"false\"\n    body:\n      - button.icon-button:\n          - icon.icon-button-icon: \$icon\n          - Badge.icon-button-badge: { text: \$badge, if: badge }\n          - Badge.small.icon-button-badge: { if: small_badge }\n  Chip:\n    props:\n      text:\n      leading_icon: \"\"\n      trailing_icon: \"\"\n    body:\n      - .chip:\n          - icon.chip-leading-icon: { name: \$leading_icon, if: leading_icon }\n          - span.chip-label-text: \$text\n          - icon.chip-trailing-icon: { name: \$trailing_icon, if: trailing_icon }\n  TextField:\n    props:\n      text: \"\"\n      value: \"\"\n      placeholder: \"\"\n      type: text\n      leading_icon: \"\"\n      trailing_icon: \"\"\n      supporting_text: \"\"\n    body:\n      - .text-field:\n          - .text-field-container:\n              - icon.text-field-leading-icon: { name: \$leading_icon, if: leading_icon }\n              - .text-field-content:\n                  - label.text-field-label-text: { text: \$text, if: text }\n                  - input.text-field-input-text: { type: \$type, value: \$value, placeholder: \$placeholder }\n              - icon.text-field-trailing-icon: { name: \$trailing_icon, if: trailing_icon }\n          - p.text-field-supporting-text: { text: \$supporting_text, if: supporting_text }\n  Checkbox:\n    props:\n      text: \"\"\n      checked: \"false\"\n    body:\n      - label.checkbox:\n          - input.checkbox-container: { type: checkbox, checked: \$checked }\n          - span.checkbox-label-text: { text: \$text, if: text }\n  Radio:\n    props:\n      text: \"\"\n      checked: \"false\"\n    body:\n      - label.radio:\n          - input.radio-icon: { type: radio, checked: \$checked }\n          - span.radio-adjacent-label-text: { text: \$text, if: text }\n  Switch:\n    props:\n      text: \"\"\n      icon: \"\"\n    body:\n      - label.switch:\n          - .switch-track:\n              - .switch-handle:\n                  - icon.switch-icon: { name: \$icon, if: icon }\n          - span.switch-label-text: { text: \$text, if: text }\n  Badge:\n    props:\n      text: \"\"\n    body:\n      - span.badge: \$text\n  Snackbar:\n    props:\n      text:\n      action: \"\"\n      close_icon: \"\"\n    body:\n      - .snackbar:\n          - p.snackbar-supporting-text: \$text\n          - Button.text.snackbar-action: { text: \$action, if: action }\n          - IconButton.snackbar-close-button: { icon: \$close_icon, if: close_icon }\n  ProgressIndicator:\n    props:\n      value: \"0\"\n      max: \"1\"\n    body:\n      - .progress-indicator:\n          - progress.progress-indicator-track: { value: \$value, max: \$max }\n          - .progress-indicator-stop-indicator:", 1, limits, checkpoint, problems)) != null) {
			libraries["standard"] = standard!;
			MockupFiles.resolve("standard", libraries, resolved, <String>[], null, false, MockupParseContext(0, limits, checkpoint, problems), warnings);
		}
		List<MermaidDiagnostic> t19591_l = problems;
		int t19592_n = t19591_l.length;
		for (int t19593_i = 0; t19593_i < t19592_n; t19593_i++) {
			MermaidDiagnostic problem = t19591_l[t19593_i];
			{
				if (problem.severity == 0) {
					throw StateError("STM's library standard has a problem: ${problem.toString()}");
				}
			}
		}
		return MockupFiles(null, presets, libraries, Map<String, MockupFile>.of(presets), resolved, "wireframe", <String?>[], warnings);
	}

	MockupFile? preset(String name) {
		List<MockupFile?> preset = List<MockupFile?>.filled(1, null);
		return (dictionaryTryGetValue<String, MockupFile>(this._presets, name, preset, null)) ? preset[0]! : null;
	}

	MockupLibrary? library(String name) {
		List<MockupLibrary?> library_ = List<MockupLibrary?>.filled(1, null);
		return (dictionaryTryGetValue<String, MockupLibrary>(this._libraries, name, library_, null)) ? library_[0]! : null;
	}

	List<String?> presetNames() {
		return MockupFiles.names<MockupFile>((this.under == null) ? (List<String?>.of(<String?>[...MockupPresets.names.$1.sublist(MockupPresets.names.$2, MockupPresets.names.$2 + MockupPresets.names.$3)], growable: false)) : this.under!.presetNames(), this._ownPresets, this._presets);
	}

	List<String?> libraryNames() {
		return MockupFiles.names<MockupLibrary>((this.under == null) ? (<String?>[]) : this.under!.libraryNames(), this._ownLibraries, this._libraries);
	}

	static List<String?> names<T>(List<String?> under, Map<String, MockupFile> own, Map<String, T> all) {
		List<String> names = <String>[];
		List<String?> t19594_a = under;
		int t19595_o = 0;
		int t19596_n = under.length;
		for (int t19597_i = 0; t19597_i < t19596_n; t19597_i++) {
			String name = t19594_a[t19595_o + t19597_i]!;
			{
				if (all.containsKey(name)) {
					names.add(name);
				}
			}
		}
		List<String?> t19598_a = MockupFiles.sorted<MockupFile>(own);
		int t19599_o = 0;
		int t19600_n = t19598_a.length;
		for (int t19601_i = 0; t19601_i < t19600_n; t19601_i++) {
			String name = t19598_a[t19599_o + t19601_i]!;
			{
				if (!names.contains(name)) {
					names.add(name);
				}
			}
		}
		return List<String?>.of(<String?>[...names], growable: false);
	}

	static List<String?> sorted<T>(Map<String, T>? map) {
		List<String> sorted = <String>[];
		if (map == null) {
			return <String?>[];
		}
		for (final MapEntry(key: name) in map!.entries) {
			{
				sorted.add(name);
			}
		}
		sorted.sort((String t19603_a, String t19604_b) => StringCompareOrdinal.compareOrdinalStringString(t19603_a, t19604_b));
		return List<String?>.of(<String?>[...sorted], growable: false);
	}

	static MockupFiles build(MockupFiles under, Map<String, String>? presets, Map<String, String>? libraries, String? defaultPreset, List<String>? defaultLibraries, MockupFiles? previous) {
		ResourceLimits limits = ResourceLimits.default_;
		Checkpoint checkpoint = Checkpoint.start(limits, CancellationToken());
		List<MermaidDiagnostic> problems = <MermaidDiagnostic>[];
		Map<String, MockupFile> ownPresets = <String, MockupFile>{};
		Map<String, MockupFile> ownLibraries = <String, MockupFile>{};
		List<String?> t19605_a = MockupFiles.sorted<String>(presets);
		int t19606_o = 0;
		int t19607_n = t19605_a.length;
		for (int t19608_i = 0; t19608_i < t19607_n; t19608_i++) {
			String name = t19605_a[t19606_o + t19608_i]!;
			{
				MockupFile? file = null;
				if ((file = MockupFiles.parsed(name, dictionaryGet<String, String>(presets!, name), 0, (previous == null) ? null : previous!._ownPresets, limits, checkpoint, problems)) != null) {
					ownPresets[name] = file!;
				}
			}
		}
		List<String?> t19610_a = MockupFiles.sorted<String>(libraries);
		int t19611_o = 0;
		int t19612_n = t19610_a.length;
		for (int t19613_i = 0; t19613_i < t19612_n; t19613_i++) {
			String name = t19610_a[t19611_o + t19613_i]!;
			{
				if (ownPresets.containsKey(name)) {
					problems.add(MockupFiles.problem("InvalidValue", "'${name}' is given as a preset and as a library. Give each file a name of its own.", name, MockupNamed(), 0));
					continue;
				}
				MockupFile? file = null;
				if ((file = MockupFiles.parsed(name, dictionaryGet<String, String>(libraries!, name), 1, (previous == null) ? null : previous!._ownLibraries, limits, checkpoint, problems)) != null) {
					ownLibraries[name] = file!;
				}
			}
		}
		Map<String, MockupFile> allPresets = Map<String, MockupFile>.of(under._presets);
		Map<String, MockupFile> libraryFiles = <String, MockupFile>{};
		for (final MapEntry(key: name, value: library_) in under._libraries.entries) {
			{
				libraryFiles[name] = library_.file;
			}
		}
		for (final MapEntry(key: name, value: file) in ownPresets.entries) {
			{
				allPresets[name] = file;
				dictionaryRemove(libraryFiles, name);
			}
		}
		for (final MapEntry(key: name, value: file) in ownLibraries.entries) {
			{
				libraryFiles[name] = file;
				dictionaryRemove(allPresets, name);
			}
		}
		String preset = defaultPreset ?? under.defaultPreset;
		if (!allPresets.containsKey(preset)) {
			List<String?> t19618_a = MockupFiles.names<MockupFile>(under.presetNames(), ownPresets, allPresets);
			problems.add(MockupFiles.problem("UnknownPreset", "The default preset '${preset}' is not a preset of the registry. The presets are ${MockupProblems.list(t19618_a, 0, t19618_a.length, "and")}.", null, MockupNamed(), 0));
			preset = "wireframe";
		}
		List<String?> defaults = (defaultLibraries == null) ? under.defaultLibraries : (List<String?>.of(<String?>[...defaultLibraries!], growable: false));
		List<String?> t19619_a = defaults;
		int t19620_o = 0;
		int t19621_n = defaults.length;
		for (int t19622_i = 0; t19622_i < t19621_n; t19622_i++) {
			String name = t19619_a[t19620_o + t19622_i]!;
			{
				if (!libraryFiles.containsKey(name)) {
					problems.add(MockupFiles.problem("UnknownLibrary", "The default library '${name}' is not a library of the registry. ${MockupFiles.librariesSentence(MockupFiles.names<MockupFile>(under.libraryNames(), ownLibraries, libraryFiles))}", null, MockupNamed(), 0));
				}
			}
		}
		List<MermaidDiagnostic> warnings = <MermaidDiagnostic>[];
		Map<String, MockupLibrary> resolved = <String, MockupLibrary>{};
		List<String> path = <String>[];
		MockupParseContext context = MockupParseContext(0, limits, checkpoint, problems);
		if (libraryFiles.containsKey("standard")) {
			MockupFiles.resolve("standard", libraryFiles, resolved, path, previous ?? under, previous != null, context, warnings);
		}
		List<String?> t19623_a = MockupFiles.sorted<MockupFile>(libraryFiles);
		int t19624_o = 0;
		int t19625_n = t19623_a.length;
		for (int t19626_i = 0; t19626_i < t19625_n; t19626_i++) {
			String name = t19623_a[t19624_o + t19626_i]!;
			{
				MockupFiles.resolve(name, libraryFiles, resolved, path, previous ?? under, previous != null, context, warnings);
			}
		}
		List<MermaidDiagnostic> t19627_l = problems;
		int t19628_n = t19627_l.length;
		for (int t19629_i = 0; t19629_i < t19628_n; t19629_i++) {
			MermaidDiagnostic problem = t19627_l[t19629_i];
			{
				if (problem.severity == 0) {
					listAddRange(problems, warnings);
					throw MermaidParseException.ofIReadOnlyList(problems);
				}
			}
		}
		return MockupFiles(under, ownPresets, ownLibraries, allPresets, resolved, preset, defaults, warnings);
	}

	MockupFiles with_(String name, String text) {
		if (this.under == null) {
			Map<String, String> one = <String, String>{};
			one[name] = text;
			return this._presets.containsKey(name) ? MockupFiles.build(this, one, null, null, null, null) : MockupFiles.build(this, null, one, null, null, null);
		}
		Map<String, String> presets = MockupFiles.texts(this._ownPresets);
		Map<String, String> libraries = MockupFiles.texts(this._ownLibraries);
		if (this._ownPresets.containsKey(name) || ((!this._ownLibraries.containsKey(name)) && (this.under!.preset(name) != null))) {
			presets[name] = text;
		} else {
			libraries[name] = text;
		}
		return MockupFiles.build(this.under!, presets, libraries, this.defaultPreset, this.defaultLibraries.cast<String>(), this);
	}

	static Map<String, String> texts(Map<String, MockupFile> files) {
		Map<String, String> texts = <String, String>{};
		for (final MapEntry(key: name, value: file) in files.entries) {
			{
				texts[name] = file.text;
			}
		}
		return texts;
	}

	static MockupFile? parsed(String name, String text, int kind, Map<String, MockupFile>? kept, ResourceLimits limits, Checkpoint checkpoint, List<MermaidDiagnostic> problems) {
		if (text == null) {
			throw ArgumentError("ArgumentNullException: text");
		}
		List<MockupFile?> same = List<MockupFile?>.filled(1, null);
		if (((kept != null) && (dictionaryTryGetValue<String, MockupFile>(kept!, name, same, null))) && (same[0]!.text == text)) {
			return same[0]!;
		}
		if (!CssText.isIdentifier(chars(name), 0, name.length)) {
			problems.add(MockupFiles.problem("InvalidValue", "'${name}' is not a name of a ${(kind == 0) ? "preset" : "library"}. A name is letters, digits, '-' and '_', such as app or design-system, so that a source can write it.", name, MockupNamed(), 0));
			return null;
		}
		List<MermaidDiagnostic> found = <MermaidDiagnostic>[];
		MockupFile? file = MockupFiles.parseFile(name, text, kind, limits, checkpoint, found);
		List<MermaidDiagnostic> t19631_l = found;
		int t19632_n = t19631_l.length;
		for (int t19633_i = 0; t19633_i < t19632_n; t19633_i++) {
			MermaidDiagnostic problem = t19631_l[t19633_i];
			{
				problems.add(MockupProblems.inFile(problem, name));
			}
		}
		return file;
	}

	static MockupFile? parseFile(String name, String text, int kind, ResourceLimits limits, Checkpoint checkpoint, List<MermaidDiagnostic> problems) {
		Int32List bodyStart = Int32List(1);
		if (!PreambleParser.tryParse(chars(text), 0, text.length, MockupDocument(), problems, limits, bodyStart, checkpoint)) {
			return null;
		}
		Int32List keyword = Int32List(1);
		DiagramDetector.detect(chars(text), 0, text.length, bodyStart[0], keyword);
		if (!MockupDocument.startsWithType(chars(text), keyword[0], text.length - keyword[0])) {
			(int, int) t19634_t = MockupFiles.placeOf(text, keyword[0]);
			int line = t19634_t.$1;
			int column = t19634_t.$2;
			problems.add(MockupProblems.error("Yaml", "A ${MockupFiles.kindName(kind)} is a file of the type mockup, so it starts with the line 'mockup', and its ${(kind == 0) ? "'style'" : "'style', 'components' and 'use'"} come after it.", line, column, 0, null));
			return null;
		}
		return MockupParser.parseFile(name, text, kind, MockupParseContext(keyword[0], limits, checkpoint, problems));
	}

	static String kindName(int kind) {
		return (kind == 0) ? "preset" : "library";
	}

	static (int, int) placeOf(String text, int offset) {
		int line = 1;
		int lineStart = 0;
		for (int i = 0; (i < offset) && (i < text.length); i++) {
			if (text.codeUnitAt(i) == 10) {
				line++;
				lineStart = i + 1;
			}
		}
		return (line, (offset - lineStart) + 1);
	}

	static MockupLibrary? resolve(String name, Map<String, MockupFile> files, Map<String, MockupLibrary> resolved, List<String> path, MockupFiles? previous, bool sameLayer, MockupParseContext context, List<MermaidDiagnostic> warnings) {
		List<MockupLibrary?> done = List<MockupLibrary?>.filled(1, null);
		if (dictionaryTryGetValue<String, MockupLibrary>(resolved, name, done, null)) {
			return done[0]!;
		}
		context.checkpoint.check(0, 0);
		MockupFile file = dictionaryGet<String, MockupFile>(files, name);
		path.add(name);
		List<MockupFile> order = <MockupFile>[];
		Map<String, MockupComponent> components = <String, MockupComponent>{};
		List<String> names = <String>[];
		List<MermaidDiagnostic> found = <MermaidDiagnostic>[];
		List<MockupNamed> t19635_l = file.uses;
		int t19636_n = t19635_l.length;
		for (int t19637_i = 0; t19637_i < t19636_n; t19637_i++) {
			MockupNamed use = t19635_l[t19637_i];
			{
				if (!files.containsKey(use.name)) {
					context.diagnostics.add(MockupFiles.problem("UnknownLibrary", "'${use.name}' is not a library. ${MockupFiles.librariesSentence(MockupFiles.sorted<MockupFile>(files))}", name, use, 0));
					continue;
				}
				int at = path.indexOf(use.name);
				if (at >= 0) {
					List<String> through = ListMembers.getRange<String>(path, at + 1, (path.length - at) - 1);
					String t19639_c;
					if (through.length == 0) {
						t19639_c = "The library '${use.name}' uses itself, and a library may not. Write its components in it, and name in 'use' only the libraries it draws from.";
					} else {
						List<String?> t19638_a = List<String?>.of(<String?>[...through], growable: false);
						t19639_c = "The library '${use.name}' uses itself through ${MockupProblems.list(t19638_a, 0, t19638_a.length, "and")}, and a library may not. Move what both need into a library that uses neither.";
					}
					context.diagnostics.add(MockupFiles.problem("InvalidValue", t19639_c, name, use, 0));
					continue;
				}
				MockupLibrary? used = null;
				if ((used = MockupFiles.resolve(use.name, files, resolved, path, previous, sameLayer, context, warnings)) == null) {
					continue;
				}
				MockupFiles.merge(used!, order, components, names, name, use, found);
			}
		}
		List<MockupComponent> t19641_l = file.components;
		int t19642_n = t19641_l.length;
		for (int t19643_i = 0; t19643_i < t19642_n; t19643_i++) {
			MockupComponent component = t19641_l[t19643_i];
			{
				if (dictionaryTryAdd(components, component.name, component)) {
					names.add(component.name);
				} else {
					components[component.name] = component;
				}
			}
		}
		order.add(file);
		path.removeAt(path.length - 1);
		List<MockupLibrary?> standard = List<MockupLibrary?>.filled(1, null);
		MockupLibrary? builtIn = ((name != "standard") && (dictionaryTryGetValue<String, MockupLibrary>(resolved, "standard", standard, null))) ? standard[0]! : null;
		MockupLibrary? kept = null;
		if ((((kept = (previous == null) ? null : previous!.library(name)) != null) && MockupFiles.sameFiles(kept!.order, order)) && (identical(kept!.builtIn, builtIn))) {
			resolved[name] = kept!;
			if (sameLayer) {
				listAddRange(warnings, MockupFiles.keptWarnings(previous!, name));
			}
			return kept!;
		}
		MockupLibrary library_ = MockupLibrary(file, order, components, names, builtIn);
		MockupParser.checkLibrary(library_, context);
		listAddRange(warnings, found);
		resolved[name] = library_;
		return library_;
	}

	static List<MermaidDiagnostic> keptWarnings(MockupFiles previous, String name) {
		List<MermaidDiagnostic> kept = <MermaidDiagnostic>[];
		List<MermaidDiagnostic> t19645_l = previous.warnings;
		int t19646_n = t19645_l.length;
		for (int t19647_i = 0; t19647_i < t19646_n; t19647_i++) {
			MermaidDiagnostic warning = t19645_l[t19647_i];
			{
				if (warning.file == name) {
					kept.add(warning);
				}
			}
		}
		return kept;
	}

	static bool sameFiles(List<MockupFile> first, List<MockupFile> second) {
		if (first.length != second.length) {
			return false;
		}
		for (int i = 0; i < first.length; i++) {
			if (!(identical(first[i], second[i]))) {
				return false;
			}
		}
		return true;
	}

	static void merge(MockupLibrary used, List<MockupFile> order, Map<String, MockupComponent> components, List<String> names, String? user, MockupNamed at, List<MermaidDiagnostic> warnings) {
		List<MockupFile> t19648_l = used.order;
		int t19649_n = t19648_l.length;
		for (int t19650_i = 0; t19650_i < t19649_n; t19650_i++) {
			MockupFile file = t19648_l[t19650_i];
			{
				if (!order.contains(file)) {
					order.add(file);
				}
			}
		}
		List<String> t19651_l = used.names;
		int t19652_n = t19651_l.length;
		for (int t19653_i = 0; t19653_i < t19652_n; t19653_i++) {
			String name = t19651_l[t19653_i];
			{
				MockupComponent component = dictionaryGet<String, MockupComponent>(used.components, name);
				List<MockupComponent?> earlier = List<MockupComponent?>.filled(1, null);
				if (!(dictionaryTryGetValue<String, MockupComponent>(components, name, earlier, null))) {
					components[name] = component;
					names.add(name);
					continue;
				}
				if (!(identical(earlier[0]!, component))) {
					String who = (user == null) ? "the source" : "the library '${user!}'";
					warnings.add(MockupFiles.problem("Shadowed", "${name} is a component of the libraries '${earlier[0]!.file ?? ""}' and '${component.file ?? ""}', and ${who} draws the one of '${component.file ?? ""}', the later in 'use'. Rename one, or name only the library whose ${name} you mean.", user, at, 1));
					components[name] = component;
				}
			}
		}
	}

	static String librariesSentence(List<String?> names) {
		return (names.length == 0) ? "The registry has no libraries. A host gives them by name." : "The libraries are ${MockupProblems.list(names, 0, names.length, "and")}.";
	}

	static MermaidDiagnostic problem(String code, String message, String? file, MockupNamed at, int severity) {
		MermaidDiagnostic t19654_new = MermaidDiagnostic.ofDiagnosticSeverityStringIntInt(severity, message, at.line, at.column);
		t19654_new.code = code;
		t19654_new.file = file;
		return t19654_new;
	}

	static String versionOf(MockupFiles? under, Map<String, MockupFile> presets, Map<String, MockupFile> libraries, String defaultPreset, List<String?> defaultLibraries) {
		int first = 2166136261;
		int second = 3735928559;
		void add(String text) {
			String t19655_l = text;
			int t19656_n = t19655_l.length;
			for (int t19657_i = 0; t19657_i < t19656_n; t19657_i++) {
				int c = t19655_l.codeUnitAt(t19657_i);
				{
					first = ((first ^ (c.toUnsigned(32))) * 16777619).toUnsigned(32);
					second = ((second ^ (c.toUnsigned(32))) * 16777619).toUnsigned(32);
				}
			}
			first = ((first ^ 65535) * 16777619).toUnsigned(32);
			second = ((second ^ 65534) * 16777619).toUnsigned(32);
		}
		add((under == null) ? "" : under!.version);
		List<String?> t19658_a = MockupFiles.sorted<MockupFile>(presets);
		int t19659_o = 0;
		int t19660_n = t19658_a.length;
		for (int t19661_i = 0; t19661_i < t19660_n; t19661_i++) {
			String name = t19658_a[t19659_o + t19661_i]!;
			{
				add("preset");
				add(name);
				add((dictionaryGet<String, MockupFile>(presets, name)).text);
			}
		}
		List<String?> t19662_a = MockupFiles.sorted<MockupFile>(libraries);
		int t19663_o = 0;
		int t19664_n = t19662_a.length;
		for (int t19665_i = 0; t19665_i < t19664_n; t19665_i++) {
			String name = t19662_a[t19663_o + t19665_i]!;
			{
				add("library");
				add(name);
				add((dictionaryGet<String, MockupFile>(libraries, name)).text);
			}
		}
		add(defaultPreset);
		List<String?> t19666_a = defaultLibraries;
		int t19667_o = 0;
		int t19668_n = defaultLibraries.length;
		for (int t19669_i = 0; t19669_i < t19668_n; t19669_i++) {
			String name = t19666_a[t19667_o + t19669_i]!;
			{
				add(name);
			}
		}
		return "${MockupFiles.hex(first)}${MockupFiles.hex(second)}";
	}

	static String hex(int value) {
		Uint16List digits = Uint16List(8);
		for (int i = 7; i >= 0; i--) {
			digits[i] = "0123456789abcdef".codeUnitAt((value & 15).toSigned(32));
			value = value >> 4;
		}
		return String.fromCharCodes(digits, 0, digits.length);
	}
}
