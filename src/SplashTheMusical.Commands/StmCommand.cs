using System.Globalization;
using System.Text;
using System.Text.Json;
using SplashTheMusical.Diagrams;
using SplashTheMusical.Diagrams.Figure;
using SplashTheMusical.Themes;

namespace SplashTheMusical.Commands;

/// <summary>
/// The <c>stm</c> command, which InauguralSwim transpiles, so .NET's <c>stm</c> and the npm <c>stm</c> run the same
/// code over an <see cref="IStmHost"/> each. Arguments are parsed by hand.
/// </summary>
public static class StmCommand
{
	public const string Usage = """
		usage: stm render [input] [-o output] [--look name] [--theme name] [--config file] [--attributes] [--ending name] [--state name] [--data name=file]
		       stm render [input] -o file.png [--png] [--scale n] [--font file]... [--look name] [--theme name] [--config file] [--ending name]
		       stm render spec.yaml|schema.avsc|schema.graphql|orders.proto|order.xsd|orders.wsdl|data.toml [-o output] [--focus trail] [--look name] [--theme name] [--config file] [--attributes]
		       stm render --animated [input] -o folder [--look name] [--theme name] [--config file] [--ending name]
		       stm render --bundle [input] [-o output] [--look name] [--theme name] [--config file] [--ending name]
		       stm render input.mockup [--preset name=file]... [--library name=file]... [--default-preset name] [--default-library name]...
		       stm parse [input]
		       stm format [input] [-o output]
		       stm animate --expand [input]
		       stm animate --resolve [input]
		       stm animate --check [input] [--json]
		       stm mockup --reference
		       stm mockup --check [input] [--json] [--preset name=file]... [--library name=file]... [--default-preset name] [--default-library name]...
		       stm mockup --components [--json] [--preset name=file]... [--library name=file]... [--default-preset name] [--default-library name]...
		       stm mockup --from-html [input] [--width px]
		       stm mockup --from-schema [input] [--focus trail] [--width px]
		       stm figure --reference
		       stm figure --check [input] [--json]
		       stm figure --from-flowchart [input]
		       stm version

		render  parses the diagram and writes its SVG, or its PNG
		parse   prints the diagnostics of the diagram, and exits with 1 when it does not parse. Of a .mockup file it
		        prints the source in its canonical form, and the diagnostics to stderr
		format  parses the diagram and writes it back as Mermaid text
		animate reads the animation block of the front matter:
		        --expand prints the source with its preset, steps or highlights replaced by the tracks and marks they expand to
		        --resolve prints the resolved animation as JSON: its steps with their labels, and its tracks with
		        absolute times and the elements each target names
		        --check prints each problem of the block as a compiler does, and exits with 1 on an error. --json
		        prints the problems as a JSON array instead
		mockup  --reference prints the format of a .mockup file on one page, for an agent's instructions
		        --check prints each problem of a .mockup file, its render's warnings too, as a compiler does, and
		        exits with 1 on an error. --json prints the problems as a JSON array instead
		        --components prints each component of the libraries with its props, their defaults and its slots,
		        for an agent's instructions. --json prints them as a JSON array instead
		        --from-html converts a one-file HTML prototype into a .mockup source on stdout, with --width as its
		        canvas's width, 800 when left out. It prints each tag, attribute, rule, selector or declaration it
		        drops on stderr as a warning, and exits with 1 when the HTML holds no element
		        --from-schema converts a JSON Schema, or a body or schema of an OpenAPI 3.0 or 3.1 spec, into the
		        .mockup source of its form on stdout, with --width as its canvas's width, 480 when left out.
		        --focus names the body or the schema as render takes it, such as '/orders > POST > body'. It prints
		        each problem on stderr and exits with 1 on an error. A spec without --focus is an error that lists
		        its bodies
		figure  --reference prints the language of a .figure file on one page, for an agent's instructions
		        --check prints each problem of a .figure file, its render's warnings too, as a compiler does, and
		        exits with 1 on an error. --json prints the problems as a JSON array instead
		        --from-flowchart converts a Mermaid flowchart into a .figure source on stdout for an author to
		        finish. It prints on stderr what it does not keep, and then the problems --check gives the figure,
		        such as each block with no sentence. It exits with 1 when the input is no flowchart
		version prints the STM version and the mermaid.js version it was verified against

		input is a .mmd, .mockup or .figure file, or an OpenAPI 3.0 or 3.1 spec, an AsyncAPI 2.x or 3.x document or a JSON
		Schema in a .yaml, .yml or .json file, or an Avro schema in an .avsc file, or a GraphQL schema in a .graphql,
		.graphqls or .gql file, or a Protocol Buffers file that ends in .proto, or an XML Schema in an
		.xsd file, or a WSDL 1.1 document in a .wsdl file, or a .sql file, whose CREATE TABLE statements are drawn as an
		ER diagram, or stdin when it is missing or -. Output goes to stdout unless -o names a file. A JSON Schema is a
		file whose $schema is an address of json-schema.org, or one with no $schema that ends in .schema.json or
		.schema.yaml. Any other .json, .yaml, .yml or .toml file is a data document of its format, drawn as an outline
		that cuts what does not fit, unless its first line is already json, yaml, toml, jsonschema, avro, graphql,
		protobuf, sql, xsd or wsdl. format writes it back without the line stm gave it.
		--look names a look: stm, the default, mermaid, which draws as mermaid.js does, calm, calm-dark, paper,
		paper-dark, soft, soft-dark, lift, studio, midnight or neon. It wins over a %% @look comment of the diagram.
		--theme names a mermaid theme, such as dark. --config names a JSON file with mermaid's site config, as
		mermaid.initialize takes it. --theme overrides its theme. --attributes writes the styles as presentation
		attributes instead of a stylesheet, for viewers without CSS, such as flutter_svg. animate --expand and
		--resolve print the block's problems to stderr.
		render writes a PNG instead of the SVG when -o ends in .png or --png is given. It draws the attribute output.
		--scale gives the pixels per unit of the SVG, 2 by default. --font names a font file to draw the text in, once
		for each face. Without it, .NET's stm draws the text in Liberation Sans, which it carries and which STM
		measures text with, and the npm stm draws it in the system's fonts.
		render --animated writes the animation of the diagram's animation block and of a flowchart's mermaid.js edge
		animations for a player without CSS, in the
		attribute output, cut in the still's order: base.svg, layer-<n>.svg for each later run of one animated element or
		of untouched elements, and manifest.json with the steps and the tracks, all in the folder -o names. --bundle
		writes the manifest with each SVG's text inlined, as one JSON document. Both exit with 1 when the diagram does
		not animate. Of an animation with endings, --animated also writes the files of each ending it does not play to
		the folder ending-<n>, n counting the endings from 0.
		--ending names the ending of the animation block that plays, instead of the first.
		--state names the state of a .mockup file that render draws. Without it, render draws every state in a row.
		--focus names the level that render draws of a diagram drawn one level at a time, such as an OpenAPI spec, an
		AsyncAPI document, a JSON Schema, an Avro, a GraphQL or an XML Schema, a .proto file, a WSDL or a data
		document, as a trail of rows with > between them, such as '/plans/{id}/steps > POST > 201 > Step' or 'bin > 0'.
		Without it, render draws the focus of the type's config block, such as openapi or data, or the top level. A trail
		that names no level is a warning, and the top level is drawn.
		--data gives the data set name of a .mockup file from a YAML or JSON file, in place of the source's set of that
		name. It may be given once for each set.
		--preset gives a .mockup file's preset name from a file, and --library gives its library name from a file, each
		once for each name. --default-preset names the preset of a source that names none, and --default-library names
		a library a source gets without use, once for each library. render, parse, format and mockup take them. A
		problem of one of the files is printed with its path, line and column.
		""";

	/// <summary>The pixels per unit of a PNG without <c>--scale</c>.</summary>
	public const double DefaultScale = 2;

	/// <summary>The usage with each line ending in <c>"\n"</c>, as <c>stm help</c> prints it.</summary>
	public static string UsageText => Usage.Replace("\r\n", "\n", StringComparison.Ordinal) + "\n";

	/// <returns>0 on success, 1 when the diagram or a file is refused, and 2 on a usage error.</returns>
	public static int Run(IReadOnlyList<string> args, IStmHost host)
	{
		if (args.Count == 0)
		{
			return UsageError(host, null);
		}

		var command = args[0];
		if (command is "-h" or "--help" or "help")
		{
			host.WriteStdout(UsageText);
			return 0;
		}

		if (command == "version")
		{
			if (args.Count > 1)
			{
				return UsageError(host, "version takes no arguments");
			}

			host.WriteStdout("stm " + host.Version + "\nmermaid.js " + MermaidCompatibility.MermaidJsVersion + "\n");
			return 0;
		}

		if (command is not ("render" or "parse" or "format" or "animate" or "mockup" or "figure"))
		{
			return UsageError(host, $"unknown command '{command}'");
		}

		try
		{
			if (command == "animate")
			{
				return AnimateCommand.Run(args, host);
			}

			if (command == "mockup")
			{
				return MockupCommand.Run(args, host);
			}

			if (command == "figure")
			{
				return FigureCommand.Run(args, host);
			}

			var error = new string?[1];
			if (StmOptions.Parse(command, args, error) is not { } options)
			{
				return UsageError(host, error[0]);
			}

			return Execute(command, options, host);
		}
		catch (MermaidParseException e)
		{
			host.WriteStderr("stm: " + e.Message + "\n");
			return 1;
		}
		catch (DiagramNotDrawnException e)
		{
			host.WriteStderr("stm: " + e.Message + "\n");
			return 1;
		}
		catch (JsonException e)
		{
			host.WriteStderr("stm: " + host.JsonMessage(e) + "\n");
			return 1;
		}
	}

	/// <summary>Prints the message and the usage to stderr.</summary>
	/// <returns>2, the exit code of a usage error.</returns>
	public static int UsageError(IStmHost host, string? message)
	{
		if (message is not null)
		{
			host.WriteStderr("stm: " + message + "\n");
		}

		host.WriteStderr(UsageText);
		return 2;
	}

	private static int Execute(string command, StmOptions options, IStmHost host)
	{
		MermaidValue? site = null;
		if (options.Config is not null || options.Theme is not null)
		{
			if (SiteConfig(options.Config, options.Theme, host) is not { } config)
			{
				return 1;
			}

			site = config;
		}

		if (options.Look is { } look && !IsCoreLook(look))
		{
			host.WriteStderr($"stm: no look is named '{look}'\n");
			return 1;
		}

		var source = options.Input is null or "-" ? host.ReadStdin() : host.ReadText(options.Input);
		// Every input reads a mockup, and only a .mockup file takes the options of the mockup's registry and data.
		var mockup = options.Input is { } path && path.EndsWith(".mockup", StringComparison.OrdinalIgnoreCase);
		var keywordLine = options.Input is { } file && file != "-" ? FileKeywords.KeywordLine(file, source) : null;
		if (keywordLine is not null)
		{
			source = keywordLine + source;
		}
#pragma warning disable STM0001 // swim compiles the unit without the project's NoWarn.
		var registry = mockup ? options.Files.Build(host, null) : null;
		if (mockup && registry is null)
		{
			return 1;
		}

		var mermaid = new Mermaid(
			new MermaidOptions
			{
				SiteConfig = site,
				Look = options.Look,
				LockLook = options.Look is not null,
				Output = options.Attributes || options.Animated || options.Bundle || options.Png ? SvgOutput.Attributes : SvgOutput.Stylesheet,
				Animation = new AnimationOptions { Ending = options.Ending },
			},
			modules: registry is not null ? [Mockup.ModuleWith(registry)] : SchemaModules.All,
			icons: host.Icons);
#pragma warning restore STM0001
		var parsed = mermaid.TryParse(source, out var document, out var diagnostics);
		var toStdout = command == "parse" && !mockup;
		foreach (var diagnostic in diagnostics)
		{
			var line = options.Files.InPath(keywordLine is null ? diagnostic : FileKeywords.InFile(diagnostic)).ToString() + "\n";
			if (toStdout)
			{
				host.WriteStdout(line);
			}
			else
			{
				host.WriteStderr(line);
			}
		}

		if (!parsed || document is null)
		{
			return 1;
		}

		if (command == "parse")
		{
			if (mockup)
			{
				host.WriteStdout(mermaid.Write(document));
			}

			return 0;
		}

		var name = options.Input ?? "<stdin>";
		if (options.Ending is { } ending && !HasEnding(document, ending))
		{
			host.WriteStderr(EndingError(document, name, ending));
			return 1;
		}

		if ((options.State is not null || options.DataNames.Count > 0 || options.Files.First is not null) && !mockup)
		{
			var option = options.State is not null ? "--state" : options.DataNames.Count > 0 ? "--data" : options.Files.First;
			host.WriteStderr($"stm: {name} is not a .mockup file, so {option} does not apply\n");
			return 1;
		}

		if (options.Focus is not null && !document.DrawnInLevels)
		{
			host.WriteStderr($"stm: {name} is not drawn one level at a time, so --focus does not apply\n");
			return 1;
		}

		if (command == "render")
		{
			var data = new Dictionary<string, string>(StringComparer.Ordinal);
			for (var i = 0; i < options.DataNames.Count; i++)
			{
				data[options.DataNames[i]] = host.ReadText(options.DataFiles[i]);
			}

			var warnings = new List<MermaidDiagnostic>();
			var rendered = mermaid.Render(document, new RenderOptions { State = options.State, Data = data.Count == 0 ? null : data, Focus = options.Focus, Diagnostics = data.Count > 0 || document.DrawnInLevels || document is FigureDocument ? warnings : null });
			foreach (var warning in warnings)
			{
				host.WriteStderr(options.Files.InPath(keywordLine is null ? warning : FileKeywords.InFile(warning)).ToString() + "\n");
			}

			if (options.Animated || options.Bundle)
			{
				return WriteAnimated(host, rendered, name, options.Output, options.Bundle);
			}

			if (options.Png)
			{
				if (host.WritePng(options.Output!, rendered.Svg, options.Scale ?? DefaultScale, options.Fonts) is { } refused)
				{
					host.WriteStderr("stm: " + refused + "\n");
					return 1;
				}

				return 0;
			}

			Write(host, rendered.Svg + "\n", options.Output);
			return 0;
		}

		var written = mermaid.Write(document);
		Write(host, keywordLine is null ? written : FileKeywords.WithoutKeywordLine(written), options.Output);
		return 0;
	}

	/// <summary>Writes <paramref name="text"/> to stdout when <paramref name="output"/> is null or <c>-</c>, and to the file it names otherwise.</summary>
	public static void Write(IStmHost host, string text, string? output)
	{
		if (output is null or "-")
		{
			host.WriteStdout(text);
		}
		else
		{
			host.WriteText(output, text);
		}
	}

	/// <summary>
	/// The bundle to the output, or base.svg, the layers and manifest.json to the folder the output names, which is made
	/// when it is missing, and the files of each ending that does not play to the folder <c>ending-&lt;n&gt;</c> in it.
	/// </summary>
	private static int WriteAnimated(IStmHost host, RenderedSvg rendered, string name, string? output, bool bundle)
	{
		if (!rendered.IsAnimated)
		{
			host.WriteStderr($"stm: {name} does not animate: it has no animation block or edge animation, or nothing in them plays\n");
			return 1;
		}

		var animated = rendered.Animation;
		if (bundle)
		{
			Write(host, animated.WriteBundle() + "\n", output);
			return 0;
		}

		WriteFiles(host, output!, animated);
		for (var i = 0; i < animated.Endings.Count; i++)
		{
			if (animated.Endings[i].Svg is { } other && other != animated)
			{
				WriteFiles(host, PathIn(output!, "ending-" + i.ToString(CultureInfo.InvariantCulture)), other);
			}
		}

		return 0;
	}

	private static void WriteFiles(IStmHost host, string folder, AnimatedSvg animated)
	{
		host.CreateFolder(folder);
		host.WriteText(PathIn(folder, "base.svg"), animated.Base + "\n");
		foreach (var layer in animated.Layers)
		{
			host.WriteText(PathIn(folder, layer.FileName), layer.Svg + "\n");
		}

		host.WriteText(PathIn(folder, "manifest.json"), animated.Manifest + "\n");
	}

	/// <summary>The path of <paramref name="name"/> in <paramref name="folder"/>, as .NET's <c>Path.Combine</c> joins them on Unix.</summary>
	private static string PathIn(string folder, string name) =>
		folder.Length == 0 || folder[folder.Length - 1] == '/' ? folder + name : folder + "/" + name;

	private static bool IsCoreLook(string name)
	{
		foreach (var look in Mermaid.CoreLooks)
		{
			if (look.Name == name)
			{
				return true;
			}
		}

		return false;
	}

	private static bool HasEnding(MermaidDocument document, string ending)
	{
		if (document.Animation is not { } animation)
		{
			return false;
		}

		foreach (var each in animation.Endings)
		{
			if (each.Name == ending)
			{
				return true;
			}
		}

		return false;
	}

	private static string EndingError(MermaidDocument document, string name, string ending)
	{
		if (document.Animation is not { } animation || animation.Endings.Count == 0)
		{
			return $"stm: {name} has no endings, so --ending does not apply\n";
		}

		var names = new StringBuilder();
		foreach (var each in animation.Endings)
		{
			if (names.Length > 0)
			{
				names.Append(", ");
			}

			names.Append('\'').Append(each.Name).Append('\'');
		}

		return $"stm: {name} has no ending named '{ending}': its endings are {names.ToString()}\n";
	}

	/// <summary>
	/// The JSON object of the config file, with <c>theme</c> set to <paramref name="theme"/> when it is given, or null
	/// when either is refused, after the reason is printed. JSON that does not parse throws <see cref="JsonException"/>.
	/// </summary>
	private static MermaidValue? SiteConfig(string? path, string? theme, IStmHost host)
	{
		var entries = new OrderedDictionary<string, MermaidValue>(StringComparer.Ordinal);
		if (path is not null)
		{
			var bytes = host.ReadBytes(path);
			using var json = JsonDocument.Parse(bytes, new JsonDocumentOptions { CommentHandling = JsonCommentHandling.Skip, AllowTrailingCommas = true });
			if (json.RootElement.ValueKind != JsonValueKind.Object)
			{
				host.WriteStderr($"stm: {path} is not a JSON object\n");
				return null;
			}

			foreach (var property in json.RootElement.EnumerateObject())
			{
				entries[property.Name] = Value(property.Value);
			}
		}

		if (theme is not null)
		{
			if (!MermaidThemes.Default.HasTheme(theme))
			{
				host.WriteStderr($"stm: no theme is named '{theme}'\n");
				return null;
			}

			entries["theme"] = MermaidValue.FromString(theme);
		}

		return MermaidValue.FromEntries(entries);
	}

	private static MermaidValue Value(JsonElement element)
	{
		switch (element.ValueKind)
		{
			case JsonValueKind.Object:
				var entries = new OrderedDictionary<string, MermaidValue>(StringComparer.Ordinal);
				foreach (var property in element.EnumerateObject())
				{
					entries[property.Name] = Value(property.Value);
				}

				return MermaidValue.FromEntries(entries);
			case JsonValueKind.Array:
				var items = new List<MermaidValue>();
				foreach (var item in element.EnumerateArray())
				{
					items.Add(Value(item));
				}

				return MermaidValue.FromItems(items);
			case JsonValueKind.String:
				return MermaidValue.FromString(element.GetString()!);
			case JsonValueKind.Number:
				return MermaidValue.FromNumber(element.GetDouble());
			case JsonValueKind.True:
				return MermaidValue.True;
			case JsonValueKind.False:
				return MermaidValue.False;
			default:
				return MermaidValue.Null;
		}
	}

	/// <summary>The options of render, parse and format.</summary>
	private sealed class StmOptions
	{
		public string? Input { get; private set; }

		public string? Output { get; private set; }

		public string? Look { get; private set; }

		public string? Theme { get; private set; }

		public string? Config { get; private set; }

		public string? Ending { get; private set; }

		public string? State { get; private set; }

		public string? Focus { get; private set; }

		public bool Attributes { get; private set; }

		public bool Animated { get; private set; }

		public bool Bundle { get; private set; }

		public bool Png { get; private set; }

		public double? Scale { get; private set; }

		public List<string> Fonts { get; } = [];

		/// <summary>The names of the sets <c>--data</c> gives, each with its file at the same place of <see cref="DataFiles"/>.</summary>
		public List<string> DataNames { get; } = [];

		public List<string> DataFiles { get; } = [];

		public MockupFileOptions Files { get; } = new();

		/// <summary>The options of <paramref name="args"/>, or null with the usage error in <paramref name="error"/>'s one element.</summary>
		public static StmOptions? Parse(string command, IReadOnlyList<string> args, string?[] error)
		{
			var options = new StmOptions();
			string? scaleText = null;
			var render = command == "render";
			var value = new string?[1];
			string? problem = null;
			var fileError = new string?[1];
			for (var i = 1; i < args.Count && problem is null; i++)
			{
				var arg = args[i];
				var taken = options.Files.Take(args, i, fileError);
				if (taken > 0)
				{
					problem = fileError[0];
					i += taken - 1;
				}
				else if (arg is "-o" or "--output" && command != "parse")
				{
					problem = Next(args, i, options.Output, value);
					options.Output = value[0];
					i++;
				}
				else if (render && arg is "--look" or "--theme" or "--config" or "--ending" or "--state" or "--focus" or "--scale")
				{
					var current = arg switch
					{
						"--look" => options.Look,
						"--theme" => options.Theme,
						"--config" => options.Config,
						"--ending" => options.Ending,
						"--state" => options.State,
						"--focus" => options.Focus,
						_ => scaleText,
					};
					problem = Next(args, i, current, value);
					i++;
					switch (arg)
					{
						case "--look":
							options.Look = value[0];
							break;
						case "--theme":
							options.Theme = value[0];
							break;
						case "--config":
							options.Config = value[0];
							break;
						case "--ending":
							options.Ending = value[0];
							break;
						case "--state":
							options.State = value[0];
							break;
						case "--focus":
							options.Focus = value[0];
							break;
						default:
							scaleText = value[0];
							break;
					}
				}
				else if (render && arg == "--font")
				{
					problem = Next(args, i, null, value);
					i++;
					if (value[0] is { } font)
					{
						options.Fonts.Add(font);
					}
				}
				else if (render && arg == "--data")
				{
					problem = Next(args, i, null, value);
					i++;
					if (value[0] is { } given)
					{
						var equals = given.IndexOf('=', StringComparison.Ordinal);
						if (equals <= 0 || equals == given.Length - 1)
						{
							problem = $"--data needs a set's name and a file, such as --data user=user.json, not '{given}'";
						}
						else if (options.DataNames.Contains(given.Substring(0, equals)))
						{
							problem = $"--data gives the set '{given.Substring(0, equals)}' twice";
						}
						else
						{
							options.DataNames.Add(given.Substring(0, equals));
							options.DataFiles.Add(given.Substring(equals + 1));
						}
					}
				}
				else if (render && arg is "--attributes" or "--animated" or "--bundle" or "--png")
				{
					var given = arg switch
					{
						"--attributes" => options.Attributes,
						"--animated" => options.Animated,
						"--bundle" => options.Bundle,
						_ => options.Png,
					};
					problem = given ? $"{arg} is given twice" : null;
					switch (arg)
					{
						case "--attributes":
							options.Attributes = true;
							break;
						case "--animated":
							options.Animated = true;
							break;
						case "--bundle":
							options.Bundle = true;
							break;
						default:
							options.Png = true;
							break;
					}
				}
				else if (arg.Length > 1 && arg[0] == '-')
				{
					problem = $"{command} has no option {arg}";
				}
				else
				{
					problem = options.Input is null ? null : $"{command} takes one input";
					options.Input = arg;
				}
			}

			var output = options.Output;
			if (problem is null && options.Animated && !options.Bundle && output is null or "-")
			{
				problem = "--animated needs -o with the folder it writes the SVGs and the manifest to";
			}

			var png = options.Png || output is not null && output.EndsWith(".png", StringComparison.OrdinalIgnoreCase);
			options.Png = png;
			problem ??= png && (options.Animated || options.Bundle) ? "a PNG is one picture, so it is not written with --animated or --bundle"
				: png && output is null or "-" ? "--png needs -o with the file it writes the PNG to"
				: scaleText is not null && !png ? "--scale applies only to a PNG: give --png or an -o that ends in .png"
				: options.Fonts.Count > 0 && !png ? "--font applies only to a PNG: give --png or an -o that ends in .png"
				: null;
			if (problem is null && scaleText is not null)
			{
				if (double.TryParse(scaleText, NumberStyles.Float, CultureInfo.InvariantCulture, out var scale) && scale > 0 && double.IsFinite(scale))
				{
					options.Scale = scale;
				}
				else
				{
					problem = $"--scale needs a positive number, not '{scaleText}'";
				}
			}

			error[0] = problem;
			return problem is null ? options : null;
		}

		/// <summary>
		/// The value after the option at <paramref name="i"/> in <paramref name="value"/>'s one element, or the error when
		/// it is missing or the option was given before, as <paramref name="current"/> shows.
		/// </summary>
		private static string? Next(IReadOnlyList<string> args, int i, string? current, string?[] value)
		{
			value[0] = current;
			if (i + 1 >= args.Count)
			{
				return $"{args[i]} needs a value";
			}

			if (current is not null)
			{
				return $"{args[i]} is given twice";
			}

			value[0] = args[i + 1];
			return null;
		}
	}
}
