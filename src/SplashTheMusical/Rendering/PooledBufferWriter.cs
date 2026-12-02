using System.Buffers;

namespace SplashTheMusical.Rendering;

/// <summary>
/// An <see cref="IBufferWriter{T}"/> over one array that it keeps from one use to the next, so that a
/// <see cref="RenderScratch"/> of a <see cref="MermaidBufferPool"/> writes each render's output without allocating once
/// the array is large enough. It grows by doubling. <see cref="Reset"/> starts the next use.
/// </summary>
internal sealed class PooledBufferWriter : IBufferWriter<byte>
{
	/// <summary>The size of a new buffer's array.</summary>
	public const int InitialCapacity = 4096;

	private byte[] _buffer;
	private int _written;

	public PooledBufferWriter(int initialCapacity = InitialCapacity) => _buffer = new byte[initialCapacity];

	public ReadOnlySpan<byte> WrittenSpan => _buffer.AsSpan(0, _written);

	/// <summary>The length of the array, which is what the buffer keeps between uses.</summary>
	public int Capacity => _buffer.Length;

	public void Advance(int count)
	{
		ArgumentOutOfRangeException.ThrowIfNegative(count);
		ArgumentOutOfRangeException.ThrowIfGreaterThan(count, _buffer.Length - _written);
		_written += count;
	}

	public Memory<byte> GetMemory(int sizeHint = 0)
	{
		Grow(sizeHint);
		return _buffer.AsMemory(_written);
	}

	public Span<byte> GetSpan(int sizeHint = 0)
	{
		Grow(sizeHint);
		return _buffer.AsSpan(_written);
	}

	/// <summary>
	/// Writes <paramref name="value"/> as <see cref="BuffersExtensions.Write{T}(IBufferWriter{T}, ReadOnlySpan{T})"/>
	/// does, so the array grows the same way, with calls the compiler can inline.
	/// </summary>
	public void Write(ReadOnlySpan<byte> value)
	{
		var destination = GetSpan();
		if (value.Length <= destination.Length)
		{
			value.CopyTo(destination);
			_written += value.Length;
			return;
		}

		BuffersExtensions.Write(this, value);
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

		var larger = new byte[Math.Max(_buffer.Length * 2, _written + needed)];
		_buffer.AsSpan(0, _written).CopyTo(larger);
		_buffer = larger;
	}
}
