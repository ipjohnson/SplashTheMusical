namespace SplashTheMusical.Viewer;

/// <summary>One drawn part of an element: the element's id and the part's bounds, in the diagram's units.</summary>
public sealed record HitTarget(string Id, ViewerRect Bounds);

/// <summary>
/// Answers which element of a drawing is under a point of the diagram and which are in a box. A viewer builds one per
/// drawing from the ids and bounds of its elements, in the order the drawing draws them, so a later part is on top of
/// an earlier one. An id may have several parts, such as an edge's path and its label.
/// </summary>
public sealed class HitIndex
{
	private readonly HitTarget[] _targets;

	public HitIndex(IReadOnlyList<HitTarget> targets)
	{
		_targets = new HitTarget[targets.Count];
		for (var i = 0; i < _targets.Length; i++)
		{
			_targets[i] = targets[i];
		}
	}

	/// <summary>The parts, in drawing order.</summary>
	public IReadOnlyList<HitTarget> Targets => _targets;

	/// <summary>The id of the topmost part whose bounds hold the point of the diagram, edges included, or <c>null</c>.</summary>
	public string? At(double x, double y)
	{
		for (var i = _targets.Length - 1; i >= 0; i--)
		{
			if (_targets[i].Bounds.Contains(x, y))
			{
				return _targets[i].Id;
			}
		}

		return null;
	}

	/// <summary>
	/// The ids of the parts whose bounds share a point with the box of the diagram, each once, in the drawing order of
	/// its first such part.
	/// </summary>
	public IReadOnlyList<string> Within(ViewerRect box)
	{
		var ids = new List<string>();
		var seen = new HashSet<string>(StringComparer.Ordinal);
		foreach (var target in _targets)
		{
			if (target.Bounds.Intersects(box) && seen.Add(target.Id))
			{
				ids.Add(target.Id);
			}
		}

		return ids;
	}

	/// <summary>The least box that holds every part of the id, which a viewer fits to zoom to the element, or <c>null</c> when the id has none.</summary>
	public ViewerRect? Bounds(string id)
	{
		ViewerRect? bounds = null;
		foreach (var target in _targets)
		{
			if (string.Equals(target.Id, id, StringComparison.Ordinal))
			{
				bounds = bounds is { } known ? known.Union(target.Bounds) : target.Bounds;
			}
		}

		return bounds;
	}
}
