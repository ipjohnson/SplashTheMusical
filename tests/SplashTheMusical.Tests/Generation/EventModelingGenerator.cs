using CsCheck;
using SplashTheMusical.Diagrams.EventModeling;

namespace SplashTheMusical.Tests.Generation;

/// <summary>
/// Random event modeling diagrams: entities, time and reset frames of every entity type, with qualified names, sources
/// that name earlier, later and missing frames, data references, data types and inline data in each of its three
/// delimiters, data statements, notes, and given-when-then blocks with and without <c>when</c>. Frame names are one to
/// three digits, some with a leading zero, and no two frames share one, because the db refuses that. Names are words
/// of letters, digits and <c>_</c> that are no keyword. Inline data and block lines are <see cref="GenText.Line"/>,
/// which has no brace or <c>%</c>, so no line of a block closes it early and no directive is taken out. A block has at
/// least one line, because the terminal's optional group is greedy: a block with none, <c>{\n}</c>, reads on to the
/// close of the next block. A document whose data text mermaid.js's measuring refuses, as
/// <see cref="EventModelingText"/> says, is left out.
/// </summary>
public static class EventModelingGenerator
{
	private const string Missing = "999";

	private static readonly Gen<string> Word =
		Gen.Select(
			Gen.OneOf("a", "B", "_", "x", "Cart", "Item", "z9"),
			Gen.OneOf("", "a", "Z", "0", "_", "Added", "1x").Array[0, 3],
			(head, tail) => head + string.Concat(tail))
		.Where(w => EventModelingLexer.KeywordKind(w) is null && w != "eventmodeling");

	private static readonly Gen<string> QualifiedName = Gen.Frequency(
		(4, Word),
		(3, Gen.Select(Word, Word, (a, b) => a + "." + b)),
		(1, Gen.Select(Word, Word, Word, (a, b, c) => a + "." + b + "." + c)));

	private static readonly Gen<EventModelingEntityType> EntityType = Gen.Enum<EventModelingEntityType>();

	private static readonly Gen<EventModelingDataType?> DataType = Gen.Frequency(
		(2, Gen.Enum<EventModelingDataType>().Select(t => (EventModelingDataType?)t)),
		(1, Gen.Const((EventModelingDataType?)null)));

	private static readonly Gen<string> Text = Gen.Frequency((6, GenText.Line), (1, Gen.Const("")));

	private static readonly Gen<string> Inline = Gen.Select(
		Gen.OneOf(("{ ", " }"), ("{", "}"), ("\"", "\""), ("'", "'")),
		Text,
		(delimiters, text) => delimiters.Item1 + text + delimiters.Item2);

	private static readonly Gen<string> Block = Gen.Select(
		Gen.OneOf("", "  ", "\t"),
		Gen.Select(Gen.OneOf("", "  "), Text, (indent, text) => text.Length == 0 ? "" : indent + text).List[1, 4],
		(space, lines) => "{" + space + "\n" + string.Concat(lines.Select(l => l + "\n")) + "}");

	private static readonly Gen<EventModelingGwtStatement> GwtStatement =
		Gen.Select(EntityType, Word, (type, entity) => new EventModelingGwtStatement { EntityType = type, Entity = entity });

	public static Gen<EventModelingDocument> Document { get; } =
		Gen.Select(Gen.Int[0, 8], Gen.Int[0, 900], Word.List[0, 3])
			.SelectMany(t => Body(Names(t.Item1, t.Item2), t.Item3)).WithNestedNotes();

	/// <summary><paramref name="count"/> distinct frame names from <paramref name="start"/>, each with a leading zero or without.</summary>
	private static Gen<string[]> Names(int count, int start) =>
		Gen.Bool.Array[count].Select(padded => padded.Select((pad, i) => (start + i).ToString(pad ? "D2" : "D", System.Globalization.CultureInfo.InvariantCulture)).ToArray());

	private static Gen<EventModelingDocument> Body(Gen<string[]> names, List<string> dataNames) =>
		names.SelectMany(frameNames =>
		{
			var frameName = frameNames.Length == 0 ? Gen.Const(Missing) : Gen.Frequency((6, Gen.OneOf(frameNames)), (1, Gen.Const(Missing)));
			var dataReference = dataNames.Count == 0 ? Word : Gen.Frequency((3, Gen.OneOf([.. dataNames])), (1, Word));
			var frames = Gen.Select(
				Gen.Enum<EventModelingFrameKind>(),
				EntityType,
				QualifiedName,
				frameName.List[0, 3],
				dataReference.OrNull(),
				Gen.Frequency(
					(2, Gen.Select(DataType, Inline, (type, inline) => ((EventModelingDataType? Type, string Inline)?)(type, inline))),
					(1, Gen.Const(((EventModelingDataType? Type, string Inline)?)null))),
				(kind, type, identifier, sources, reference, data) => (kind, type, identifier, sources, reference, data))
				.Array[frameNames.Length]
				.Select(parts => parts.Select((p, i) => new EventModelingFrame
				{
					Kind = p.kind,
					Name = frameNames[i],
					EntityType = p.type,
					EntityIdentifier = p.identifier,
					SourceFrames = p.sources,
					DataReference = p.reference,
					DataType = p.data?.Type,
					DataInline = p.data?.Inline,
				}).ToList());
			var data = Gen.Select(DataType, Block, (type, block) => (type, block)).Array[dataNames.Count]
				.Select(parts => parts.Select((p, i) => new EventModelingData { Name = dataNames[i], DataType = p.type, Block = p.block }).ToList());
			var notes = Gen.Select(frameName, DataType, Block, (frame, type, block) => new EventModelingNote { Frame = frame, DataType = type, Block = block }).List[0, 2];
			var gwts = Gen.Select(
				frameName,
				GwtStatement.List[1, 3],
				GwtStatement.List[0, 2],
				GwtStatement.List[1, 3],
				(frame, given, when, then) => new EventModelingGwt { Frame = frame, Given = given, When = when, Then = then }).List[0, 2];
			return Gen.Select(QualifiedName.List[0, 2], frames, data, notes, gwts, (entities, f, d, n, g) => new EventModelingDocument
			{
				Entities = entities,
				Frames = f,
				Data = d,
				Notes = n,
				Gwts = g,
			})
			.Where(document => !EventModelingText.Refuses(document));
		});
}
