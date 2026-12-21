using System.Text;
using System.Text.Json;
using SplashTheMusical.Commands;
using SplashTheMusical.IconPacks;
using SplashTheMusical.Icons;
using SplashTheMusical.Raster;

namespace SplashTheMusical.Cli;

/// <summary>
/// The <c>stm</c> command of .NET: the host of <see cref="Commands.StmCommand"/>, which the npm <c>stm</c> runs too,
/// and the commands animate and mockup and the animated render, which only .NET's runs yet.
/// </summary>
public static partial class StmCommand
{
	public const string Usage = Commands.StmCommand.Usage;

	private static readonly UTF8Encoding Utf8 = new(encoderShouldEmitUTF8Identifier: false);

	/// <returns>0 on success, 1 when the diagram or a file is refused, and 2 on a usage error.</returns>
	public static int Run(IReadOnlyList<string> args, Func<TextReader> stdin, TextWriter stdout, TextWriter stderr)
	{
		try
		{
			return Commands.StmCommand.Run(args, new DotNetHost(stdin, stdout, stderr));
		}
		// The exceptions of .NET that the shared command cannot catch in InauguralSwim's subset.
		catch (Exception e) when (e is IOException or UnauthorizedAccessException or NotSupportedException)
		{
			stderr.Write($"stm: {e.Message}\n");
			return 1;
		}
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

	/// <summary>.NET's files, console, SkiaSharp's PNG in the Liberation Sans that stm embeds, and the bundled icons.</summary>
	private sealed class DotNetHost(Func<TextReader> stdin, TextWriter stdout, TextWriter stderr) : IStmHost
	{
		public string Version => StmVersion.Value;

		public IIconProvider? Icons => BundledIcons.Default;

		public string ReadStdin() => stdin().ReadToEnd();

		public string ReadText(string path) => File.ReadAllText(path, Utf8);

		public byte[] ReadBytes(string path) => File.ReadAllBytes(path);

		public void WriteText(string path, string text) => File.WriteAllText(path, text, Utf8);

		public void WriteStdout(string text) => stdout.Write(text);

		public void WriteStderr(string text) => stderr.Write(text);

		public string JsonMessage(JsonException exception) => exception.Message;

		public string? WritePng(string path, string svg, double scale, IReadOnlyList<string> fonts)
		{
			var files = new List<byte[]>();
			if (fonts.Count == 0)
			{
				files.Add(Font("LiberationSans-Regular.ttf"));
				files.Add(Font("LiberationSans-Bold.ttf"));
			}
			else
			{
				foreach (var font in fonts)
				{
					files.Add(File.ReadAllBytes(font));
				}
			}

			byte[] png;
			try
			{
				png = RasterImage.Png(svg, new RasterOptions { Scale = scale, Fonts = files });
			}
			catch (ArgumentException e)
			{
				return e.ParamName is { } name ? e.Message.Replace($" (Parameter '{name}')", "", StringComparison.Ordinal) : e.Message;
			}

			File.WriteAllBytes(path, png);
			return null;
		}

		public int WriteAnimated(RenderedSvg rendered, string name, string? output, bool bundle) =>
			StmCommand.WriteAnimated(rendered, name, output, bundle, this);

		public int RunCommand(IReadOnlyList<string> args)
		{
			if (args[0] == "animate")
			{
				if (AnimateOptions.Parse(args, out var animateError) is not { } animate)
				{
					return Commands.StmCommand.UsageError(this, animateError);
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

			if (MockupOptions.Parse(args, out var mockupError) is not { } mockup)
			{
				return Commands.StmCommand.UsageError(this, mockupError);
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
	}

	/// <summary>
	/// The bundle to the output, or base.svg, the layers and manifest.json to the folder the output names, which is made
	/// when it is missing.
	/// </summary>
	private static int WriteAnimated(RenderedSvg rendered, string name, string? output, bool bundle, IStmHost host)
	{
		if (!rendered.IsAnimated)
		{
			host.WriteStderr($"stm: {name} does not animate: it has no animation block or edge animation, or nothing in them plays\n");
			return 1;
		}

		var animated = rendered.Animation;
		if (bundle)
		{
			Commands.StmCommand.Write(host, animated.WriteBundle() + "\n", output);
			return 0;
		}

		WriteFiles(output!, animated);
		for (var i = 0; i < animated.Endings.Count; i++)
		{
			if (animated.Endings[i].Svg is { } other && other != animated)
			{
				WriteFiles(Path.Combine(output!, "ending-" + i.ToString(System.Globalization.CultureInfo.InvariantCulture)), other);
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
}
