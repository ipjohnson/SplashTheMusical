// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../commands.dart';

abstract final class StmCommand {
	static const String Usage = "usage: stm render [input] [-o output] [--look name] [--theme name] [--config file] [--attributes] [--ending name] [--state name] [--data name=file]\n       stm render [input] -o file.png [--png] [--scale n] [--font file]... [--look name] [--theme name] [--config file] [--ending name]\n       stm render spec.yaml|data.toml [-o output] [--focus trail] [--look name] [--theme name] [--config file] [--attributes]\n       stm render --animated [input] -o folder [--look name] [--theme name] [--config file] [--ending name]\n       stm render --bundle [input] [-o output] [--look name] [--theme name] [--config file] [--ending name]\n       stm render input.mockup [--preset name=file]... [--library name=file]... [--default-preset name] [--default-library name]...\n       stm parse [input]\n       stm format [input] [-o output]\n       stm animate --expand [input]\n       stm animate --resolve [input]\n       stm animate --check [input] [--json]\n       stm mockup --reference\n       stm mockup --check [input] [--json] [--preset name=file]... [--library name=file]... [--default-preset name] [--default-library name]...\n       stm mockup --components [--json] [--preset name=file]... [--library name=file]... [--default-preset name] [--default-library name]...\n       stm mockup --from-html [input] [--width px]\n       stm version\n\nrender  parses the diagram and writes its SVG, or its PNG\nparse   prints the diagnostics of the diagram, and exits with 1 when it does not parse. Of a .mockup file it\n        prints the source in its canonical form, and the diagnostics to stderr\nformat  parses the diagram and writes it back as Mermaid text\nanimate reads the animation block of the front matter:\n        --expand prints the source with its preset, steps or highlights replaced by the tracks and marks they expand to\n        --resolve prints the resolved animation as JSON: its steps with their labels, and its tracks with\n        absolute times and the elements each target names\n        --check prints each problem of the block as a compiler does, and exits with 1 on an error. --json\n        prints the problems as a JSON array instead\nmockup  --reference prints the format of a .mockup file on one page, for an agent's instructions\n        --check prints each problem of a .mockup file, its render's warnings too, as a compiler does, and\n        exits with 1 on an error. --json prints the problems as a JSON array instead\n        --components prints each component of the libraries with its props, their defaults and its slots,\n        for an agent's instructions. --json prints them as a JSON array instead\n        --from-html converts a one-file HTML prototype into a .mockup source on stdout, with --width as its\n        canvas's width, 800 when left out. It prints each tag, attribute, rule, selector or declaration it\n        drops on stderr as a warning, and exits with 1 when the HTML holds no element\nversion prints the STM version and the mermaid.js version it was verified against\n\ninput is a .mmd file, a .mockup file, or an OpenAPI 3.0 or 3.1 spec in a .yaml, .yml or .json file, or stdin\nwhen it is missing or -. Output goes to stdout unless -o names a file. Any other .json, .yaml, .yml or .toml file\nis a data document of its format, drawn one level at a time, unless its first line is already json, yaml or\ntoml. format writes it back without that line.\n--look names a look: mermaid, the default, or calm, calm-dark, paper, paper-dark, soft, soft-dark,\nlift, studio, midnight or neon.\n--theme names a mermaid theme, such as dark. --config names a JSON file with mermaid's site config, as\nmermaid.initialize takes it. --theme overrides its theme. --attributes writes the styles as presentation\nattributes instead of a stylesheet, for viewers without CSS, such as flutter_svg. animate --expand and\n--resolve print the block's problems to stderr.\nrender writes a PNG instead of the SVG when -o ends in .png or --png is given. It draws the attribute output.\n--scale gives the pixels per unit of the SVG, 2 by default. --font names a font file to draw the text in, once\nfor each face. Without it, .NET's stm draws the text in Liberation Sans, which it carries and which STM\nmeasures text with, and the npm stm draws it in the system's fonts.\nrender --animated writes the animation of the diagram's animation block and of a flowchart's mermaid.js edge\nanimations for a player without CSS, in the\nattribute output, cut in the still's order: base.svg, layer-<n>.svg for each later run of one animated element or\nof untouched elements, and manifest.json with the steps and the tracks, all in the folder -o names. --bundle\nwrites the manifest with each SVG's text inlined, as one JSON document. Both exit with 1 when the diagram does\nnot animate. Of an animation with endings, --animated also writes the files of each ending it does not play to\nthe folder ending-<n>, n counting the endings from 0.\n--ending names the ending of the animation block that plays, instead of the first.\n--state names the state of a .mockup file that render draws. Without it, render draws every state in a row.\n--focus names the level of an OpenAPI spec or a data document that render draws, as a trail of rows with >\nbetween them, such as '/plans/{id}/steps > POST > 201 > Step' or 'bin > 0'. Without it, render draws the focus\nof the config's openapi or data block, or the top level. A trail that names no level is a warning, and the top\nlevel is drawn.\n--data gives the data set name of a .mockup file from a YAML or JSON file, in place of the source's set of that\nname. It may be given once for each set.\n--preset gives a .mockup file's preset name from a file, and --library gives its library name from a file, each\nonce for each name. --default-preset names the preset of a source that names none, and --default-library names\na library a source gets without use, once for each library. render, parse, format and mockup take them. A\nproblem of one of the files is printed with its path, line and column.";
	static const String OpenApiType = "openapi";
	static const String DataType = "data";
	static const double DefaultScale = 2.0;

	static String get usageText {
		return "${StringReplace.replaceStringStringString("usage: stm render [input] [-o output] [--look name] [--theme name] [--config file] [--attributes] [--ending name] [--state name] [--data name=file]\n       stm render [input] -o file.png [--png] [--scale n] [--font file]... [--look name] [--theme name] [--config file] [--ending name]\n       stm render spec.yaml|data.toml [-o output] [--focus trail] [--look name] [--theme name] [--config file] [--attributes]\n       stm render --animated [input] -o folder [--look name] [--theme name] [--config file] [--ending name]\n       stm render --bundle [input] [-o output] [--look name] [--theme name] [--config file] [--ending name]\n       stm render input.mockup [--preset name=file]... [--library name=file]... [--default-preset name] [--default-library name]...\n       stm parse [input]\n       stm format [input] [-o output]\n       stm animate --expand [input]\n       stm animate --resolve [input]\n       stm animate --check [input] [--json]\n       stm mockup --reference\n       stm mockup --check [input] [--json] [--preset name=file]... [--library name=file]... [--default-preset name] [--default-library name]...\n       stm mockup --components [--json] [--preset name=file]... [--library name=file]... [--default-preset name] [--default-library name]...\n       stm mockup --from-html [input] [--width px]\n       stm version\n\nrender  parses the diagram and writes its SVG, or its PNG\nparse   prints the diagnostics of the diagram, and exits with 1 when it does not parse. Of a .mockup file it\n        prints the source in its canonical form, and the diagnostics to stderr\nformat  parses the diagram and writes it back as Mermaid text\nanimate reads the animation block of the front matter:\n        --expand prints the source with its preset, steps or highlights replaced by the tracks and marks they expand to\n        --resolve prints the resolved animation as JSON: its steps with their labels, and its tracks with\n        absolute times and the elements each target names\n        --check prints each problem of the block as a compiler does, and exits with 1 on an error. --json\n        prints the problems as a JSON array instead\nmockup  --reference prints the format of a .mockup file on one page, for an agent's instructions\n        --check prints each problem of a .mockup file, its render's warnings too, as a compiler does, and\n        exits with 1 on an error. --json prints the problems as a JSON array instead\n        --components prints each component of the libraries with its props, their defaults and its slots,\n        for an agent's instructions. --json prints them as a JSON array instead\n        --from-html converts a one-file HTML prototype into a .mockup source on stdout, with --width as its\n        canvas's width, 800 when left out. It prints each tag, attribute, rule, selector or declaration it\n        drops on stderr as a warning, and exits with 1 when the HTML holds no element\nversion prints the STM version and the mermaid.js version it was verified against\n\ninput is a .mmd file, a .mockup file, or an OpenAPI 3.0 or 3.1 spec in a .yaml, .yml or .json file, or stdin\nwhen it is missing or -. Output goes to stdout unless -o names a file. Any other .json, .yaml, .yml or .toml file\nis a data document of its format, drawn one level at a time, unless its first line is already json, yaml or\ntoml. format writes it back without that line.\n--look names a look: mermaid, the default, or calm, calm-dark, paper, paper-dark, soft, soft-dark,\nlift, studio, midnight or neon.\n--theme names a mermaid theme, such as dark. --config names a JSON file with mermaid's site config, as\nmermaid.initialize takes it. --theme overrides its theme. --attributes writes the styles as presentation\nattributes instead of a stylesheet, for viewers without CSS, such as flutter_svg. animate --expand and\n--resolve print the block's problems to stderr.\nrender writes a PNG instead of the SVG when -o ends in .png or --png is given. It draws the attribute output.\n--scale gives the pixels per unit of the SVG, 2 by default. --font names a font file to draw the text in, once\nfor each face. Without it, .NET's stm draws the text in Liberation Sans, which it carries and which STM\nmeasures text with, and the npm stm draws it in the system's fonts.\nrender --animated writes the animation of the diagram's animation block and of a flowchart's mermaid.js edge\nanimations for a player without CSS, in the\nattribute output, cut in the still's order: base.svg, layer-<n>.svg for each later run of one animated element or\nof untouched elements, and manifest.json with the steps and the tracks, all in the folder -o names. --bundle\nwrites the manifest with each SVG's text inlined, as one JSON document. Both exit with 1 when the diagram does\nnot animate. Of an animation with endings, --animated also writes the files of each ending it does not play to\nthe folder ending-<n>, n counting the endings from 0.\n--ending names the ending of the animation block that plays, instead of the first.\n--state names the state of a .mockup file that render draws. Without it, render draws every state in a row.\n--focus names the level of an OpenAPI spec or a data document that render draws, as a trail of rows with >\nbetween them, such as '/plans/{id}/steps > POST > 201 > Step' or 'bin > 0'. Without it, render draws the focus\nof the config's openapi or data block, or the top level. A trail that names no level is a warning, and the top\nlevel is drawn.\n--data gives the data set name of a .mockup file from a YAML or JSON file, in place of the source's set of that\nname. It may be given once for each set.\n--preset gives a .mockup file's preset name from a file, and --library gives its library name from a file, each\nonce for each name. --default-preset names the preset of a source that names none, and --default-library names\na library a source gets without use, once for each library. render, parse, format and mockup take them. A\nproblem of one of the files is printed with its path, line and column.", "\r\n", "\n")}\n";
	}

	static int run(List<String> args, IStmHost host) {
		if (args.length == 0) {
			return StmCommand.usageError(host, null);
		}
		String command = args[0];
		if (((command == "-h") || (command == "--help")) || (command == "help")) {
			host.writeStdout(StmCommand.usageText);
			return 0;
		}
		if (command == "version") {
			if (args.length > 1) {
				return StmCommand.usageError(host, "version takes no arguments");
			}
			host.writeStdout("stm ${host.version}\nmermaid.js 12.3.0\n");
			return 0;
		}
		if (!(((((command == "render") || (command == "parse")) || (command == "format")) || (command == "animate")) || (command == "mockup"))) {
			return StmCommand.usageError(host, "unknown command '${command}'");
		}
		try {
			if (command == "animate") {
				return AnimateCommand.run(args, host);
			}
			if (command == "mockup") {
				return MockupCommand.run(args, host);
			}
			List<String?> error = List<String?>.filled(1, null);
			StmCommandStmOptions? options = null;
			if ((options = StmCommandStmOptions.parse(command, args, error)) == null) {
				return StmCommand.usageError(host, error[0]);
			}
			return StmCommand.execute(command, options!, host);
		} catch (t22937_e) {
			if (t22937_e is MermaidParseException) {
				MermaidParseException e = t22937_e;
				host.writeStderr("stm: ${e.message}\n");
				return 1;
			} else if (t22937_e is DiagramNotDrawnException) {
				DiagramNotDrawnException e = t22937_e;
				host.writeStderr("stm: ${e.message}\n");
				return 1;
			} else if (t22937_e is JsonException) {
				JsonException e = t22937_e;
				host.writeStderr("stm: ${host.jsonMessage(e)}\n");
				return 1;
			} else {
				rethrow;
			}
		}
	}

	static int usageError(IStmHost host, String? message) {
		if (message != null) {
			host.writeStderr("stm: ${message!}\n");
		}
		host.writeStderr(StmCommand.usageText);
		return 2;
	}

	static int execute(String command, StmCommandStmOptions options, IStmHost host) {
		MermaidValue? site = null;
		if ((options.config != null) || (options.theme != null)) {
			MermaidValue? config = null;
			if ((config = StmCommand.siteConfig(options.config, options.theme, host)) == null) {
				return 1;
			}
			site = config!;
		}
		String? look = null;
		if (((look = options.look) != null) && (!StmCommand.isCoreLook(look!))) {
			host.writeStderr("stm: no look is named '${look!}'\n");
			return 1;
		}
		String? t22941_p;
		String source = (((t22941_p = options.input) == null) || (t22941_p == "-")) ? host.readStdin() : host.readText(options.input!);
		String? path = null;
		bool mockup = ((path = options.input) != null) && StringIgnoreCase.endsWithIgnoreCase(path!, ".mockup");
		String? file = null;
		String? keywordLine = (((file = options.input) != null) && (file! != "-")) ? DataFiles.keywordLine(file!, source) : null;
		if (keywordLine != null) {
			source = "${keywordLine!}${source}";
		}
		MockupRegistry? registry = mockup ? options.files.build(host, null) : null;
		if (mockup && (registry == null)) {
			return 1;
		}
		MermaidOptions t22944_new = MermaidOptions();
		t22944_new.siteConfig = site;
		t22944_new.look = options.look;
		t22944_new.output = (((options.attributes || options.animated) || options.bundle) || options.png) ? SvgOutput.attributes : SvgOutput.stylesheet;
		AnimationOptions t22945_new = AnimationOptions();
		t22945_new.ending = options.ending;
		t22944_new.animation = t22945_new;
		Mermaid mermaid = Mermaid(t22944_new, (registry != null) ? (<IDiagramModule>[Mockup.moduleWith(registry!)]) : null, null, host.icons, null, null, null, null, null, null);
		List<MermaidDocument?> document = List<MermaidDocument?>.filled(1, null);
		List<List<MermaidDiagnostic>?> diagnostics = List<List<MermaidDiagnostic>?>.filled(1, null);
		bool parsed = mermaid.tryParse(chars(source), 0, source.length, document, diagnostics, null, CancellationToken());
		bool toStdout = (command == "parse") && (!mockup);
		List<MermaidDiagnostic> t22946_l = diagnostics[0]!;
		int t22947_n = t22946_l.length;
		for (int t22948_i = 0; t22948_i < t22947_n; t22948_i++) {
			MermaidDiagnostic diagnostic = t22946_l[t22948_i];
			{
				String line = "${options.files.inPath((keywordLine == null) ? diagnostic : DataFiles.inFile(diagnostic)).toString()}\n";
				if (toStdout) {
					host.writeStdout(line);
				} else {
					host.writeStderr(line);
				}
			}
		}
		if ((!parsed) || (document[0] == null)) {
			return 1;
		}
		if (command == "parse") {
			if (mockup) {
				host.writeStdout(mermaid.write(document[0]!, null));
			}
			return 0;
		}
		String name = options.input ?? "<stdin>";
		String? ending = null;
		if (((ending = options.ending) != null) && (!StmCommand.hasEnding(document[0]!, ending!))) {
			host.writeStderr(StmCommand.endingError(document[0]!, name, ending!));
			return 1;
		}
		if ((((options.state != null) || (options.dataNames.length > 0)) || (options.files.first != null)) && (!mockup)) {
			String? option = (options.state != null) ? "--state" : ((options.dataNames.length > 0) ? "--data" : options.files.first);
			host.writeStderr("stm: ${name} is not a .mockup file, so ${option ?? ""} does not apply\n");
			return 1;
		}
		String t22950_p;
		bool leveled = ((t22950_p = document[0]!.diagramType) == "openapi") || (t22950_p == "data");
		if ((options.focus != null) && (!leveled)) {
			host.writeStderr("stm: ${name} is not an OpenAPI spec or a data document, so --focus does not apply\n");
			return 1;
		}
		if (command == "render") {
			Map<String, String> data = <String, String>{};
			for (int i = 0; i < options.dataNames.length; i++) {
				data[options.dataNames[i]] = host.readText(options.dataFiles[i]);
			}
			List<MermaidDiagnostic> warnings = <MermaidDiagnostic>[];
			RenderOptions t22951_new = RenderOptions();
			t22951_new.state = options.state;
			t22951_new.data = (data.length == 0) ? null : data;
			t22951_new.focus = options.focus;
			t22951_new.diagnostics = ((data.length == 0) && (!leveled)) ? null : warnings;
			RenderedSvg rendered = mermaid.renderMermaidDocumentRenderOptionsCancellationToken(document[0]!, t22951_new, CancellationToken());
			List<MermaidDiagnostic> t22952_l = warnings;
			int t22953_n = t22952_l.length;
			for (int t22954_i = 0; t22954_i < t22953_n; t22954_i++) {
				MermaidDiagnostic warning = t22952_l[t22954_i];
				{
					host.writeStderr("${options.files.inPath((keywordLine == null) ? warning : DataFiles.inFile(warning)).toString()}\n");
				}
			}
			if (options.animated || options.bundle) {
				return StmCommand.writeAnimated(host, rendered, name, options.output, options.bundle);
			}
			if (options.png) {
				String? refused = null;
				if ((refused = host.writePng(options.output!, rendered.svg, options.scale ?? 2.0, options.fonts)) != null) {
					host.writeStderr("stm: ${refused!}\n");
					return 1;
				}
				return 0;
			}
			StmCommand.write(host, "${rendered.svg}\n", options.output);
			return 0;
		}
		String written = mermaid.write(document[0]!, null);
		StmCommand.write(host, (keywordLine == null) ? written : DataFiles.withoutKeywordLine(written), options.output);
		return 0;
	}

	static void write(IStmHost host, String text, String? output) {
		if ((output == null) || (output == "-")) {
			host.writeStdout(text);
		} else {
			host.writeText(output!, text);
		}
	}

	static int writeAnimated(IStmHost host, RenderedSvg rendered, String name, String? output, bool bundle) {
		if (!rendered.isAnimated) {
			host.writeStderr("stm: ${name} does not animate: it has no animation block or edge animation, or nothing in them plays\n");
			return 1;
		}
		AnimatedSvg animated = rendered.animation!;
		if (bundle) {
			StmCommand.write(host, "${animated.writeBundle()}\n", output);
			return 0;
		}
		StmCommand.writeFiles(host, output!, animated);
		for (int i = 0; i < animated.endings.length; i++) {
			AnimatedSvg? other = null;
			if (((other = animated.endings[i].svg) != null) && (other! != animated)) {
				StmCommand.writeFiles(host, StmCommand.pathIn(output!, "ending-${i.toString()}"), other!);
			}
		}
		return 0;
	}

	static void writeFiles(IStmHost host, String folder, AnimatedSvg animated) {
		host.createFolder(folder);
		host.writeText(StmCommand.pathIn(folder, "base.svg"), "${animated.base_}\n");
		List<AnimatedLayer> t22957_l = animated.layers;
		int t22958_n = t22957_l.length;
		for (int t22959_i = 0; t22959_i < t22958_n; t22959_i++) {
			AnimatedLayer layer = t22957_l[t22959_i];
			{
				host.writeText(StmCommand.pathIn(folder, layer.fileName), "${layer.svg}\n");
			}
		}
		host.writeText(StmCommand.pathIn(folder, "manifest.json"), "${animated.manifest}\n");
	}

	static String pathIn(String folder, String name) {
		return ((folder.length == 0) || (folder.codeUnitAt(folder.length - 1) == 47)) ? "${folder}${name}" : "${folder}/${name}";
	}

	static bool isCoreLook(String name) {
		List<IDiagramLook> t22960_l = Mermaid.coreLooks;
		int t22961_n = t22960_l.length;
		for (int t22962_i = 0; t22962_i < t22961_n; t22962_i++) {
			IDiagramLook look = t22960_l[t22962_i];
			{
				if (look.name == name) {
					return true;
				}
			}
		}
		return false;
	}

	static bool hasEnding(MermaidDocument document, String ending) {
		DiagramAnimation? animation = null;
		if ((animation = document.animation) == null) {
			return false;
		}
		List<AnimationEnding> t22964_l = animation!.endings;
		int t22965_n = t22964_l.length;
		for (int t22966_i = 0; t22966_i < t22965_n; t22966_i++) {
			AnimationEnding each = t22964_l[t22966_i];
			{
				if (each.name == ending) {
					return true;
				}
			}
		}
		return false;
	}

	static String endingError(MermaidDocument document, String name, String ending) {
		DiagramAnimation? animation = null;
		if (((animation = document.animation) == null) || (animation!.endings.length == 0)) {
			return "stm: ${name} has no endings, so --ending does not apply\n";
		}
		StringBuffer names = StringBuffer();
		List<AnimationEnding> t22968_l = animation!.endings;
		int t22969_n = t22968_l.length;
		for (int t22970_i = 0; t22970_i < t22969_n; t22970_i++) {
			AnimationEnding each = t22968_l[t22970_i];
			{
				if (names.length > 0) {
					(names..write(", " ?? ""));
				}
				((((names..writeCharCode(39))..write(each.name ?? "")))..writeCharCode(39));
			}
		}
		return "stm: ${name} has no ending named '${ending}': its endings are ${names.toString()}\n";
	}

	static MermaidValue? siteConfig(String? path, String? theme, IStmHost host) {
		Map<String, MermaidValue> entries = <String, MermaidValue>{};
		if (path != null) {
			Int32List bytes = host.readBytes(path!);
			JsonDocumentOptions t22971_new = JsonDocumentOptions();
			t22971_new.commentHandling = 1;
			t22971_new.allowTrailingCommas = true;
			JsonDocument json = JsonDocument.parseByteArrayJsonDocumentOptions(bytes, t22971_new.copy());
			try {
				if (json.rootElement.valueKind != 1) {
					host.writeStderr("stm: ${path!} is not a JSON object\n");
					return null;
				}
				JsonObjectEnumerator t22972_e = json.rootElement.enumerateObject().getEnumerator();
				while (t22972_e.moveNext()) {
					JsonProperty property = t22972_e.current;
					{
						entries[property.name] = StmCommand.value(property.value);
					}
				}
			} finally {
				json.dispose();
			}
		}
		if (theme != null) {
			if (!MermaidThemes.default_.hasTheme(theme!)) {
				host.writeStderr("stm: no theme is named '${theme!}'\n");
				return null;
			}
			entries["theme"] = MermaidValue.fromString(theme!);
		}
		return MermaidValue.fromEntries(entries);
	}

	static MermaidValue value(JsonElement element) {
		int t22974_s = element.valueKind;
		if (t22974_s == 1) {
			Map<String, MermaidValue> entries = <String, MermaidValue>{};
			JsonObjectEnumerator t22975_e = element.enumerateObject().getEnumerator();
			while (t22975_e.moveNext()) {
				JsonProperty property = t22975_e.current;
				{
					entries[property.name] = StmCommand.value(property.value);
				}
			}
			return MermaidValue.fromEntries(entries);
		} else if (t22974_s == 2) {
			List<MermaidValue> items = <MermaidValue>[];
			JsonArrayEnumerator t22976_e = element.enumerateArray().getEnumerator();
			while (t22976_e.moveNext()) {
				JsonElement item = t22976_e.current;
				{
					items.add(StmCommand.value(item));
				}
			}
			return MermaidValue.fromItems(items);
		} else if (t22974_s == 3) {
			return MermaidValue.fromString(element.getString()!);
		} else if (t22974_s == 4) {
			return MermaidValue.fromNumber(element.getDouble());
		} else if (t22974_s == 5) {
			return MermaidValue.true_;
		} else if (t22974_s == 6) {
			return MermaidValue.false_;
		} else {
			return MermaidValue.null_;
		}
	}
}
