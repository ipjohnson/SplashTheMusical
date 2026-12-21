using System.Buffers;

namespace SplashTheMusical.Parsing;

/// <summary>
/// A list of <c>byte</c> over an array from <see cref="ArrayPool{T}.Shared"/>, for a parser's scratch space.
/// <see cref="ToList"/> copies it once into a list of its final size. Dispose it to return the array.
/// </summary>
/// <remarks>
/// A copy shares the array, so pass it by reference. It is <see cref="PooledList{T}"/> with <c>T</c> fixed, because
/// InauguralSwim writes a <c>byte[]</c> as a typed array and the <c>T[]</c> of a generic type as a plain array, and a
/// span of one is not a span of the other.
/// </remarks>
internal struct PooledBytes : IDisposable
{
	private byte[]? _items;
	private int _count;

	public PooledBytes(int capacity) => _items = capacity > 0 ? ArrayPool<byte>.Shared.Rent(capacity) : null;

	public readonly int Count => _count;

	public readonly ref byte this[int index]
	{
		get
		{
			if ((uint)index >= (uint)_count)
			{
				throw new ArgumentOutOfRangeException(nameof(index));
			}

			return ref _items![index];
		}
	}

	public readonly Span<byte> AsSpan() => _items is null ? [] : _items.AsSpan(0, _count);

	public void Add(byte item)
	{
		if (_items is null || _count == _items.Length)
		{
			Grow(_count + 1);
		}

		_items![_count++] = item;
	}

	public void AddRange(ReadOnlySpan<byte> items)
	{
		if (_items is null || _count + items.Length > _items.Length)
		{
			Grow(_count + items.Length);
		}

		items.CopyTo(_items!.AsSpan(_count));
		_count += items.Length;
	}

	/// <summary>Removes the items from <paramref name="count"/> on.</summary>
	public void Truncate(int count)
	{
		AsSpan()[count..].Clear();
		_count = count;
	}

	public readonly List<byte> ToList()
	{
		var list = new List<byte>(_count);
		list.AddRange(AsSpan());
		return list;
	}

	public void Dispose()
	{
		if (_items is not null)
		{
			ArrayPool<byte>.Shared.Return(_items);
			_items = null;
		}

		_count = 0;
	}

	private void Grow(int minimum)
	{
		var grown = ArrayPool<byte>.Shared.Rent(Math.Max(minimum, Math.Max(16, (_items?.Length ?? 0) * 2)));
		if (_items is not null)
		{
			_items.AsSpan(0, _count).CopyTo(grown);
			ArrayPool<byte>.Shared.Return(_items);
		}

		_items = grown;
	}
}
