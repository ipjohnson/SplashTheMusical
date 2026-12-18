namespace SplashTheMusical.Rendering;

/// <summary>
/// A buffer of UTF-8 over one array that it keeps from one use to the next, so that a <see cref="RenderScratch"/> of a
/// <see cref="MermaidBufferPool"/> writes each render's output without allocating once the array is large enough. It
/// grows by doubling, and from empty to <see cref="MinimumGrowth"/> bytes. <see cref="Reset"/> starts the next use. With
/// a <see cref="Sink"/>, it gives the sink what it holds instead of growing.
/// </summary>
/// <remarks>
/// It is the one writer of <see cref="SvgWriter"/> and has no interface, because InauguralSwim lowers a span that a
/// class's own method returns from its array field and refuses <see cref="System.Buffers.IBufferWriter{T}"/>.
/// </remarks>
internal sealed class PooledBufferWriter
{
	/// <summary>The size of a new buffer's array.</summary>
	public const int InitialCapacity = 4096;

	/// <summary>The least an empty buffer grows to, as <see cref="System.Buffers.ArrayBufferWriter{T}"/> does.</summary>
	public const int MinimumGrowth = 256;

	private byte[] _buffer;
	private int _written;

	/// <param name="initialCapacity">The length of the first array, or 0 for none until the first write.</param>
	public PooledBufferWriter(int initialCapacity = InitialCapacity) => _buffer = initialCapacity > 0 ? new byte[initialCapacity] : [];

	/// <summary>
	/// Where the buffer's bytes go when it is full, or <c>null</c> for a buffer that grows. With a sink,
	/// <see cref="WrittenSpan"/> holds only what the buffer wrote since it last gave the sink its bytes.
	/// </summary>
	public BufferSink? Sink { get; set; }

	public ReadOnlySpan<byte> WrittenSpan => _buffer.AsSpan(0, _written);

	public int WrittenCount => _written;

	/// <summary>The length of the array, which is what the buffer keeps between uses.</summary>
	public int Capacity => _buffer.Length;

	public void Advance(int count)
	{
		if (count < 0 || count > _buffer.Length - _written)
		{
			throw new ArgumentOutOfRangeException(nameof(count), "The count is negative or past the end of the span.");
		}

		_written += count;
	}

	/// <summary>The free part of the array, at least <paramref name="sizeHint"/> bytes and at least one.</summary>
	public Span<byte> GetSpan(int sizeHint = 0)
	{
		Grow(sizeHint);
		return _buffer.AsSpan(_written);
	}

	/// <summary>
	/// Writes <paramref name="value"/> as <c>BuffersExtensions.Write</c> writes to an <c>IBufferWriter</c>: what fits in
	/// the free part, then the rest in a part of at least one byte at a time, so the array grows the same way.
	/// </summary>
	public void Write(ReadOnlySpan<byte> value)
	{
		Grow(0);
		if (value.Length <= _buffer.Length - _written)
		{
			value.CopyTo(_buffer.AsSpan(_written));
			_written += value.Length;
			return;
		}

		while (true)
		{
			var size = Math.Min(_buffer.Length - _written, value.Length);
			value[..size].CopyTo(_buffer.AsSpan(_written));
			_written += size;
			value = value[size..];
			if (value.IsEmpty)
			{
				return;
			}

			Grow(0);
		}
	}

	/// <summary>Gives the <see cref="Sink"/> what the buffer holds and empties it.</summary>
	public void Flush()
	{
		if (Sink is not null && _written > 0)
		{
			Sink.Write(_buffer, _written);
			_written = 0;
		}
	}

	/// <summary>Empties the buffer for the next use and keeps the array.</summary>
	public void Reset() => _written = 0;

	/// <summary>Empties the buffer and goes back to an array of <see cref="InitialCapacity"/>.</summary>
	public void Trim()
	{
		_written = 0;
		if (_buffer.Length != InitialCapacity)
		{
			_buffer = new byte[InitialCapacity];
		}
	}

	private void Grow(int sizeHint)
	{
		var needed = Math.Max(sizeHint, 1);
		if (_buffer.Length - _written >= needed)
		{
			return;
		}

		Flush();
		if (_buffer.Length - _written >= needed)
		{
			return;
		}

		var length = Math.Max(_buffer.Length * 2, _written + needed);
		var larger = new byte[_buffer.Length == 0 ? Math.Max(length, MinimumGrowth) : length];
		_buffer.AsSpan(0, _written).CopyTo(larger);
		_buffer = larger;
	}
}

/// <summary>What takes the bytes of a <see cref="PooledBufferWriter"/> that is full, so its array keeps its size.</summary>
internal abstract class BufferSink
{
	/// <summary>Takes the first <paramref name="count"/> bytes of <paramref name="bytes"/>, which it does not keep.</summary>
	public abstract void Write(byte[] bytes, int count);
}
