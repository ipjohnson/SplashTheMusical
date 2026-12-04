using System.Text;
using SplashTheMusical.Diagrams.Pie;
using SplashTheMusical.Parsing;
using SplashTheMusical.Writing;

namespace SplashTheMusical.Diagrams.Wardley;

/// <summary>
/// Writes a <see cref="WardleyDocument"/> as <c>wardley.langium</c> reads it: <c>wardley-beta</c>, then one statement per
/// line, indented two spaces, kind by kind: the title, the accessibility statements, <c>size</c>, <c>evolution</c>,
/// the anchors, components, pipelines, notes, annotations, accelerators, deaccelerators, links and <c>evolve</c>
/// statements. A name is written without quotes where it lexes as one <c>NAME_WITH_SPACES</c>, and otherwise as a
/// <c>STRING</c> in double quotes, as <see cref="PieWriter.WriteLabel"/> writes a pie label. Decimals are written in
/// positional notation with a point, which <c>WARDLEY_NUMBER</c> needs.
/// </summary>
/// <remarks>
/// A document is refused when no text reads back as it: a title or an accessibility text that the value converter
/// changes, a link label with space at its ends or a line break, an arrow label with <c>'</c>, one stage, a pipeline
/// without components, a number that is negative or NaN, or not whole where the grammar has <c>INT</c>, text that
/// mermaid.js changes before the lexer reads it, and a document that <c>populateDb</c> refuses, as
/// <see cref="WardleyParser.PopulateError"/> names it.
/// </remarks>
internal static class WardleyWriter
{
	private const string Indent = "  ";

	public static void Write(WardleyDocument document, StringBuilder output)
	{
		ArgumentNullException.ThrowIfNull(document);
		ArgumentNullException.ThrowIfNull(output);
		if (WardleyParser.PopulateError(document) is { } error)
		{
			throw new ArgumentException($"mermaid.js refuses the document: {error}", nameof(document));
		}

		var body = new StringBuilder();
		body.Append("wardley-beta\n");
		WriteTitleAndAccessibility(body, document);
		if (document.Size is { } size)
		{
			body.Append(Indent).Append("size [");
			WriteInt(body, size.Width);
			body.Append(", ");
			WriteInt(body, size.Height);
			body.Append("]\n");
		}

		WriteStages(body, document.Stages);
		foreach (var anchor in document.Anchors)
		{
			body.Append(Indent).Append("anchor ");
			WriteName(body, anchor.Name);
			WritePosition(body, anchor.Visibility, anchor.Evolution);
			body.Append('\n');
		}

		foreach (var component in document.Components)
		{
			WriteComponent(body, component);
		}

		foreach (var pipeline in document.Pipelines)
		{
			WritePipeline(body, pipeline);
		}

		foreach (var note in document.Notes)
		{
			body.Append(Indent).Append("note ");
			PieWriter.WriteLabel(body, note.Text);
			WritePosition(body, note.Visibility, note.Evolution);
			body.Append('\n');
		}

		if (document.AnnotationsBox is { } box)
		{
			body.Append(Indent).Append("annotations");
			WritePosition(body, box.Visibility, box.Evolution);
			body.Append('\n');
		}

		foreach (var annotation in document.Annotations)
		{
			body.Append(Indent).Append("annotation ");
			WriteInt(body, annotation.Number);
			body.Append(',');
			WritePosition(body, annotation.Visibility, annotation.Evolution);
			body.Append(' ');
			PieWriter.WriteLabel(body, annotation.Text);
			body.Append('\n');
		}

		WriteAccelerators(body, "accelerator ", document.Accelerators);
		WriteAccelerators(body, "deaccelerator ", document.Deaccelerators);
		foreach (var link in document.Links)
		{
			WriteLink(body, link);
		}

		foreach (var evolve in document.Evolves)
		{
			body.Append(Indent).Append("evolve ");
			WriteName(body, evolve.Component);
			body.Append(' ');
			WriteDecimal(body, evolve.Target);
			body.Append('\n');
		}

		var written = body.ToString();
		if (written.Contains("ﬂ°", StringComparison.Ordinal) || written.Contains("¶ß", StringComparison.Ordinal) || !PieWriter.Survives(written))
		{
			throw new ArgumentException($"The text {written} cannot be written so that it reads back as itself.", nameof(document));
		}

		output.Append(written);
	}

	private static void WriteTitleAndAccessibility(StringBuilder body, WardleyDocument document)
	{
		if (document.DiagramTitle is { } title)
		{
			var line = title.Length > 0 ? "title " + title : "title";
			CheckLine(line, title, WardleyTokenKind.Title);
			body.Append(Indent).Append(line).Append('\n');
		}

		if (document.AccessibilityTitle is { } accTitle)
		{
			CheckLine("accTitle: " + accTitle, accTitle, WardleyTokenKind.AccTitle);
		}

		if (document.AccessibilityDescription is { } accDescr)
		{
			CheckLine(
				accDescr.AsSpan().IndexOfAny('\r', '\n') < 0 ? "accDescr: " + accDescr : "accDescr {\n" + accDescr + "\n}",
				accDescr,
				WardleyTokenKind.AccDescr);
		}

		PreambleWriter.WriteAccessibility(body, document, Indent);
	}

	private static void WriteStages(StringBuilder body, List<WardleyStage> stages)
	{
		if (stages.Count == 0)
		{
			return;
		}

		if (stages.Count == 1)
		{
			throw new ArgumentException("An evolution statement has two stages or more.", nameof(stages));
		}

		body.Append(Indent).Append("evolution ");
		for (var i = 0; i < stages.Count; i++)
		{
			var stage = stages[i] ?? throw new ArgumentException("A stage is null.", nameof(stages));
			if (i > 0)
			{
				body.Append(" -> ");
			}

			WriteName(body, stage.Name);
			if (stage.Boundary is { } boundary)
			{
				body.Append('@');
				WriteDecimal(body, boundary);
			}

			if (stage.SecondName is { } second)
			{
				body.Append(" / ");
				WriteName(body, second);
			}
		}

		body.Append('\n');
	}

	private static void WriteComponent(StringBuilder body, WardleyComponent component)
	{
		body.Append(Indent).Append("component ");
		WriteName(body, component.Name);
		WritePosition(body, component.Visibility, component.Evolution);
		WriteLabel(body, component.Label);
		if (component.Strategy is { } strategy)
		{
			body.Append(strategy switch
			{
				WardleyStrategy.Build => " (build)",
				WardleyStrategy.Buy => " (buy)",
				WardleyStrategy.Outsource => " (outsource)",
				WardleyStrategy.Market => " (market)",
				_ => throw new ArgumentException($"The strategy {strategy} is not one of the grammar's.", nameof(component)),
			});
		}

		if (component.Inertia)
		{
			body.Append(" inertia");
		}

		body.Append('\n');
	}

	private static void WritePipeline(StringBuilder body, WardleyPipeline pipeline)
	{
		if (pipeline.Components.Count == 0)
		{
			throw new ArgumentException($"The pipeline {pipeline.Parent} has no components, which the grammar needs.", nameof(pipeline));
		}

		body.Append(Indent).Append("pipeline ");
		WriteName(body, pipeline.Parent);
		body.Append(" {\n");
		foreach (var component in pipeline.Components)
		{
			body.Append(Indent).Append(Indent).Append("component ");
			WriteName(body, component.Name);
			body.Append(" [");
			WriteDecimal(body, component.Evolution);
			body.Append(']');
			WriteLabel(body, component.Label);
			body.Append('\n');
		}

		body.Append(Indent).Append("}\n");
	}

	private static void WriteAccelerators(StringBuilder body, string keyword, List<WardleyAccelerator> accelerators)
	{
		foreach (var accelerator in accelerators)
		{
			body.Append(Indent).Append(keyword);
			WriteName(body, accelerator.Name);
			WritePosition(body, accelerator.Visibility, accelerator.Evolution);
			body.Append('\n');
		}
	}

	private static void WriteLink(StringBuilder body, WardleyLink link)
	{
		body.Append(Indent);
		WriteName(body, link.From);
		WritePort(body, link.FromPort);
		switch (link.Arrow)
		{
			case null or WardleyArrow.Plain or WardleyArrow.Solid or WardleyArrow.Dashed or WardleyArrow.Head:
				if (link.ArrowLabel is not null || link.ArrowFlow is not null)
				{
					throw new ArgumentException("Only a flow arrow has a label and a direction.", nameof(link));
				}

				if (link.Arrow is not null)
				{
					body.Append(' ').Append(WardleyData.ArrowText(link));
				}

				break;
			case WardleyArrow.Flow:
				if (link.ArrowLabel is not { } label || label.Contains('\'', StringComparison.Ordinal) || link.ArrowFlow is null)
				{
					throw new ArgumentException("A flow arrow has a direction and a label without '.", nameof(link));
				}

				body.Append(' ').Append(WardleyData.ArrowText(link));
				break;
			default:
				throw new ArgumentException($"The arrow {link.Arrow} is not one of the grammar's.", nameof(link));
		}

		body.Append(' ');
		WriteName(body, link.To, bare: link.Arrow is not null || link.FromPort is not null);
		WritePort(body, link.ToPort);
		if (link.Label is { } text)
		{
			if (text.AsSpan().IndexOfAny('\n', '\r') >= 0 || (text.Length > 0 && (PreambleParser.IsSpace(text[0]) || PreambleParser.IsSpace(text[^1]))))
			{
				throw new ArgumentException($"The link label {text} has a line break or space at its ends, which the value converter trims.", nameof(link));
			}

			body.Append(" ; ").Append(text);
		}

		body.Append('\n');
	}

	private static void WritePort(StringBuilder body, WardleyFlow? port)
	{
		if (port is { } flow)
		{
			body.Append(flow switch
			{
				WardleyFlow.Forward => " +>",
				WardleyFlow.Backward => " +<",
				WardleyFlow.Both => " +<>",
				_ => throw new ArgumentException($"The port {flow} is not one of the grammar's.", nameof(port)),
			});
		}
	}

	private static void WriteLabel(StringBuilder body, WardleyOffset? label)
	{
		if (label is not { } offset)
		{
			return;
		}

		body.Append(" label [");
		WriteSigned(body, offset.X);
		body.Append(", ");
		WriteSigned(body, offset.Y);
		body.Append(']');
	}

	/// <summary>An optional <c>-</c> and an <c>INT</c>. The sign of -0 is written, as <c>-1 * 0</c> gives it.</summary>
	private static void WriteSigned(StringBuilder body, double value)
	{
		if (double.IsNegative(value))
		{
			body.Append('-');
		}

		WriteInt(body, Math.Abs(value));
	}

	/// <summary><c>[visibility, evolution]</c>, after a space.</summary>
	private static void WritePosition(StringBuilder body, double visibility, double evolution)
	{
		body.Append(" [");
		WriteDecimal(body, visibility);
		body.Append(", ");
		WriteDecimal(body, evolution);
		body.Append(']');
	}

	/// <summary>
	/// The name without quotes when the lexer reads it whole as a <c>NAME_WITH_SPACES</c> and no terminal before that one
	/// matches at its start, and otherwise in double quotes. <paramref name="bare"/> is false where a name follows another
	/// name with only space between, which <c>NAME_WITH_SPACES</c> would join.
	/// </summary>
	private static void WriteName(StringBuilder body, string name, bool bare = true)
	{
		ArgumentNullException.ThrowIfNull(name);
		if (bare && name.Length > 0 && WardleyLexer.Name(name) == name.Length && WardleyLexer.Strategy(name) == 0 && WardleyLexer.Keyword(name, out _) == 0)
		{
			body.Append(name);
			return;
		}

		PieWriter.WriteLabel(body, name);
	}

	/// <summary>A <c>WARDLEY_NUMBER</c>: the value in positional notation, with <c>.0</c> added to a whole number.</summary>
	private static void WriteDecimal(StringBuilder body, double value)
	{
		if (double.IsNaN(value) || double.IsNegative(value))
		{
			throw new ArgumentException($"The number {value} is negative or NaN, which WARDLEY_NUMBER does not read.", nameof(value));
		}

		var start = body.Length;
		PieWriter.WriteNumber(body, value);
		if (body.ToString(start, body.Length - start).IndexOf('.', StringComparison.Ordinal) < 0)
		{
			body.Append(".0");
		}
	}

	/// <summary>An <c>INT</c>: a whole number of 0 or more in positional notation, which <c>parseInt</c> reads back.</summary>
	private static void WriteInt(StringBuilder body, double value)
	{
		if (double.IsNegative(value) || !(double.IsInteger(value) || double.IsPositiveInfinity(value)))
		{
			throw new ArgumentException($"The number {value} is not a whole number of 0 or more, which INT does not read.", nameof(value));
		}

		PieWriter.WriteNumber(body, value);
	}

	/// <summary>Refuses a value that the statement would not read back as itself.</summary>
	private static void CheckLine(string statement, string value, WardleyTokenKind kind)
	{
		var read = new PooledList<char>(statement.Length);
		try
		{
			var length = kind switch
			{
				WardleyTokenKind.Title => CommonTerminals.Title(statement),
				WardleyTokenKind.AccTitle => CommonTerminals.AccTitle(statement),
				_ => CommonTerminals.AccDescr(statement),
			};
			if (length == statement.Length)
			{
				switch (kind)
				{
					case WardleyTokenKind.Title:
						CommonTerminals.TitleValue(statement, ref read);
						break;
					case WardleyTokenKind.AccTitle:
						CommonTerminals.AccTitleValue(statement, ref read);
						break;
					default:
						CommonTerminals.AccDescrValue(statement, ref read);
						break;
				}
			}

			if (length != statement.Length || !read.AsSpan().SequenceEqual(value))
			{
				throw new ArgumentException($"The text {value} of a Wardley map's {kind} statement does not read back as itself.", nameof(value));
			}
		}
		finally
		{
			read.Dispose();
		}
	}
}
