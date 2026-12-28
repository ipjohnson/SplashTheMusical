namespace SplashTheMusical.Layout.DeathRattleDazzle;

/// <summary>
/// A route in the plane as triples of x, y and axis, where the axis is 0 for a point of a level that runs down and 1
/// for one of a level that runs across. It is the <c>route</c> of <c>CEdge</c> and of <c>Port</c> in
/// <c>compound-state.ts</c> of <c>@mermaid-js/core</c> 13.0.0, MIT.
/// </summary>
internal sealed class DreadRoute
{
	/// <summary>The triples, of which the first <see cref="Count"/> values are set.</summary>
	public double[] Values { get; set; } = [];

	/// <summary>Three times the number of points.</summary>
	public int Count { get; set; }

	public void Clear() => Count = 0;

	/// <summary>Adds a point at the end.</summary>
	public void Push(double x, double y, double axis)
	{
		Room(Count + 3);
		Values[Count] = x;
		Values[Count + 1] = y;
		Values[Count + 2] = axis;
		Count += 3;
	}

	/// <summary>Adds a point at the start.</summary>
	public void Unshift(double x, double y, double axis)
	{
		Room(Count + 3);
		for (var i = Count - 1; i >= 0; i--)
		{
			Values[i + 3] = Values[i];
		}

		Values[0] = x;
		Values[1] = y;
		Values[2] = axis;
		Count += 3;
	}

	/// <summary>Adds a point at the end unless it repeats the point the route ends at, within 0.01 both ways.</summary>
	public void Append(double x, double y, double axis)
	{
		if (Count >= 3 && Math.Abs(Values[Count - 3] - x) < 0.01 && Math.Abs(Values[Count - 2] - y) < 0.01)
		{
			return;
		}

		Push(x, y, axis);
	}

	/// <summary>Adds <paramref name="part"/>, moved by the offset, without repeating the point the route ends at.</summary>
	public void AppendRoute(DreadRoute part, double ox, double oy)
	{
		for (var i = 0; i < part.Count; i += 3)
		{
			Append(part.Values[i] + ox, part.Values[i + 1] + oy, part.Values[i + 2]);
		}
	}

	/// <summary>Makes this route a copy of <paramref name="other"/>.</summary>
	public void Set(DreadRoute other)
	{
		Room(other.Count);
		Array.Copy(other.Values, Values, other.Count);
		Count = other.Count;
	}

	private void Room(int count)
	{
		if (Values.Length >= count)
		{
			return;
		}

		var grown = new double[Math.Max(count, Math.Max(12, Values.Length * 2))];
		Array.Copy(Values, grown, Count);
		Values = grown;
	}
}
