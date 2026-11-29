using System.Buffers.Binary;

namespace SplashTheMusical.Text;

/// <summary>
/// The bytes of one table of a font file, read big-endian. Every read checks its offset and throws
/// <see cref="InvalidDataException"/> past the end, so a truncated or corrupted file never reads out of bounds.
/// </summary>
internal readonly ref struct FontData(string table, ReadOnlySpan<byte> data)
{
	private readonly ReadOnlySpan<byte> _data = data;

	/// <summary>The tag of the table, for the exception's message.</summary>
	public string Table { get; } = table;

	public int Length => _data.Length;

	public ReadOnlySpan<byte> Span => _data;

	public int U16(long offset) => BinaryPrimitives.ReadUInt16BigEndian(_data[Check(offset, 2)..]);

	public int S16(long offset) => BinaryPrimitives.ReadInt16BigEndian(_data[Check(offset, 2)..]);

	public uint U32(long offset) => BinaryPrimitives.ReadUInt32BigEndian(_data[Check(offset, 4)..]);

	/// <summary>The bytes from <paramref name="offset"/> to the end of the table.</summary>
	public FontData From(long offset)
	{
		if (offset < 0 || offset > _data.Length)
		{
			throw Truncated(offset);
		}

		return new FontData(Table, _data[(int)offset..]);
	}

	/// <summary>Throws unless <paramref name="count"/> records of <paramref name="size"/> bytes fit from <paramref name="offset"/>.</summary>
	public void Require(long offset, long count, long size)
	{
		if (offset < 0 || count < 0 || offset + (count * size) > _data.Length)
		{
			throw Truncated(offset + (count * size));
		}
	}

	public InvalidDataException Invalid(string problem) => new($"The font's {Table} table {problem}.");

	private int Check(long offset, int size)
	{
		if (offset < 0 || offset > _data.Length - size)
		{
			throw Truncated(offset + size);
		}

		return (int)offset;
	}

	private InvalidDataException Truncated(long offset) =>
		new($"The font's {Table} table is {_data.Length} bytes long, and a value it names ends at byte {offset}.");
}
