namespace SplashTheMusical.Diagrams.EventModeling;

/// <summary>
/// The data text <c>calculateTextProps</c> in the eventmodeling <c>db.ts</c> puts under a frame's name, and the
/// measuring of it that refuses a diagram. The text is the frame's inline data from after its first <c>{</c> to the
/// character before its last <c>}</c>, or, when the frame names a data statement, that statement's block from after
/// its first <c>{\n</c> to the character before its last <c>}</c>, with <c>&lt;br/&gt;</c> added. <c>wrapLabel</c>
/// measures each space-separated word of a text without a line break tag, and <c>calculateTextDimensions</c> each line
/// of the box's text, with its spaces made <c>&amp;nbsp;</c>, as SVG text. Text of only tabs and line breaks has no box
/// there, and the measuring throws <see cref="Refusal"/>.
/// </summary>
/// <remarks>
/// The text is not run through <c>sanitizeText</c> first, and a word wider than the box, which <c>breakString</c>
/// measures a character at a time, is not measured.
/// </remarks>
internal static class EventModelingText
{
	public const string Refusal = "svg element not in render tree";

	/// <summary>Whether mermaid.js's measuring of some frame's data text throws.</summary>
	public static bool Refuses(EventModelingDocument document)
	{
		ArgumentNullException.ThrowIfNull(document);
		foreach (var frame in document.Frames)
		{
			if (DataText(document, frame) is not { } data)
			{
				continue;
			}

			if (!HasBreak(data.Text))
			{
				foreach (var word in data.Text.Split(' '))
				{
					if (IsBlank(word))
					{
						return true;
					}
				}
			}
			else if (HasBlankLine(data.Text, data.FromData))
			{
				return true;
			}
		}

		return false;
	}

	/// <summary>The frame's data text before <c>wrapLabel</c>, and whether it comes from a data statement.</summary>
	private static (string Text, bool FromData)? DataText(EventModelingDocument document, EventModelingFrame frame)
	{
		(string Text, bool FromData)? text = null;
		if (frame.DataInline is { Length: > 0 } inline)
		{
			var after = JsSubstring(inline, inline.IndexOf('{', StringComparison.Ordinal) + 1, inline.Length);
			text = (JsSubstring(after, 0, after.LastIndexOf('}') - 1), false);
		}

		if (frame.DataReference is { } reference && document.Data.Find(d => d.Name == reference) is { } data)
		{
			var after = JsSubstring(data.Block, data.Block.IndexOf("{\n", StringComparison.Ordinal) + 2, data.Block.Length);
			text = (JsSubstring(after, 0, after.LastIndexOf('}') - 1), true);
		}

		return text;
	}

	/// <summary>
	/// Whether a line of the box's text between two line break tags is blank. The text's first line joins the
	/// <c>code</c> element's start tag, and its last line its end tag unless the <c>&lt;br/&gt;</c> of a data statement
	/// follows it.
	/// </summary>
	private static bool HasBlankLine(string text, bool fromData)
	{
		var start = -1;
		for (var at = 0; at < text.Length; at++)
		{
			var length = BreakLength(text.AsSpan(at));
			if (length == 0)
			{
				continue;
			}

			if (start >= 0 && IsBlank(text.AsSpan(start, at - start)))
			{
				return true;
			}

			start = at + length;
			at += length - 1;
		}

		return fromData && start >= 0 && IsBlank(text.AsSpan(start));
	}

	private static bool HasBreak(string text)
	{
		for (var at = 0; at < text.Length; at++)
		{
			if (BreakLength(text.AsSpan(at)) > 0)
			{
				return true;
			}
		}

		return false;
	}

	/// <summary><c>/&lt;\/?br\s*\/?&gt;/i</c> at the start of <paramref name="text"/>: its length, or 0.</summary>
	private static int BreakLength(ReadOnlySpan<char> text)
	{
		if (text.IsEmpty || text[0] != '<')
		{
			return 0;
		}

		var at = 1;
		if (at < text.Length && text[at] == '/')
		{
			at++;
		}

		if (at + 2 > text.Length || !text.Slice(at, 2).Equals("br", StringComparison.OrdinalIgnoreCase))
		{
			return 0;
		}

		at += 2;
		while (at < text.Length && Parsing.PreambleParser.IsSpace(text[at]))
		{
			at++;
		}

		if (at < text.Length && text[at] == '/')
		{
			at++;
		}

		return at < text.Length && text[at] == '>' ? at + 1 : 0;
	}

	/// <summary>
	/// Whether SVG text of <paramref name="text"/> has no box: it is not empty, which mermaid.js draws as a zero width
	/// space, and holds only tabs and line breaks. A space is not blank, because the word gets one more and a line
	/// has <c>&amp;nbsp;</c> in its place.
	/// </summary>
	private static bool IsBlank(ReadOnlySpan<char> text)
	{
		if (text.IsEmpty)
		{
			return false;
		}

		foreach (var c in text)
		{
			if (c is not ('\t' or '\n' or '\r'))
			{
				return false;
			}
		}

		return true;
	}

	/// <summary>JavaScript's <c>substring</c>: each end clamped to the text, and the two swapped when the start is after the end.</summary>
	private static string JsSubstring(string text, int start, int end)
	{
		start = Math.Clamp(start, 0, text.Length);
		end = Math.Clamp(end, 0, text.Length);
		return start <= end ? text[start..end] : text[end..start];
	}
}
