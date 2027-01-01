namespace SplashTheMusical.Viewer;

/// <summary>
/// Classifies an STM source for an editor, which colours each span by its <see cref="SourceKind"/>. Both viewers'
/// editors call it, so the web and Flutter editors colour a source the same way. It runs no parser: it reads the
/// source once, so it can run on every keystroke, and it gives spans for a source that does not parse.
/// </summary>
/// <remarks>
/// It reads the front matter between <c>---</c> lines, the directives and comments before the type line, and the
/// type line's keyword. That keyword chooses the table of the diagram type in <c>SourceTables</c>, which says how
/// the body is read. A type without a table gets the comments, directives, strings and numbers of its body. A source
/// with no type line that starts as a JSON object or a YAML mapping does, such as an OpenAPI spec or a JSON Schema, is
/// read as YAML.
/// </remarks>
public static class SourceClassifier
{
	/// <summary>
	/// The spans of <paramref name="source"/>, in source order, over UTF-16 offsets. No two overlap, and a character in
	/// no span, such as a space, has no kind.
	/// </summary>
	public static IReadOnlyList<SourceSpan> Classify(string source)
	{
		var scan = new SourceScan(source);
		var at = scan.FrontMatter();
		while (at < source.Length)
		{
			var c = source[at];
			if (c == '\n' || SourceScan.IsSpace(c))
			{
				at++;
			}
			else if (scan.IsPercent(at))
			{
				at = scan.Percent(at);
			}
			else
			{
				break;
			}
		}

		var typeEnd = at;
		while (typeEnd < source.Length && (SourceScan.IsWordChar(source[typeEnd]) || source[typeEnd] == '-'))
		{
			typeEnd++;
		}

		var table = SourceTables.For(source, at, typeEnd - at);
		if (table == SourceTables.Fallback && scan.StartsDocument(at))
		{
			scan.Document(at);
			return scan.Spans;
		}

		scan.Add(SourceKind.DiagramType, at, typeEnd);
		switch (table.Body)
		{
			case SourceBody.Flowchart:
				scan.Flowchart(typeEnd, table);
				break;
			case SourceBody.Mockup:
				scan.Mockup(typeEnd);
				break;
			case SourceBody.Yaml:
				scan.Data(typeEnd);
				break;
			default:
				scan.Lines(typeEnd, source.Length, table);
				break;
		}

		return scan.Spans;
	}

	/// <summary>The name of a kind, as an editor's style names it: <c>front-matter-key</c>, <c>keyword</c>, <c>class-name</c> and so on.</summary>
	public static string KindName(SourceKind kind) => kind switch
	{
		SourceKind.FrontMatterKey => "front-matter-key",
		SourceKind.FrontMatterValue => "front-matter-value",
		SourceKind.Directive => "directive",
		SourceKind.Comment => "comment",
		SourceKind.DiagramType => "diagram-type",
		SourceKind.Keyword => "keyword",
		SourceKind.Id => "id",
		SourceKind.ClassName => "class-name",
		SourceKind.Property => "property",
		SourceKind.Text => "text",
		SourceKind.String => "string",
		SourceKind.Number => "number",
		SourceKind.Operator => "operator",
		_ => "punctuation",
	};
}
