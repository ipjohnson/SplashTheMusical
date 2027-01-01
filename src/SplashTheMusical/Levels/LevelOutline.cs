namespace SplashTheMusical.Levels;

/// <summary>What a click on a row of a <see cref="LevelOutline"/> does.</summary>
internal enum LevelOutlineMark
{
	/// <summary>Nothing: the row is a leaf, or it refers to the top, which the frame shows already.</summary>
	None,

	/// <summary><c>+</c>: opens the row's level in place.</summary>
	Open,

	/// <summary><c>–</c>: closes the row, whose level is open in place.</summary>
	Close,

	/// <summary><c>›</c>: makes the row's level the top. On a <c>…</c> row, the level whose rows it counts.</summary>
	Drill,

	/// <summary>
	/// <c>↑</c>: makes the top the level the row refers to, which is on the row's own way down from the root.
	/// <see cref="LevelTrail.DepthOf"/> of <see cref="LevelOutlineRow.Parent"/> gives its depth there.
	/// </summary>
	Up,
}

/// <summary>A row that a <see cref="LevelOutline"/> shows: a row of a level, or the <c>…</c> row that ends a cut one.</summary>
internal sealed class LevelOutlineRow
{
	public LevelOutlineRow(LevelTrail parent, LevelRow? row, int indent, LevelOutlineMark mark, int rest)
	{
		Parent = parent;
		Row = row;
		Indent = indent;
		Mark = mark;
		Rest = rest;
	}

	/// <summary>The trail from the root to the level the row is of.</summary>
	public LevelTrail Parent { get; }

	/// <summary>The row of the level, or <c>null</c> for a <c>…</c> row.</summary>
	public LevelRow? Row { get; }

	/// <summary>The number of rows opened in place above the row, from 0 for a row of the top.</summary>
	public int Indent { get; }

	public LevelOutlineMark Mark { get; }

	/// <summary>The number of rows a <c>…</c> row stands for, or 0 for a row of a level.</summary>
	public int Rest { get; }

	/// <summary>
	/// The row's trail, as a focus and a list of open rows write it. A <c>…</c> row has the trail of the level it cuts.
	/// </summary>
	public string Trail => Row is null ? Parent.Focus() : Parent.FocusThrough(Row);
}

/// <summary>
/// The outline of a <see cref="LevelTree"/>: a page of the top's rows, and under each open row the rows of its level,
/// indented. It shows no more rows than the frame's limit, and a level that does not fit ends in a <c>…</c> row that
/// counts the rest. The rule is the seven points of ipjohnson/SplashTheMusical#1177.
/// </summary>
/// <remarks>
/// Only a level whose rows are shown is built, apart from one case. When one row is left, a row opens only when its level
/// has one row, and a row whose <see cref="LevelRow.LevelRows"/> does not give the number has its level built to count.
/// </remarks>
internal sealed class LevelOutline
{
	/// <summary>The indent of a row that never opens in place.</summary>
	public const int MaxIndent = 3;

	private LevelOutline(LevelTrail top, LevelPage page, IReadOnlyList<string> openRows, IReadOnlyList<LevelOutlineRow> rows)
	{
		Top = top;
		Page = page;
		OpenRows = openRows;
		Rows = rows;
	}

	public LevelTrail Top { get; }

	/// <summary>The page of the top's rows.</summary>
	public LevelPage Page { get; }

	/// <summary>
	/// The list of open rows the outline was made with, where a trail that names a row shown is that row's
	/// <see cref="LevelOutlineRow.Trail"/>, however the list wrote it. For an outline made without one, the rows it
	/// opened. Either gives the same outline as a list.
	/// </summary>
	public IReadOnlyList<string> OpenRows { get; }

	/// <summary>The rows shown, from the top down, at most the limit.</summary>
	public IReadOnlyList<LevelOutlineRow> Rows { get; }

	/// <summary>The outline of the level <paramref name="top"/> shows.</summary>
	/// <param name="top">The trail of the top.</param>
	/// <param name="page">The page of the top's rows, held to its pages as <see cref="LevelPage.Of"/> does.</param>
	/// <param name="openRows">
	/// The trails of the open rows from the root, each written as a focus. A row takes its rows in the list's order, and a
	/// row under a closed one takes its turn once that one has opened. A trail that names no row shown, or a row that
	/// cannot open or gets no rows, changes nothing. <c>null</c> opens every row that can open, in the order of the
	/// document: the rows of the top first, then each indent below.
	/// </param>
	/// <param name="limit">The most rows shown.</param>
	/// <param name="checkpoint">Checked at each trail of <paramref name="openRows"/>.</param>
	/// <exception cref="ArgumentOutOfRangeException"><paramref name="limit"/> is less than 1.</exception>
	public static LevelOutline Of(LevelTrail top, int page, IReadOnlyList<string>? openRows, int limit, Checkpoint checkpoint = default)
	{
		var shown = LevelPage.Of(top.Level.Rows.Count, limit, page);
		var builder = new Builder(top, shown, limit - shown.Count);
		var opened = openRows is null ? builder.OpenAll() : builder.Open(openRows, checkpoint);
		return new LevelOutline(top, shown, opened, builder.Rows());
	}

	/// <summary>A level whose rows are shown: the rows from <paramref name="first"/> on, <paramref name="count"/> of them.</summary>
	private sealed class Branch(LevelTrail trail, int indent, int first, int count)
	{
		public LevelTrail Trail { get; } = trail;

		public int Indent { get; } = indent;

		public int Count { get; } = count;

		/// <summary>The level open in place under each row shown, or <c>null</c> under a closed row.</summary>
		public Branch?[] Opened { get; } = new Branch?[count];

		public LevelRow RowAt(int index) => Trail.Level.Rows[first + index];

		/// <summary>The index of <paramref name="row"/> in the rows shown, or -1.</summary>
		public int IndexOf(LevelRow row)
		{
			for (var i = 0; i < Count; i++)
			{
				if (ReferenceEquals(RowAt(i), row))
				{
					return i;
				}
			}
			return -1;
		}
	}

	/// <summary>
	/// A trail of the list, read as far as the open rows lead: to the row at <see cref="Index"/> of <see cref="At"/>, or to
	/// the level <see cref="At"/>, when <see cref="Index"/> is -1.
	/// </summary>
	private sealed class Waiting(int place, LevelFocusReader reader, Branch at)
	{
		/// <summary>The index of the trail in the list.</summary>
		public int Place { get; } = place;

		public LevelFocusReader Reader { get; } = reader;

		public Branch At { get; set; } = at;

		public int Index { get; set; } = -1;

		/// <summary>Whether the trail has had its turn, or names no row shown.</summary>
		public bool Done { get; set; }
	}

	private sealed class Builder
	{
		private readonly Branch _top;
		private int _left;

		public Builder(LevelTrail top, LevelPage page, int left)
		{
			_top = new Branch(top, 0, page.First, page.Count);
			_left = left;
		}

		/// <summary>Opens every row that can open, and gives their trails in the order they opened.</summary>
		public List<string> OpenAll()
		{
			var opened = new List<string>();
			var branches = new List<Branch> { _top };
			for (var b = 0; b < branches.Count && _left > 0; b++)
			{
				var branch = branches[b];
				for (var i = 0; i < branch.Count && _left > 0; i++)
				{
					if (TryOpen(branch, i))
					{
						branches.Add(branch.Opened[i]!);
						opened.Add(branch.Trail.FocusThrough(branch.RowAt(i)));
					}
				}
			}
			return opened;
		}

		/// <summary>
		/// Opens the rows of <paramref name="openRows"/>. After each, it starts again at the first, because a row earlier in
		/// the list may be under the row that opened. It gives the list, with each trail that names a row shown as that row
		/// writes it, so a caller finds an open row in it by its trail.
		/// </summary>
		public IReadOnlyList<string> Open(IReadOnlyList<string> openRows, Checkpoint checkpoint)
		{
			var written = new string[openRows.Count];
			var waiting = new List<Waiting>();
			for (var i = 0; i < openRows.Count; i++)
			{
				checkpoint.Check();
				written[i] = openRows[i];
				var reader = new LevelFocusReader(openRows[i]);
				if (Passes(reader, _top.Trail))
				{
					waiting.Add(new Waiting(i, reader, _top));
				}
			}

			var at = 0;
			while (at < waiting.Count && _left > 0)
			{
				checkpoint.Check();
				at = !waiting[at].Done && Advance(waiting[at]) ? 0 : at + 1;
			}

			for (var i = 0; i < waiting.Count; i++)
			{
				if (Reaches(waiting[i]))
				{
					var branch = waiting[i].At;
					written[waiting[i].Place] = branch.Trail.FocusThrough(branch.RowAt(waiting[i].Index));
				}
			}

			return written;
		}

		public List<LevelOutlineRow> Rows()
		{
			var rows = new List<LevelOutlineRow>();
			Add(rows, _top);
			return rows;
		}

		/// <summary>Whether the trail of <paramref name="reader"/> leads through the rows of <paramref name="trail"/>, which it reads.</summary>
		private static bool Passes(LevelFocusReader reader, LevelTrail trail)
		{
			for (var d = 0; d < trail.Depth; d++)
			{
				if (!ReferenceEquals(reader.Next(trail.LevelAt(d)), trail.RowAt(d)))
				{
					return false;
				}
			}
			return true;
		}

		/// <summary>Reads the trail on through the open rows, and opens the row it names. Whether the row opened.</summary>
		private bool Advance(Waiting waiting)
		{
			if (!Reaches(waiting))
			{
				return false;
			}

			waiting.Done = true;
			return waiting.At.Opened[waiting.Index] is null && TryOpen(waiting.At, waiting.Index);
		}

		/// <summary>Reads the trail on through the open rows. Whether it ends at a row shown, the one it names.</summary>
		private static bool Reaches(Waiting waiting)
		{
			while (true)
			{
				if (waiting.Index < 0)
				{
					if (waiting.Done)
					{
						return false;
					}

					waiting.Index = waiting.Reader.Next(waiting.At.Trail.Level) is { } row ? waiting.At.IndexOf(row) : -1;
					if (waiting.Index < 0)
					{
						waiting.Done = true;
						return false;
					}
				}

				if (waiting.Reader.AtEnd)
				{
					return true;
				}

				if (waiting.At.Opened[waiting.Index] is not { } below)
				{
					return false;
				}

				waiting.At = below;
				waiting.Index = -1;
			}
		}

		private bool TryOpen(Branch branch, int index)
		{
			var row = branch.RowAt(index);
			if (!CanOpen(branch, row) || branch.Trail.Drill(row) is not { } trail)
			{
				return false;
			}

			var total = trail.Level.Rows.Count;
			var fits = total <= _left;
			branch.Opened[index] = new Branch(trail, branch.Indent + 1, 0, fits ? total : _left - 1);
			_left -= fits ? total : _left;
			return true;
		}

		/// <summary>Whether <paramref name="row"/>, a closed row of <paramref name="branch"/>, opens in place with the rows that are left.</summary>
		private bool CanOpen(Branch branch, LevelRow row)
		{
			var tree = branch.Trail.Tree;
			return _left > 0
				&& branch.Indent < MaxIndent
				&& tree.Opens(row)
				&& branch.Trail.DepthOf(row) < 0
				&& branch.Trail.Names(row)
				&& (_left > 1 || (row.LevelRows ?? tree.Open(row)!.Rows.Count) == 1);
		}

		private LevelOutlineMark MarkOf(Branch branch, LevelRow row)
		{
			if (!branch.Trail.Tree.Opens(row))
			{
				return LevelOutlineMark.None;
			}

			var back = branch.Trail.DepthOf(row);
			if (back >= 0)
			{
				return back == _top.Trail.Depth ? LevelOutlineMark.None : LevelOutlineMark.Up;
			}

			return CanOpen(branch, row) ? LevelOutlineMark.Open : LevelOutlineMark.Drill;
		}

		private void Add(List<LevelOutlineRow> rows, Branch branch)
		{
			for (var i = 0; i < branch.Count; i++)
			{
				var row = branch.RowAt(i);
				var opened = branch.Opened[i];
				rows.Add(new LevelOutlineRow(branch.Trail, row, branch.Indent, opened is null ? MarkOf(branch, row) : LevelOutlineMark.Close, 0));
				if (opened is not null)
				{
					Add(rows, opened);
				}
			}

			// The pager shows the rest of the top's rows.
			var rest = branch.Trail.Level.Rows.Count - branch.Count;
			if (branch.Indent > 0 && rest > 0)
			{
				rows.Add(new LevelOutlineRow(branch.Trail, null, branch.Indent, LevelOutlineMark.Drill, rest));
			}
		}
	}
}
