using System.Globalization;
using SplashTheMusical.Animations;
using SplashTheMusical.Rendering.Shapes;

namespace SplashTheMusical.Diagrams.Packet;

/// <summary>
/// What an animation names on a packet diagram: each field, a block statement, by its label or <c>field:&lt;n&gt;</c> in
/// source order. A field that runs onto the next row is drawn in a piece on each row, all of one element. The highlight
/// <c>biggest</c> picks the widest fields, and <c>lowest</c> the narrowest.
/// </summary>
internal static class PacketAnimation
{
	public const string FieldPrefix = "field:";

	private const string Hint = "write a field's label, field:<n>, a range such as field:1..field:3, nodes, or the highlight biggest or lowest";

	public static string FieldId(int index) => FieldPrefix + (index + 1).ToString(CultureInfo.InvariantCulture);

	/// <summary>The first and last bit of each field, in source order, as <see cref="PacketData"/> reads them.</summary>
	public static List<(double Start, double End)> Fields(PacketDocument document)
	{
		var fields = new List<(double Start, double End)>(document.Blocks.Count);
		var lastBit = -1.0;
		foreach (var block in document.Blocks)
		{
			var start = block.Start ?? lastBit + 1;
			var end = block.End ?? start + (block.Bits ?? 1) - 1;
			fields.Add((start, end));
			lastBit = end;
		}

		return fields;
	}

	/// <summary>The index of the field a piece starting at <paramref name="start"/> belongs to, or -1.</summary>
	public static int FieldOf(IReadOnlyList<(double Start, double End)> fields, double start)
	{
		for (var i = 0; i < fields.Count; i++)
		{
			if (fields[i].Start <= start && start <= fields[i].End)
			{
				return i;
			}
		}

		return -1;
	}

	/// <summary>The fields in source order, with the widest and the narrowest.</summary>
	public static AnimationScope Scope(PacketDocument document)
	{
		var fields = Fields(document);
		var elements = new List<(string, ScopeElement)>(fields.Count);
		for (var i = 0; i < fields.Count; i++)
		{
			elements.Add((FieldPrefix, new ScopeElement(new AnimationElement(FieldId(i), AnimationElementKind.Node), null, document.Blocks[i].Label.Trim(), null, null, [])));
		}

		IReadOnlyList<ScopeElement> Wide(double? bits)
		{
			var wide = new List<ScopeElement>();
			for (var i = 0; i < elements.Count; i++)
			{
				if (bits.HasValue && fields[i].End - fields[i].Start + 1 == bits.Value)
				{
					wide.Add(elements[i].Item2);
				}
			}

			return wide;
		}

		double? narrowest = null;
		double? widest = null;
		foreach (var (start, end) in fields)
		{
			var width = end - start + 1;
			if (double.IsFinite(width))
			{
				narrowest = narrowest is { } low && low <= width ? low : width;
				widest = widest is { } high && high >= width ? high : width;
			}
		}

		return AnimationScope.Numbered(
			"packet diagram",
			"field",
			Hint,
			elements,
			lowest: Wide(narrowest),
			biggest: Wide(widest));
	}

	/// <summary>Each field a position, in source order.</summary>
	public static AnimationOrder Order(AnimationScope scope)
	{
		var positions = new IReadOnlyList<ScopeElement>[scope.Elements.Count];
		for (var i = 0; i < positions.Length; i++)
		{
			positions[i] = [scope.Elements[i]];
		}

		return new(positions, []);
	}

	/// <summary>Where a field is drawn: the box of all its pieces, anchored at its first piece.</summary>
	public static AttentionPlace? Place(PacketLayout layout, AnimationElement element)
	{
		ShapeBounds? box = null;
		ShapeBounds? anchor = null;
		foreach (var (id, block) in Pieces(layout))
		{
			if (id == element.Id)
			{
				var piece = Box(block);
				anchor ??= piece;
				box = box is { } before ? before.Union(piece) : piece;
			}
		}

		return box is { } all ? new AttentionPlace(all, anchor!.Value) : null;
	}

	/// <summary>The box of a piece's rect.</summary>
	public static ShapeBounds Box(PacketBlockDrawing block) => new(block.X, block.Y, block.X + block.Width, block.Y + block.Height);

	/// <summary>Each piece the layout draws with the id of its field, or <c>null</c> for a piece of no field.</summary>
	public static List<(string? Id, PacketBlockDrawing Block)> Pieces(PacketLayout layout)
	{
		var pieces = new List<(string? Id, PacketBlockDrawing Block)>();
		var fields = layout.Fields;
		foreach (var word in layout.Words)
		{
			foreach (var block in word)
			{
				var index = FieldOf(fields, block.Start);
				pieces.Add((index < 0 ? null : FieldId(index), block));
			}
		}

		return pieces;
	}
}
