using System.Globalization;
using System.Text;
using System.Text.Json;
using SplashTheMusical.IconPacks;
using SplashTheMusical.Raster;
using SplashTheMusical.Themes;

namespace SplashTheMusical.Cli;

/// <summary>The <c>stm</c> command. Arguments are parsed by hand, so the native binary needs no reflection.</summary>
public static partial class StmCommand
{
	public const string Usage = """
		usage: stm render [input] [-o output] [--look name] [--theme name] [--config file] [--attributes] [--ending name] [--state name] [--data name=file]
		       stm render [input] -o file.png [--png] [--scale n] [--look name] [--theme name] [--config file] [--ending name]
		       stm render --animated [input] -o folder [--look name] [--theme name] [--config file] [--ending name]
		       stm render --bundle [input] [-o output] [--look name] [--theme name] [--config file] [--ending name]
		       stm parse [input]
		       stm format [input] [-o output]
		       stm animate --expand [input]
		       stm animate --resolve [input]
		       stm animate --check [input] [--json]
		       stm mockup --reference
		       stm mockup --check [input] [--json]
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
		version prints the STM version and the mermaid.js version it was verified against

		input is a .mmd file or a .mockup file, or stdin when it is missing or -. Output goes to stdout unless -o names a
		file.
		--look names a look: mermaid, the default, or calm, calm-dark, paper, paper-dark, soft, soft-dark,
		lift, studio, midnight or neon.
		--theme names a mermaid theme, such as dark. --config names a JSON file with mermaid's site config, as
		mermaid.initialize takes it. --theme overrides its theme. --attributes writes the styles as presentation
		attributes instead of a stylesheet, for viewers without CSS, such as flutter_svg. animate --expand and
		--resolve print the block's problems to stderr.
		render writes a PNG instead of the SVG when -o ends in .png or --png is given, with the text in Liberation
		Sans, which stm carries. It draws the attribute output. --scale gives the pixels per unit of the SVG, 2 by
		default.
		render --animated writes the animation of the diagram's animation block and of a flowchart's mermaid.js edge
		animations for a player without CSS, in the
		attribute output, cut in the still's order: base.svg, layer-<n>.svg for each later run of one animated element or
		of untouched elements, and manifest.json with the steps and the tracks, all in the folder -o names. --bundle
		writes the manifest with each SVG's text inlined, as one JSON document. Both exit with 1 when the diagram does
		not animate. Of an animation with endings, --animated also writes the files of each ending it does not play to
		the folder ending-<n>, n counting the endings from 0.
		--ending names the ending of the animation block that plays, instead of the first.
		--state names the state of a .mockup file that render draws. Without it, render draws every state in a row.
		--data gives the data set name of a .mockup file from a YAML or JSON file, in place of the source's set of that
		name. It may be given once for each set.
		""";

	private static readonly UTF8Encoding Utf8 = new(encoderShouldEmitUTF8Identifier: false);

	/// <returns>0 on success, 1 when the diagram or a file is refused, and 2 on a usage error.</returns>
	public static int Run(IReadOnlyList<string> args, Func<TextReader> stdin, TextWriter stdout, TextWriter stderr)
	{
		if (args.Count == 0)
		{
			return UsageError(stderr, null);
		}

		var command = args[0];
		if (command is "-h" or "--help" or "help")
		{
			stdout.Write(Usage.ReplaceLineEndings("\n") + "\n");
			return 0;
		}

		if (command == "version")
		{
			if (args.Count > 1)
			{
				return UsageError(stderr, "version takes no arguments");
			}

			stdout.Write($"stm {StmVersion.Value}\nmermaid.js {MermaidCompatibility.MermaidJsVersion}\n");
			return 0;
		}

		if (command == "animate")
		{
			if (AnimateOptions.Parse(args, out var animateError) is not { } animate)
			{
				return UsageError(stderr, animateError);
			}

			try
			{
				return Animate(animate, stdin, stdout, stderr);
			}
			catch (Exception e) when (e is IOException or UnauthorizedAccessException or MermaidResourceLimitException)
			{
				stderr.Write($"stm: {e.Message}\n");
				return 1;
			}
		}

		if (command == "mockup")
		{
			if (MockupOptions.Parse(args, out var mockupError) is not { } mockup)
			{
				return UsageError(stderr, mockupError);
			}

			try
			{
				return MockupCommand(mockup, stdin, stdout, stderr);
			}
			catch (Exception e) when (e is IOException or UnauthorizedAccessException)
			{
				stderr.Write($"stm: {e.Message}\n");
				return 1;
			}
		}

		if (command is not ("render" or "parse" or "format"))
		{
			return UsageError(stderr, $"unknown command '{command}'");
		}

		if (Options.Parse(command, args, out var error) is not { } options)
		{
			return UsageError(stderr, error);
		}

		try
		{
			return Execute(command, options, stdin, stdout, stderr);
		}
		catch (Exception e) when (e is IOException or UnauthorizedAccessException or JsonException or MermaidResourceLimitException or MermaidParseException or NotSupportedException)
		{
			stderr.Write($"stm: {e.Message}\n");
			return 1;
		}
	}

	private static int Execute(string command, Options options, Func<TextReader> stdin, TextWriter stdout, TextWriter stderr)
	{
		MermaidValue? site = null;
		if (options.Config is not null || options.Theme is not null)
		{
			if (SiteConfig(options.Config, options.Theme, stderr) is not { } config)
			{
				return 1;
			}

			site = config;
		}

		if (options.Look is { } look && !Mermaid.CoreLooks.Any(l => l.Name == look))
		{
			stderr.Write($"stm: no look is named '{look}'\n");
			return 1;
		}

		var source = options.Input is null or "-" ? stdin().ReadToEnd() : File.ReadAllText(options.Input, Utf8);
		// A mockup is not a Mermaid diagram, so only a file of its own type is read as one.
		var mockup = options.Input is { } path && path.EndsWith(".mockup", StringComparison.OrdinalIgnoreCase);
		var mermaid = new Mermaid(
			new MermaidOptions
			{
				SiteConfig = site,
				Look = options.Look,
				Output = options.Attributes || options.Animated || options.Bundle || options.Png ? SvgOutput.Attributes : SvgOutput.Stylesheet,
				Animation = new AnimationOptions { Ending = options.Ending },
			},
			modules: mockup ? [Mockup.Module] : null,
			icons: BundledIcons.Default);
		var parsed = mermaid.TryParse(source, out var document, out var diagnostics);
		var report = command == "parse" && !mockup ? stdout : stderr;
		foreach (var diagnostic in diagnostics)
		{
			report.Write(diagnostic + "\n");
		}

		if (!parsed)
		{
			return 1;
		}

		if (command == "parse")
		{
			if (mockup)
			{
				stdout.Write(mermaid.Write(document!));
			}

			return 0;
		}

		if (options.Ending is { } ending && document!.Animation?.Endings.Any(e => e.Name == ending) != true)
		{
			var endings = document.Animation?.Endings ?? [];
			stderr.Write(endings.Count == 0
				? $"stm: {options.Input ?? "<stdin>"} has no endings, so --ending does not apply\n"
				: $"stm: {options.Input ?? "<stdin>"} has no ending named '{ending}': its endings are {string.Join(", ", endings.Select(e => $"'{e.Name}'"))}\n");
			return 1;
		}

		if ((options.State is not null || options.Data.Count > 0) && !mockup)
		{
			stderr.Write($"stm: {options.Input ?? "<stdin>"} is not a .mockup file, so {(options.State is not null ? "--state" : "--data")} does not apply\n");
			return 1;
		}

		if (command == "render")
		{
			var data = new Dictionary<string, string>(StringComparer.Ordinal);
			foreach (var (name, file) in options.Data)
			{
				data[name] = File.ReadAllText(file, Utf8);
			}

			var renderOptions = new RenderOptions { State = options.State, Data = data.Count == 0 ? null : data, Diagnostics = data.Count == 0 ? null : new List<MermaidDiagnostic>() };
			var rendered = mermaid.Render(document!, renderOptions);
			foreach (var diagnostic in renderOptions.Diagnostics ?? [])
			{
				stderr.Write(diagnostic + "\n");
			}

			if (options.Animated || options.Bundle)
			{
				return WriteAnimated(rendered, options, stdout, stderr);
			}

			if (options.Png)
			{
				return WritePng(rendered.Svg, options, stderr);
			}

			Write(rendered.Svg + "\n", options.Output, stdout);
			return 0;
		}

		Write(mermaid.Write(document!), options.Output, stdout);
		return 0;
	}

	private static void Write(string text, string? output, TextWriter stdout)
	{
		if (output is null or "-")
		{
			stdout.Write(text);
		}
		else
		{
			File.WriteAllText(output, text, Utf8);
		}
	}

	private static int WritePng(string svg, Options options, TextWriter stderr)
	{
		byte[] png;
		try
		{
			png = RasterImage.Png(svg, new RasterOptions
			{
				Scale = options.Scale ?? RasterOptions.Default.Scale,
				Fonts = [Font("LiberationSans-Regular.ttf"), Font("LiberationSans-Bold.ttf")],
			});
		}
		catch (ArgumentException e)
		{
			var message = e.ParamName is { } name ? e.Message.Replace($" (Parameter '{name}')", "", StringComparison.Ordinal) : e.Message;
			stderr.Write($"stm: {message}\n");
			return 1;
		}

		File.WriteAllBytes(options.Output!, png);
		return 0;
	}

	/// <summary>The bytes of a font file the project embeds.</summary>
	private static byte[] Font(string name)
	{
		using var stream = typeof(StmCommand).Assembly.GetManifestResourceStream(name)
			?? throw new InvalidOperationException($"stm was built without the font {name}.");
		var bytes = new byte[stream.Length];
		stream.ReadExactly(bytes);
		return bytes;
	}

	/// <summary>
	/// The bundle to the output, or base.svg, the layers and manifest.json to the folder the output names, which is made
	/// when it is missing.
	/// </summary>
	private static int WriteAnimated(RenderedSvg rendered, Options options, TextWriter stdout, TextWriter stderr)
	{
		if (!rendered.IsAnimated)
		{
			stderr.Write($"stm: {options.Input ?? "<stdin>"} does not animate: it has no animation block or edge animation, or nothing in them plays\n");
			return 1;
		}

		var animated = rendered.Animation;
		if (options.Bundle)
		{
			Write(animated.WriteBundle() + "\n", options.Output, stdout);
			return 0;
		}

		WriteFiles(options.Output!, animated);
		for (var i = 0; i < animated.Endings.Count; i++)
		{
			if (animated.Endings[i].Svg is { } other && other != animated)
			{
				WriteFiles(Path.Combine(options.Output!, "ending-" + i.ToString(System.Globalization.CultureInfo.InvariantCulture)), other);
			}
		}

		return 0;

		static void WriteFiles(string folder, AnimatedSvg animated)
		{
			Directory.CreateDirectory(folder);
			File.WriteAllText(Path.Combine(folder, "base.svg"), animated.Base + "\n", Utf8);
			foreach (var layer in animated.Layers)
			{
				File.WriteAllText(Path.Combine(folder, layer.FileName), layer.Svg + "\n", Utf8);
			}

			File.WriteAllText(Path.Combine(folder, "manifest.json"), animated.Manifest + "\n", Utf8);
		}
	}

	/// <summary>The JSON object of the config file, with <c>theme</c> set to <paramref name="theme"/> when it is given.</summary>
	private static MermaidValue? SiteConfig(string? path, string? theme, TextWriter stderr)
	{
		var entries = new OrderedDictionary<string, MermaidValue>(StringComparer.Ordinal);
		if (path is not null)
		{
			using var json = JsonDocument.Parse(
				File.ReadAllBytes(path),
				new JsonDocumentOptions { CommentHandling = JsonCommentHandling.Skip, AllowTrailingCommas = true }
			);
			if (json.RootElement.ValueKind != JsonValueKind.Object)
			{
				stderr.Write($"stm: {path} is not a JSON object\n");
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
				stderr.Write($"stm: no theme is named '{theme}'\n");
				return null;
			}

			entries["theme"] = MermaidValue.FromString(theme);
		}

		return MermaidValue.FromEntries(entries);
	}

	private static MermaidValue Value(JsonElement element) =>
		element.ValueKind switch
		{
			JsonValueKind.Object => MermaidValue.FromEntries(
				new OrderedDictionary<string, MermaidValue>(element.EnumerateObject().Select(p => KeyValuePair.Create(p.Name, Value(p.Value))), StringComparer.Ordinal)
			),
			JsonValueKind.Array => MermaidValue.FromItems([.. element.EnumerateArray().Select(Value)]),
			JsonValueKind.String => MermaidValue.FromString(element.GetString()!),
			JsonValueKind.Number => MermaidValue.FromNumber(element.GetDouble()),
			JsonValueKind.True => MermaidValue.True,
			JsonValueKind.False => MermaidValue.False,
			_ => MermaidValue.Null,
		};

	private static int UsageError(TextWriter stderr, string? message)
	{
		if (message is not null)
		{
			stderr.Write($"stm: {message}\n");
		}

		stderr.Write(Usage.ReplaceLineEndings("\n") + "\n");
		return 2;
	}

	private sealed record Options(string? Input, string? Output, string? Look, string? Theme, string? Config, bool Attributes, bool Animated, bool Bundle, string? Ending, bool Png, double? Scale, string? State, IReadOnlyList<(string Name, string File)> Data)
	{
		public static Options? Parse(string command, IReadOnlyList<string> args, out string? error)
		{
			string? input = null, output = null, look = null, theme = null, config = null, ending = null, scaleText = null, state = null;
			var data = new List<(string Name, string File)>();
			bool attributes = false, animated = false, bundle = false, png = false;
			error = null;
			for (var i = 1; i < args.Count && error is null; i++)
			{
				var arg = args[i];
				switch (arg)
				{
					case "-o" or "--output" when command != "parse":
						error = Next(args, ref i, ref output);
						break;
					case "--look" when command == "render":
						error = Next(args, ref i, ref look);
						break;
					case "--theme" when command == "render":
						error = Next(args, ref i, ref theme);
						break;
					case "--config" when command == "render":
						error = Next(args, ref i, ref config);
						break;
					case "--ending" when command == "render":
						error = Next(args, ref i, ref ending);
						break;
					case "--state" when command == "render":
						error = Next(args, ref i, ref state);
						break;
					case "--data" when command == "render":
						string? given = null;
						error = Next(args, ref i, ref given);
						if (error is not null)
						{
							break;
						}

						var equals = given!.IndexOf('=', StringComparison.Ordinal);
						if (equals <= 0 || equals == given.Length - 1)
						{
							error = $"--data needs a set's name and a file, such as --data user=user.json, not '{given}'";
						}
						else if (data.Exists(d => d.Name == given[..equals]))
						{
							error = $"--data gives the set '{given[..equals]}' twice";
						}
						else
						{
							data.Add((given[..equals], given[(equals + 1)..]));
						}

						break;
					case "--attributes" when command == "render":
						error = attributes ? $"{arg} is given twice" : null;
						attributes = true;
						break;
					case "--animated" when command == "render":
						error = animated ? $"{arg} is given twice" : null;
						animated = true;
						break;
					case "--bundle" when command == "render":
						error = bundle ? $"{arg} is given twice" : null;
						bundle = true;
						break;
					case "--png" when command == "render":
						error = png ? $"{arg} is given twice" : null;
						png = true;
						break;
					case "--scale" when command == "render":
						error = Next(args, ref i, ref scaleText);
						break;
					case ['-', _, ..]:
						error = $"{command} has no option {arg}";
						break;
					default:
						error = input is null ? null : $"{command} takes one input";
						input = arg;
						break;
				}
			}

			if (error is null && animated && !bundle && output is null or "-")
			{
				error = "--animated needs -o with the folder it writes the SVGs and the manifest to";
			}

			png = png || output is not null && output.EndsWith(".png", StringComparison.OrdinalIgnoreCase);
			error ??= png && (animated || bundle) ? "a PNG is one picture, so it is not written with --animated or --bundle"
				: png && output is null or "-" ? "--png needs -o with the file it writes the PNG to"
				: scaleText is not null && !png ? "--scale applies only to a PNG: give --png or an -o that ends in .png"
				: null;
			double? scale = null;
			if (error is null && scaleText is not null)
			{
				if (double.TryParse(scaleText, NumberStyles.Float, CultureInfo.InvariantCulture, out var value) && value > 0 && double.IsFinite(value))
				{
					scale = value;
				}
				else
				{
					error = $"--scale needs a positive number, not '{scaleText}'";
				}
			}

			return error is null ? new Options(input, output, look, theme, config, attributes, animated, bundle, ending, png, scale, state, data) : null;
		}

		// The value after the option at i, or the error when it is missing or the option was given before.
		private static string? Next(IReadOnlyList<string> args, ref int i, ref string? value)
		{
			var name = args[i];
			if (i + 1 >= args.Count)
			{
				return $"{name} needs a value";
			}

			if (value is not null)
			{
				return $"{name} is given twice";
			}

			value = args[++i];
			return null;
		}
	}
}
