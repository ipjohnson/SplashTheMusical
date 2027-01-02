using System.Buffers;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;

namespace SplashTheMusical.Native;

/// <summary>Draws a source with options in JSON, and gives every failure as a status and a report. It never throws.</summary>
internal static class NativeRenderer
{
	private static readonly UTF8Encoding StrictUtf8 = new(encoderShouldEmitUTF8Identifier: false, throwOnInvalidBytes: true);

	private static readonly JsonWriterOptions ReportOptions = new() { Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping };

	public static RenderOutcome Render(ReadOnlySpan<byte> source, ReadOnlySpan<byte> options)
	{
		var diagnostics = new List<MermaidDiagnostic>();
		try
		{
			var text = StrictUtf8.GetString(source);
			var renderOptions = RenderOptionsReader.Read(options) with { Diagnostics = diagnostics };
			if (!Mermaid.Default.TryParse(text, out var document, out var found))
			{
				return Failed(RenderStatus.DiagramError, new MermaidParseException(found).Message, found);
			}

			diagnostics.AddRange(found);
			var svg = new ArrayBufferWriter<byte>(16 * 1024);
			Mermaid.Default.RenderSvg(document!, svg, renderOptions);
			return new RenderOutcome(RenderStatus.Drawn, svg.WrittenMemory, Report(null, diagnostics));
		}
		catch (MermaidParseException exception)
		{
			diagnostics.AddRange(exception.Diagnostics);
			return Failed(RenderStatus.DiagramError, exception.Message, diagnostics);
		}
		catch (DecoderFallbackException)
		{
			return Failed(RenderStatus.ArgumentError, "The source is not UTF-8.", []);
		}
		catch (RenderOptionsException exception)
		{
			return Failed(RenderStatus.ArgumentError, exception.Message, []);
		}
		catch (ArgumentException exception) when (exception.ParamName == "options")
		{
			return Failed(RenderStatus.ArgumentError, exception.Message.Replace(" (Parameter 'options')", ""), []);
		}
		catch (Exception exception)
		{
			return Failed(RenderStatus.InternalError, $"{exception.GetType().Name}: {exception.Message}", diagnostics);
		}
	}

	public static RenderOutcome Failed(RenderStatus status, string message, IReadOnlyList<MermaidDiagnostic> diagnostics) =>
		new(status, ReadOnlyMemory<byte>.Empty, Report(message, diagnostics));

	private static ReadOnlyMemory<byte> Report(string? message, IReadOnlyList<MermaidDiagnostic> diagnostics)
	{
		var output = new ArrayBufferWriter<byte>();
		using var writer = new Utf8JsonWriter(output, ReportOptions);
		writer.WriteStartObject();
		if (message is not null)
		{
			writer.WriteString("message", message);
		}

		writer.WriteStartArray("diagnostics");
		foreach (var diagnostic in diagnostics)
		{
			writer.WriteStartObject();
			writer.WriteString("severity", SeverityName(diagnostic.Severity));
			writer.WriteString("message", diagnostic.Message);
			writer.WriteNumber("line", diagnostic.Line);
			writer.WriteNumber("column", diagnostic.Column);
			writer.WriteNumber("length", diagnostic.Length);
			if (diagnostic.Code is { } code)
			{
				writer.WriteString("code", code);
			}

			if (diagnostic.File is { } file)
			{
				writer.WriteString("file", file);
			}

			writer.WriteEndObject();
		}

		writer.WriteEndArray();
		writer.WriteEndObject();
		writer.Flush();
		return output.WrittenMemory;
	}

	private static string SeverityName(DiagnosticSeverity severity) => severity switch
	{
		DiagnosticSeverity.Error => "error",
		DiagnosticSeverity.Warning => "warning",
		_ => "info",
	};
}
