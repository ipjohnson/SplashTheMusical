using SplashTheMusical.Parsing;

namespace SplashTheMusical.Diagrams.Sequence;

/// <summary>
/// The annotations of a sequence diagram, which <c>docs/enhanced-diagrams.md</c> gives: the words it takes, and the
/// checks that need more than one statement.
/// </summary>
internal static class SequenceAnnotations
{
	/// <summary>The place above an <c>else</c>, an <c>and</c> or an <c>option</c>.</summary>
	public const int Branch = AnnotationWords.FirstStatement + 3;

	private const int Participant = AnnotationWords.FirstStatement;
	private const int Message = AnnotationWords.FirstStatement + 1;
	private const int Block = AnnotationWords.FirstStatement + 2;
	private const int Note = AnnotationWords.FirstStatement + 4;
	private const int Other = AnnotationWords.FirstStatement + 5;

	public static AnnotationWords Words { get; } = BuildWords();

	private static AnnotationWords BuildWords() => new(
		"A sequence diagram",
		["a participant", "a message", "a block", "a branch of a block", "a note", "another statement"],
		[
			new AnnotationWord("about", AnnotationValue.Some, "a text", 1 << Participant),
			new AnnotationWord("phase", AnnotationValue.Some, "a text", (1 << Message) | (1 << Block)),
			new AnnotationWord("took", AnnotationValue.Duration, "a number with ms, s, min, h or d, such as 24 ms", 1 << Message),
			new AnnotationWord("wait", AnnotationValue.Some, "a text", 1 << Message),
			new AnnotationWord("fail", AnnotationValue.None, "", 1 << Message),
			new AnnotationWord("retry", AnnotationValue.None, "", 1 << Message),
			new AnnotationWord("ok", AnnotationValue.None, "", 1 << Message),
		]);

	/// <summary>The place of an annotation above the statement that starts with a token of <paramref name="kind"/>.</summary>
	/// <param name="next">The kind of the token after it, which tells a message of the participant <c>link</c> from a <c>link</c> statement.</param>
	public static int PlaceOf(SequenceTokenKind kind, SequenceTokenKind next) => kind switch
	{
		SequenceTokenKind.Participant or SequenceTokenKind.ParticipantActor or SequenceTokenKind.Create => Participant,
		SequenceTokenKind.Actor => Message,
		SequenceTokenKind.Link => next is SequenceTokenKind.Arrow or SequenceTokenKind.Central ? Message : Other,
		SequenceTokenKind.Note => Note,
		SequenceTokenKind.Loop or SequenceTokenKind.Rect or SequenceTokenKind.Opt or SequenceTokenKind.Alt or SequenceTokenKind.Par
			or SequenceTokenKind.ParOver or SequenceTokenKind.Critical or SequenceTokenKind.Break => Block,
		SequenceTokenKind.Box or SequenceTokenKind.Destroy or SequenceTokenKind.Activate or SequenceTokenKind.Deactivate
			or SequenceTokenKind.Links or SequenceTokenKind.Properties or SequenceTokenKind.Details => Other,
		_ => AnnotationWords.Setting,
	};

	/// <summary>
	/// Adds a warning for each <c>@phase</c> that stands in a block, which it would cut, and for a <c>@fail</c> and an
	/// <c>@ok</c> of one message, of which the last one counts.
	/// </summary>
	public static void Check(SequenceDocument document, DiagramParseContext context) => Check(document.Statements, null, context);

	/// <param name="around">The outermost block that holds the statements, or <c>null</c>. A phase can start above that one.</param>
	private static void Check(List<SequenceStatement> statements, SequenceBlock? around, DiagramParseContext context)
	{
		for (var i = 0; i < statements.Count; i++)
		{
			var statement = statements[i];
			if (statement.Annotations.Count > 0)
			{
				Check(statement.Annotations, around, context);
			}

			if (statement is SequenceBlock block)
			{
				Check(block.Statements, around ?? block, context);
				for (var j = 0; j < block.Sections.Count; j++)
				{
					Check(block.Sections[j].Statements, around ?? block, context);
				}
			}
		}
	}

	private static void Check(IReadOnlyList<MermaidAnnotation> annotations, SequenceBlock? around, DiagramParseContext context)
	{
		MermaidAnnotation? outcome = null;
		for (var i = 0; i < annotations.Count; i++)
		{
			var annotation = annotations[i];
			if (annotation.Ignored)
			{
				continue;
			}

			if (annotation.Word == "phase" && around is not null)
			{
				var name = SequenceWriter.Keyword(around.Kind);
				name = around.Text.Length == 0 ? name : string.Concat(name, " ", around.Text);
				AnnotationReader.RefuseWord(context, annotation, $"'@phase' would cut the block '{name}'. A phase starts above a block or after it.");
			}
			else if (annotation.Word is "fail" or "ok")
			{
				if (outcome is not null)
				{
					AnnotationReader.RefuseWord(context, outcome, $"'@{outcome.Word}' does not stand with '@{annotation.Word}' above one message, and the last one counts.");
				}

				outcome = annotation;
			}
		}
	}
}
