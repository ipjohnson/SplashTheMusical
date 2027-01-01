using System.Text;
using SplashTheMusical.Looks;
using SplashTheMusical.Rendering;
using SplashTheMusical.Text;

namespace SplashTheMusical.Diagrams.Er;

/// <summary>
/// The texts that the annotations give: what stands in a card's head, beside a column and under the rows, and the notes
/// that are numbered marks because they have no room there.
/// </summary>
internal static partial class ErEnhancedLayoutStep
{
	/// <summary>The room at the left and the right of a mark's name in its pill.</summary>
	public const double PillPadX = 7;

	private const double PillPadY = 1;
	private const double LeastPill = 16;
	private const double HeadPad = 7;
	private const double HeadGap = 3;

	/// <summary>The gap between a table's name and what stands beside it.</summary>
	private const double NameGap = 8;

	/// <summary>The gap between a table's name and its number of rows.</summary>
	private const double CountGap = 18;

	/// <summary>The gap between two notes in a card's foot.</summary>
	private const double NoteGap = 5;

	/// <summary>The width a sentence of more than <see cref="MostSentenceLines"/> lines wraps at, in a card that is not as wide.</summary>
	private const double WideSentence = 320;

	private const int MostSentenceLines = 4;

	/// <summary>The lines of a note on a card. A longer one is a numbered mark there.</summary>
	private const int MostNoteLines = 3;

	private sealed partial class Step
	{
		/// <summary>Whether the head of a card has more than the table's name, so the names of all tables stand at the left.</summary>
		private bool _hasHeadDetails;

		/// <summary>The width of a numbered mark, with room for the highest number there may be.</summary>
		private double _numberWidth;

		private void ReadDetails()
		{
			var notes = 0;
			foreach (var entity in _db.Entities)
			{
				var table = _details.Table(entity.Name);
				notes += table.Notes.Count;
				_hasHeadDetails |= table.About is not null || table.Rows is not null || table.Marks.Count > 0;
				foreach (var column in entity.Attributes)
				{
					notes += column.Annotations.Count;
				}
			}

			foreach (var relationship in _db.Relationships)
			{
				notes += relationship.Source.Annotations.Count;
			}

			foreach (var subgraph in _db.Subgraphs)
			{
				notes += _details.Group(subgraph.Id).Count;
			}

			_numberWidth = NumberedMark.Width(Math.Max(1, notes), _family, _context.TextMeasurer);
		}

		/// <summary>What stands in the head of a card whose rows take <paramref name="inner"/> of its width.</summary>
		private ErHead Head(string label, ErTableDetails details, List<string> numbered, double inner)
		{
			if (!_hasHeadDetails)
			{
				var name = Measure(label, Math.Max(TitleWidth, inner), TitleMost, ErTextKind.Table);
				return new ErHead(name) { IsCentred = true, Width = name.Width, Height = name.Height };
			}

			var count = details.Rows is { } rows ? Fit(rows + (rows == "1" ? " row" : " rows"), CellWidth, CellMost, ErTextKind.Count) : ErText.None;
			var aside = count.Lines.Count == 0 ? 0 : CountGap + count.Width;
			var title = Measure(label, Math.Max(TitleWidth, inner - aside), TitleMost, ErTextKind.Table);
			var width = Math.Max(TitleWidth, Math.Max(inner, title.Width + aside));
			var about = Fit(details.About, width, Math.Max(width, TitleMost), ErTextKind.About);
			if (about.Lines.Count > MostSentenceLines && width < WideSentence)
			{
				about = Fit(details.About, WideSentence, TitleMost, ErTextKind.About);
			}

			var head = new ErHead(title) { Count = count, About = about, Tags = Tags(details.Marks, numbered, width) };
			var used = Math.Max(title.Width + aside, Math.Max(about.Width, head.Tags.Width));
			var bottom = Math.Max(title.Height, count.Height);
			if (head.Tags.Items.Count > 0)
			{
				// The marks stand beside a name of one line where the card is wide enough, and else under it.
				var line = LineHeight(ErTextKind.Table);
				if (title.Lines.Count == 1 && head.Tags.Height <= line && title.Width + NameGap + head.Tags.Width + aside <= Math.Max(inner, used))
				{
					(head.TagsX, head.TagsY) = (title.Width + NameGap, (line - head.Tags.Height) / 2);
				}
				else
				{
					head.TagsY = bottom + HeadGap;
					bottom = head.TagsY + head.Tags.Height;
				}
			}

			if (about.Lines.Count > 0)
			{
				head.AboutY = bottom + HeadGap;
				bottom = head.AboutY + about.Height;
			}

			(head.Width, head.Height) = (used, bottom);
			return head;
		}

		/// <summary>The notes that fit at the foot of a card. The others are added to <paramref name="numbered"/>.</summary>
		private ErParts Foot(List<string> notes, double inner, List<string> numbered)
		{
			var foot = new ErParts();
			foreach (var note in notes)
			{
				AddNote(foot, note, Math.Max(CommentWidth, inner), NoteGap, numbered);
			}

			return foot;
		}

		/// <summary>The comment of a column, and under it its values and the notes that fit. The others are added to <paramref name="numbered"/>.</summary>
		private ErParts Beside(ErAttribute column, ErColumnDetails details, List<string> numbered)
		{
			var parts = new ErParts();
			parts.Add(ErTextKind.Comment, Measure(column.Comment ?? "", CommentWidth, CellMost, ErTextKind.Comment));
			parts.Add(ErTextKind.Values, Values(details.Values));
			foreach (var note in details.Notes)
			{
				AddNote(parts, note, CommentWidth, HeadGap, numbered);
			}

			return parts;
		}

		private void AddNote(ErParts parts, string value, double width, double gap, List<string> numbered)
		{
			var note = FrameNote.Of(value);
			var heading = Fit(note.Heading, width, Math.Max(width, CellMost), ErTextKind.NoteHeading);
			var text = Fit(note.Text, width, Math.Max(width, CellMost), ErTextKind.Note);
			if (heading.Lines.Count + text.Lines.Count > MostNoteLines)
			{
				numbered.Add(value);
				return;
			}

			parts.Add(ErTextKind.NoteHeading, heading, gap);
			parts.Add(ErTextKind.Note, text, heading.Lines.Count > 0 ? 0 : gap);
		}

		/// <summary>The values with a dot between two. A line ends after a dot, and not in a value that fits one.</summary>
		private ErText Values(List<string> values)
		{
			const char Joined = '\u00a0';
			var font = Font(ErTextKind.Values, _family);
			var text = new StringBuilder();
			foreach (var value in values)
			{
				_context.Checkpoint.Check();
				if (text.Length > 0)
				{
					text.Append(Joined).Append("· ");
				}

				text.Append(_context.TextMeasurer.Measure(value, font).Width <= CommentWidth - CharacterGap ? value.Replace(' ', Joined) : value);
			}

			var lines = Fit(text.ToString(), CommentWidth, CellMost, ErTextKind.Values).Lines;
			for (var i = 0; i < lines.Count; i++)
			{
				lines[i] = lines[i].Replace(Joined, ' ');
			}

			return new ErText(lines, WrappedText.Widest(lines, font, _context.TextMeasurer), lines.Count * LineHeight(ErTextKind.Values));
		}

		/// <summary>A pill for each mark, and then a number for each note.</summary>
		private ErTags Tags(List<string> marks, List<string> notes, double width)
		{
			var tags = new ErTags();
			foreach (var mark in marks)
			{
				_context.Checkpoint.Check();
				var name = Fit(mark, width - (2 * PillPadX), width - (2 * PillPadX), ErTextKind.Mark);
				tags.Add(new ErTag(name, null, Math.Ceiling(name.Width) + (2 * PillPadX), Math.Max(LeastPill, name.Height + (2 * PillPadY))), width);
			}

			foreach (var note in notes)
			{
				tags.Add(new ErTag(ErText.None, FrameNote.Of(note), _numberWidth, NumberedMark.Height), width);
			}

			return tags;
		}

		/// <summary>The text as it stands, in lines, of which a <c>br</c> tag starts one.</summary>
		private ErText Fit(string? text, double width, double most, ErTextKind kind)
		{
			if (string.IsNullOrWhiteSpace(text))
			{
				return ErText.None;
			}

			var parts = new List<string>();
			foreach (var part in MermaidText.SplitBreaks(text))
			{
				parts.Add(part.ToString());
			}

			return Fit(parts, width, most, kind);
		}

		/// <summary>The parts in lines, each from a line of its own. A word that is wider than <paramref name="width"/> gets up to <paramref name="most"/>.</summary>
		private ErText Fit(List<string> parts, double width, double most, ErTextKind kind)
		{
			var font = Font(kind, _family);
			var widest = 0.0;
			foreach (var part in parts)
			{
				foreach (var word in part.Split(' '))
				{
					widest = Math.Max(widest, _context.TextMeasurer.Measure(word, font).Width);
				}
			}

			var limit = Math.Clamp(Math.Ceiling(widest), width, Math.Max(width, most));
			var lines = new List<string>();
			foreach (var part in parts)
			{
				lines.AddRange(WrappedText.Lines(part, limit, font, _context.TextMeasurer, _context.Checkpoint, tags: false));
			}

			return new ErText(lines, WrappedText.Widest(lines, font, _context.TextMeasurer), lines.Count * LineHeight(kind));
		}

		/// <summary>
		/// Numbers the notes that stand under the picture, in the order of the places of what they are about: along the flow,
		/// and across it where the middles are at one place, as those of the cards in a rank are. A group comes before its tables.
		/// </summary>
		private List<FrameNote> Number()
		{
			var sideways = _db.Direction is "LR" or "RL";
			var all = new List<(double Along, double Across, int Order, ErTag Tag)>();
			void Take(ErTags tags, double x, double y, double middleX, double middleY)
			{
				var along = Math.Round(sideways ? middleX : middleY);
				foreach (var tag in tags.Items)
				{
					if (tag.Note is not null)
					{
						all.Add((along, sideways ? y : x, all.Count, tag));
					}
				}
			}

			foreach (var area in _areas)
			{
				Take(area.Tags, area.Box.X, area.Box.Y, area.Box.X, area.Box.Y);
			}

			foreach (var card in _cards)
			{
				var (x, y) = (card.X + (card.Width / 2), card.Y + (card.Height / 2));
				Take(card.Head.Tags, card.X, card.Y, x, y);
				foreach (var row in card.Rows)
				{
					Take(row.Tags, card.X, card.Y, x, y);
				}
			}

			foreach (var line in _lines)
			{
				Take(line.Tags, line.LabelBox.X, line.LabelBox.Y, line.LabelX, line.LabelY);
			}

			all.Sort(static (a, b) => a.Along != b.Along ? a.Along.CompareTo(b.Along) : a.Across != b.Across ? a.Across.CompareTo(b.Across) : a.Order.CompareTo(b.Order));
			var notes = new List<FrameNote>(all.Count);
			foreach (var (_, _, _, tag) in all)
			{
				notes.Add(tag.Note!);
				tag.Number = notes.Count;
			}

			return notes;
		}

		/// <summary>An entry for each mark of the picture that the source gives words, in the order of the picture.</summary>
		private void AddMarks(List<LegendEntry> legend)
		{
			var seen = new HashSet<string>(StringComparer.Ordinal);
			void Take(List<string> marks)
			{
				foreach (var mark in marks)
				{
					if (seen.Add(mark) && _details.MarkWords.TryGetValue(mark, out var words))
					{
						legend.Add(LegendEntry.Mark(words, mark, _tones[DiagramTone.Plain]));
					}
				}
			}

			foreach (var card in _cards)
			{
				Take(_details.Table(card.Name).Marks);
				foreach (var row in card.Rows)
				{
					Take(row.Marks);
				}
			}
		}
	}
}
