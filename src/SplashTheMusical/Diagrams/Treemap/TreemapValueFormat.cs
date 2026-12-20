// Upstream: packages/mermaid/src/diagrams/treemap/renderer.ts
using SplashTheMusical.Config;

namespace SplashTheMusical.Diagrams.Treemap;

/// <summary>
/// The <c>valueFormat</c> function of the treemap renderer's <c>draw</c>: <c>$0,0</c> as <c>$</c> before
/// <c>d3.format(",")</c>, a format that starts with <c>$</c> and holds a comma as <c>$</c> before <c>,</c> and its first
/// precision, any other format that starts with <c>$</c> as <c>$</c> before the rest, and else the format itself. A
/// format d3 refuses, or a value that is not a string, falls back to <c>,</c>.
/// </summary>
/// <remarks>
/// The two <c>$</c> forms with a rest call <c>d3.format</c> for each value, outside the renderer's <c>try</c>, so a
/// rest d3 refuses fails the render with d3's message.
/// </remarks>
internal sealed class TreemapValueFormat
{
	private readonly D3Format? _format;
	private readonly string? _lazy;
	private readonly long _maxLength;
	private D3Format? _lazyFormat;

	private TreemapValueFormat(D3Format? format, string? lazy, long maxLength)
	{
		_format = format;
		_lazy = lazy;
		_maxLength = maxLength;
	}

	/// <summary>The value format of a <c>treemap.valueFormat</c> config value.</summary>
	/// <param name="maxLength">The longest text a <c>width</c> may pad a value to.</param>
	public static TreemapValueFormat For(MermaidValue? valueFormat, long maxLength)
	{
		var text = valueFormat is null || !TreemapConfig.Truthy(valueFormat) ? "," : valueFormat.Kind == MermaidValueKind.String ? valueFormat.String : null;
		if (text is null)
		{
			// formatStr.startsWith throws on a value that is not a string, and the catch uses ",".
			return new TreemapValueFormat(D3Format.Create(",", maxLength), null, maxLength);
		}

		if (text == "$0,0")
		{
			return new TreemapValueFormat(D3Format.Create(",", maxLength), "", maxLength);
		}

		if (text.StartsWith('$') && text.Contains(',', StringComparison.Ordinal))
		{
			return new TreemapValueFormat(null, "," + Precision(text), maxLength);
		}

		if (text.StartsWith('$'))
		{
			return new TreemapValueFormat(null, text[1..], maxLength);
		}

		try
		{
			return new TreemapValueFormat(D3Format.Create(text, maxLength), null, maxLength);
		}
		catch (MermaidFormatException)
		{
			return new TreemapValueFormat(D3Format.Create(",", maxLength), null, maxLength);
		}
	}

	/// <summary>The text of a value.</summary>
	/// <exception cref="MermaidParseException">The format after a <c>$</c> is one d3 refuses.</exception>
	public string Format(double value)
	{
		if (_lazy is null)
		{
			return _format!.Format(value);
		}

		if (_format is not null)
		{
			return "$" + _format.Format(value);
		}

		if (_lazyFormat is null)
		{
			try
			{
				_lazyFormat = D3Format.Create(_lazy, _maxLength);
			}
			catch (MermaidFormatException e)
			{
				throw new MermaidParseException(new MermaidDiagnostic(DiagnosticSeverity.Error, e.Message, 0, 0));
			}
		}

		return "$" + _lazyFormat.Format(value);
	}

	/// <summary>The first match of <c>/\.\d+/</c>, or empty.</summary>
	private static string Precision(string text)
	{
		for (var i = 0; i + 1 < text.Length; i++)
		{
			if (text[i] == '.' && char.IsAsciiDigit(text[i + 1]))
			{
				var end = i + 1;
				while (end < text.Length && char.IsAsciiDigit(text[end]))
				{
					end++;
				}

				return text[i..end];
			}
		}

		return "";
	}
}
