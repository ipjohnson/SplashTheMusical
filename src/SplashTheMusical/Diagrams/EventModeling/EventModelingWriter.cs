using System.Text;
using SplashTheMusical.Writing;

namespace SplashTheMusical.Diagrams.EventModeling;

/// <summary>
/// Writes an <see cref="EventModelingDocument"/> as <c>event-modeling.langium</c> reads it: <c>eventmodeling</c>, then
/// the entities, the frames, the data statements, the notes and the given-when-then blocks, one statement per line
/// indented four spaces. A data block's lines are written as the model holds them, so its <c>}</c> starts a line. A
/// given-when-then block puts each keyword on a line indented eight spaces and each statement on a line indented
/// twelve. The annotations of a statement stand above it, with its indentation.
/// </summary>
/// <remarks>
/// The writer parses its text back and refuses a document that does not read back as itself: a name the grammar does
/// not read as one token, such as a keyword, a frame name that is not one to three digits, inline data or a block that
/// its terminal reads to another end, a data type on a frame without inline data, text that mermaid.js rewrites before
/// the lexer reads it, two frames of one name, and an accessibility title or description, which mermaid.js has no
/// statement for.
/// </remarks>
internal static class EventModelingWriter
{
	private const string Indent = "    ";

	public static void Write(EventModelingDocument document, StringBuilder output)
	{
		ArgumentNullException.ThrowIfNull(document);
		ArgumentNullException.ThrowIfNull(output);
		if (document.AccessibilityTitle is not null || document.AccessibilityDescription is not null)
		{
			throw new ArgumentException("mermaid.js reads no accessibility title or description in an event modeling diagram.", nameof(document));
		}

		var body = new StringBuilder();
		body.Append("eventmodeling\n");
		foreach (var above in document.EntityAnnotations ?? [])
		{
			if (above.Index >= document.Entities.Count)
			{
				throw new ArgumentException($"The annotations of the entity {above.Index} have no statement: the diagram has {document.Entities.Count}.", nameof(document));
			}
		}

		for (var i = 0; i < document.Entities.Count; i++)
		{
			var entity = document.Entities[i];
			ArgumentNullException.ThrowIfNull(entity, nameof(document));
			foreach (var above in document.EntityAnnotations ?? [])
			{
				if (above.Index == i)
				{
					WriteAnnotations(body, above.Annotations);
				}
			}

			body.Append(Indent).Append("entity ").Append(entity).Append('\n');
		}

		foreach (var frame in document.Frames)
		{
			WriteFrame(body, frame);
		}

		foreach (var data in document.Data)
		{
			ArgumentNullException.ThrowIfNull(data, nameof(document));
			WriteAnnotations(body, data.Annotations);
			body.Append(Indent).Append("data ").Append(data.Name);
			WriteBlock(body, data.DataType, data.Block);
		}

		foreach (var note in document.Notes)
		{
			ArgumentNullException.ThrowIfNull(note, nameof(document));
			WriteAnnotations(body, note.Annotations);
			body.Append(Indent).Append("note ").Append(note.Frame);
			WriteBlock(body, note.DataType, note.Block);
		}

		foreach (var gwt in document.Gwts)
		{
			ArgumentNullException.ThrowIfNull(gwt, nameof(document));
			WriteAnnotations(body, gwt.Annotations);
			body.Append(Indent).Append("gwt ").Append(gwt.Frame).Append('\n');
			WriteGwtStatements(body, "given", gwt.Given);
			if (gwt.When.Count > 0)
			{
				WriteGwtStatements(body, "when", gwt.When);
			}

			WriteGwtStatements(body, "then", gwt.Then);
		}

		var written = body.ToString();
		var diagnostics = new List<MermaidDiagnostic>();
		var read = EventModelingParser.Parse(written, new DiagramParseContext("eventmodeling", 0, ResourceLimits.Unlimited, diagnostics));
		if (read is null || !Same(document, read))
		{
			var error = diagnostics.FindIndex(static diagnostic => diagnostic.Severity == DiagnosticSeverity.Error);
			var reason = error < 0 ? "" : $" {diagnostics[error].Message}";
			throw new ArgumentException($"The text {written} cannot be written so that it reads back as itself.{reason}", nameof(document));
		}

		output.Append(written);
	}

	private static void WriteAnnotations(StringBuilder body, IReadOnlyList<MermaidAnnotation> annotations) =>
		AnnotationWriter.WriteAbove(body, annotations, EventModelingParser.Words, Indent);

	private static void WriteFrame(StringBuilder body, EventModelingFrame frame)
	{
		ArgumentNullException.ThrowIfNull(frame);
		WriteAnnotations(body, frame.Annotations);
		body.Append(Indent)
			.Append(frame.Kind == EventModelingFrameKind.ResetFrame ? "rf " : "tf ")
			.Append(frame.Name)
			.Append(' ')
			.Append(EventModelingLexer.EntityTypeName(frame.EntityType))
			.Append(' ')
			.Append(frame.EntityIdentifier);
		foreach (var source in frame.SourceFrames)
		{
			ArgumentNullException.ThrowIfNull(source, nameof(frame));
			body.Append(" ->> ").Append(source);
		}

		if (frame.DataReference is { } reference)
		{
			body.Append(" [[").Append(reference).Append("]]");
		}

		if (frame.DataType is { } type)
		{
			body.Append(" `").Append(EventModelingLexer.DataTypeName(type)).Append('`');
		}

		if (frame.DataInline is { } inline)
		{
			body.Append(' ').Append(inline);
		}

		body.Append('\n');
	}

	private static void WriteBlock(StringBuilder body, EventModelingDataType? type, string block)
	{
		ArgumentNullException.ThrowIfNull(block);
		if (type is { } dataType)
		{
			body.Append(" `").Append(EventModelingLexer.DataTypeName(dataType)).Append('`');
		}

		body.Append(' ').Append(block).Append('\n');
	}

	private static void WriteGwtStatements(StringBuilder body, string keyword, List<EventModelingGwtStatement> statements)
	{
		body.Append(Indent).Append(Indent).Append(keyword).Append('\n');
		foreach (var statement in statements)
		{
			ArgumentNullException.ThrowIfNull(statement, nameof(statements));
			body.Append(Indent).Append(Indent).Append(Indent).Append(EventModelingLexer.EntityTypeName(statement.EntityType)).Append(' ').Append(statement.Entity).Append('\n');
		}
	}

	private static bool Same(EventModelingDocument written, EventModelingDocument read) =>
		Same(written.Entities, read.Entities, string.Equals)
		&& Same(written.Frames, read.Frames, Same)
		&& Same(written.Data, read.Data, (a, b) => a.Name == b.Name && SameDataType(a.DataType, b.DataType) && a.Block == b.Block)
		&& Same(written.Notes, read.Notes, (a, b) => a.Frame == b.Frame && SameDataType(a.DataType, b.DataType) && a.Block == b.Block)
		&& Same(written.Gwts, read.Gwts, (a, b) => a.Frame == b.Frame && Same(a.Given, b.Given, Same) && Same(a.When, b.When, Same) && Same(a.Then, b.Then, Same));

	private static bool Same(EventModelingFrame a, EventModelingFrame b) =>
		a.Kind == b.Kind
		&& a.Name == b.Name
		&& a.EntityType == b.EntityType
		&& a.EntityIdentifier == b.EntityIdentifier
		&& Same(a.SourceFrames, b.SourceFrames, string.Equals)
		&& a.DataReference == b.DataReference
		&& SameDataType(a.DataType, b.DataType)
		&& a.DataInline == b.DataInline;

	private static bool SameDataType(EventModelingDataType? a, EventModelingDataType? b) =>
		a.HasValue ? b.HasValue && a.Value == b.Value : !b.HasValue;

	private static bool Same(EventModelingGwtStatement a, EventModelingGwtStatement b) => a.EntityType == b.EntityType && a.Entity == b.Entity;

	private static bool Same<T>(List<T> a, List<T> b, Func<T, T, bool> same)
	{
		if (a.Count != b.Count)
		{
			return false;
		}

		for (var i = 0; i < a.Count; i++)
		{
			if (!same(a[i], b[i]))
			{
				return false;
			}
		}

		return true;
	}
}
