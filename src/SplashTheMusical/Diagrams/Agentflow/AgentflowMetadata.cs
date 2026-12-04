using SplashTheMusical.Parsing;

namespace SplashTheMusical.Diagrams.Agentflow;

/// <summary>The rewrites <c>agentflowDb.ts</c> makes to a <c>@{ }</c> block before it reads it again.</summary>
internal static class AgentflowMetadata
{
	/// <summary>
	/// <c>stripLineTrailingCommas</c>: the commas at the end of each line of a multi-line block taken out, except inside
	/// quoted scalars, flow collections and block scalars, with a comma before a line-trailing comment counted as
	/// trailing. Writes the text and a line break to <paramref name="output"/>, and returns whether a comma went.
	/// </summary>
	public static bool StripLineTrailingCommas(ReadOnlySpan<char> body, ref PooledList<char> output)
	{
		var inSingle = false;
		var inDouble = false;
		var flowDepth = 0;
		var blockScalarIndent = -1;
		var changed = false;
		var first = true;
		foreach (var range in body.Split('\n'))
		{
			var line = body[range];
			if (!first)
			{
				output.Add('\n');
			}

			first = false;
			if (blockScalarIndent >= 0)
			{
				var indent = Indent(line);
				if (indent == line.Length || indent > blockScalarIndent)
				{
					output.AddRange(line);
					continue;
				}

				blockScalarIndent = -1;
			}

			var commentStart = -1;
			for (var i = 0; i < line.Length; i++)
			{
				var c = line[i];
				if (inDouble)
				{
					if (c == '\\')
					{
						i++;
					}
					else if (c == '"')
					{
						inDouble = false;
					}
				}
				else if (inSingle)
				{
					if (c == '\'')
					{
						inSingle = false;
					}
				}
				else if (c == '"')
				{
					inDouble = true;
				}
				else if (c == '\'')
				{
					inSingle = true;
				}
				else if (c == '#' && (i == 0 || line[i - 1] is ' ' or '\t'))
				{
					commentStart = i;
					break;
				}
				else if (c is '[' or '{')
				{
					flowDepth++;
				}
				else if (c is ']' or '}')
				{
					flowDepth = Math.Max(0, flowDepth - 1);
				}
			}

			if (inSingle || inDouble || flowDepth > 0)
			{
				output.AddRange(line);
				continue;
			}

			var code = commentStart >= 0 ? line[..commentStart] : line;
			if (OpensBlockScalar(code))
			{
				blockScalarIndent = Indent(line);
				output.AddRange(line);
				continue;
			}

			var end = code.Length;
			while (end > 0 && code[end - 1] is ' ' or '\t')
			{
				end--;
			}

			if (end > 0 && code[end - 1] == ',')
			{
				output.AddRange(code[..(end - 1)]);
				output.AddRange(code[end..]);
				changed = true;
			}
			else
			{
				output.AddRange(code);
			}

			output.AddRange(line[code.Length..]);
		}

		output.Add('\n');
		return changed;
	}

	/// <summary><c>line.length - line.trimStart().length</c>.</summary>
	private static int Indent(ReadOnlySpan<char> line)
	{
		var indent = 0;
		while (indent < line.Length && PreambleParser.IsSpace(line[indent]))
		{
			indent++;
		}

		return indent;
	}

	/// <summary><c>/:\s*[&gt;|][\d+-]*\s*$/</c>.</summary>
	private static bool OpensBlockScalar(ReadOnlySpan<char> code)
	{
		var at = code.Length;
		while (at > 0 && PreambleParser.IsSpace(code[at - 1]))
		{
			at--;
		}

		while (at > 0 && (char.IsAsciiDigit(code[at - 1]) || code[at - 1] is '+' or '-'))
		{
			at--;
		}

		if (at == 0 || code[at - 1] is not '>' and not '|')
		{
			return false;
		}

		at--;
		while (at > 0 && PreambleParser.IsSpace(code[at - 1]))
		{
			at--;
		}

		return at > 0 && code[at - 1] == ':';
	}
}
