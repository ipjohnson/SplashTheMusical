using SplashTheMusical.Mockups;

namespace SplashTheMusical.Diagrams.Figure;

/// <summary>The part that a block stands in, where the lines of one differ from those of another.</summary>
internal enum FigureBlockPart
{
	/// <summary>A row, or a side of the path.</summary>
	Beside,
	Path,
	Outcomes,
	Track,

	/// <summary>A lane or the strip.</summary>
	Span,
	Map,

	/// <summary>A chain, where a line under a block is a block inside it.</summary>
	Nest,

	/// <summary><c>blocks:</c>, whose lines name blocks that stand elsewhere.</summary>
	Details,
}

internal ref partial struct FigureReader
{
	private const string AnswerForm = "answer -> outcome: text";

	/// <summary>A message names every outcome of a figure that has no more than these.</summary>
	private const int MostNamedOutcomes = 12;

	private void ReadOutcomes(int index)
	{
		var start = AfterColon(index, "outcomes", "<heading>", once: true);
		if (start < 0)
		{
			_mayHaveArrangement = true;
			return;
		}

		var line = _lines[index];
		var outcomes = new FigureOutcomes { Heading = TextIn(start, line.End) };
		_document.Outcomes = outcomes;
		var end = EndOf(index);
		if (end == index + 1)
		{
			Error(FigureProblems.NoArrangement, $"'outcomes:' has no outcome. Write each on an indented line, '{NameForm}'.", line);
		}

		for (var child = index + 1; child < end; child = EndOf(child))
		{
			if (ReadBlock(child, FigureBlockPart.Outcomes) is { } block)
			{
				outcomes.Blocks.Add(block);
			}
		}
	}

	/// <summary>Reads the line alone. Its questions wait for <see cref="ReadAnswers"/>, because the outcomes may stand under them.</summary>
	private void ReadQuestions(int index)
	{
		var start = AfterColon(index, "questions", "<heading>", once: true);
		if (start < 0)
		{
			_mayHaveArrangement = true;
			return;
		}

		var line = _lines[index];
		var questions = new FigureQuestions { Heading = TextIn(start, line.End), Line = line.Line, Column = ColumnOf(line, line.Start) };
		_questions = index;
		_document.Questions = questions;
		if (EndOf(index) == index + 1)
		{
			Error(FigureProblems.NoArrangement, $"'questions:' has no question. Write each on an indented line, and its answers on lines with more indent under it, '{AnswerForm}'.", line);
		}
	}

	/// <summary>Reads the line's place alone. What it names waits for <see cref="ReadTracedAnswer"/>.</summary>
	private void ReadTrace(int index)
	{
		var line = _lines[index];
		RefuseLinesUnder(index, "'trace'");
		if (!_once.TryAdd(FigureSyntax.Trace, line.Line))
		{
			Error(FigureProblems.DuplicateLine, $"A figure follows one case, and its 'trace' is on line {_once[FigureSyntax.Trace]}. Leave one of them out.", line, line.Start, FigureSyntax.Trace.Length);
			return;
		}

		_trace = index;
	}

	private void ReadAnswers()
	{
		if (_document.Questions is not { } questions)
		{
			return;
		}

		var end = EndOf(_questions);
		for (var child = _questions + 1; child < end; child = EndOf(child))
		{
			var line = _lines[child];
			_context.Checkpoint.Check(line.Line);
			Count(line);
			var last = EndOf(child);
			if (ReadQuestion(line, last > child + 1) is not { } question)
			{
				_hasRefusedAnswer = true;
				continue;
			}

			questions.Questions.Add(question);
			for (var row = child + 1; row < last; row = EndOf(row))
			{
				Count(_lines[row]);
				RefuseLinesUnder(row, "an answer");
				if (ReadAnswer(_lines[row], question) is { } answer)
				{
					question.Answers.Add(answer);
				}
			}
		}
	}

	/// <summary>Reads the line of a question, which is its text, or gives <c>null</c> with an error.</summary>
	private readonly FigureQuestion? ReadQuestion(FigureLine line, bool hasLines)
	{
		var written = Text(line);
		if (FigureSyntax.ArrowIn(written, 0, out _) >= 0)
		{
			Error(
				FigureProblems.InvalidLine,
				hasLines ? "The question holds an arrow, which its line reads as an answer's. Write the question in double quotes."
					: "An answer has more indent than its question, and stands on a line under it. Write the question on the line above it.",
				line);
			return null;
		}

		if (Words(line, line.Start, line.End, "A question") is not { } text)
		{
			return null;
		}

		if (written[^1] == ':')
		{
			Error(FigureProblems.InvalidLine, $"A question ends with no colon. Write '{Shown(Trim(written[..^1]).ToString())}', and its answers on lines under it.", line, line.End - 1, 1);
		}
		else if (!hasLines)
		{
			Error(FigureProblems.InvalidLine, $"The question '{Shown(text)}' has no answer. Write each on a line with more indent under it, '{AnswerForm}'.", line);
		}

		return new FigureQuestion(text, line.Line, ColumnOf(line, line.Start));
	}

	/// <summary>Reads <c>words -> outcome: text</c>.</summary>
	private FigureAnswer? ReadAnswer(FigureLine line, FigureQuestion question)
	{
		var headEnd = HeadEnd(line);
		var arrow = FigureSyntax.ArrowIn(_source[..headEnd], line.Start, out var length);
		if (arrow < 0 || length != 2)
		{
			_hasRefusedAnswer = true;
			Error(
				FigureProblems.InvalidLine,
				$"An answer is written '{AnswerForm}', with a space at each side of '->'. Put its words in double quotes when they hold ' -> ' or ': '.",
				line);
			return null;
		}

		if (arrow == line.Start)
		{
			_hasRefusedAnswer = true;
			Error(FigureProblems.InvalidLine, $"The answer has no words before its '->'. Write '{AnswerForm}'.", line);
			return null;
		}

		if (Words(line, line.Start, arrow, "An answer") is not { } words)
		{
			_hasRefusedAnswer = true;
			return null;
		}

		foreach (var other in question.Answers)
		{
			if (other.Words == words)
			{
				Error(FigureProblems.DuplicateName, $"'{Shown(words)}' is an answer of this question already, on line {other.Line}. Give this one other words.", line, line.Start, Trim(_source[line.Start..arrow]).Length);
				break;
			}
		}

		_answers.Add(new FigureText(null, words, line.Line));
		var start = Skip(arrow + length, headEnd);
		if (start == headEnd)
		{
			Error(FigureProblems.InvalidLine, $"The answer '{Shown(words)}' leads nowhere. Write the name of an outcome after its '->'.", line, arrow, length);
			return null;
		}

		if (FigureSyntax.IndexOutsideQuotes(_source[..headEnd], start, ",") >= 0 || FigureSyntax.ArrowIn(_source[..headEnd], start, out _) >= 0)
		{
			Error(
				FigureProblems.InvalidLine,
				$"An answer leads to one outcome, '{AnswerForm}'. Put a name that holds a comma in double quotes, and the words of an answer that hold ' -> '.",
				line,
				start,
				headEnd - start);
			return null;
		}

		return ReadBlockEnd(line, start, headEnd, words, question.Text) is { } outcome
			? new FigureAnswer(words, outcome, TextIn(headEnd + 1, line.End), line.Line, ColumnOf(line, line.Start))
			: null;
	}

	/// <summary>The words of a question or an answer without their quotes, or <c>null</c> with an error.</summary>
	private readonly string? Words(FigureLine line, int start, int end, string what)
	{
		start = Skip(start, end);
		var text = Trim(_source[start..end]);
		return text[0] == '"' ? Quoted(line, start, text, what) : text.ToString();
	}

	private readonly void RefuseOutcome(FigureLine line, int offset, int length, string name, string words, string question)
	{
		var names = new List<string>();
		foreach (var block in _document.Outcomes?.Blocks ?? [])
		{
			names.AddRange(block.Names.ConvertAll(static outcome => outcome.Text));
		}

		// Without an outcome the figure has an error of its own, which every answer would repeat.
		if (names.Count == 0)
		{
			return;
		}

		var nearest = Nearest(name, names);
		var all = names.Count <= MostNamedOutcomes ? $" The outcomes are {MockupProblems.List([.. names])}." : "";
		Error(
			FigureProblems.UnknownOutcome,
			$"The answer '{Shown(words)}' of the question '{Shown(question)}' names no outcome '{name}'."
				+ (nearest is not null ? Meant(nearest)
					: IsQuestion(name) ? " An answer leads to an outcome and not to a question. The questions are asked in order, so leave out an answer that only goes on to the next one."
					: $"{all} Write one of them, or a line for it under 'outcomes:': '{name}: <what happens there>'."),
			line,
			offset,
			length);
	}

	private readonly bool IsQuestion(string text)
	{
		var end = EndOf(_questions);
		for (var child = _questions + 1; child < end; child = EndOf(child))
		{
			if (Text(_lines[child]).SequenceEqual(text))
			{
				return true;
			}
		}

		return false;
	}

	/// <summary>Reads <c>trace words: text</c>, whose words are one answer's.</summary>
	private void ReadTracedAnswer()
	{
		const string Form = "trace <the words of an answer>: <the case>";
		if (_trace == 0)
		{
			return;
		}

		var line = _lines[_trace];
		var start = line.Start + FigureSyntax.Trace.Length;
		var colon = FigureSyntax.ColonIn(_source[start..line.End], quotes: true);
		var headEnd = colon < 0 ? line.End : start + colon;
		start = Skip(start, headEnd);
		if (start == headEnd)
		{
			Error(FigureProblems.InvalidLine, $"The trace names no answer. Write '{Form}'.", line, line.Start, FigureSyntax.Trace.Length);
			return;
		}

		if (Words(line, start, headEnd, "An answer") is not { } words)
		{
			return;
		}

		var length = Trim(_source[start..headEnd]).Length;
		FigureText? found = null;
		foreach (var answer in _answers)
		{
			if (answer.Text != words)
			{
				continue;
			}

			if (found is not null)
			{
				Error(
					FigureProblems.DuplicateName,
					$"'{Shown(words)}' is an answer on line {found.Line} and on line {answer.Line}, and the trace could mean either. Give the answer it follows words of its own.",
					line,
					start,
					length);
				return;
			}

			found = answer;
		}

		if (found is null)
		{
			if (!_hasRefusedAnswer && _answers.Count > 0)
			{
				var nearest = Nearest(words, _answers.ConvertAll(static answer => answer.Text));
				Error(
					FigureProblems.UnknownAnswer,
					$"The trace names no answer '{Shown(words)}'.{(nearest is null ? " Write the words of the answer that decided as they stand under its question." : Meant(nearest))}",
					line,
					start,
					length);
			}

			return;
		}

		var text = TextIn(headEnd + 1, line.End);
		if (text is null)
		{
			Warning(FigureProblems.NoSentence, $"The trace does not say which case it follows. Write '{Form}'.", line, line.Start, line.End - line.Start);
		}

		_document.Trace = new FigureTrace(words, text, line.Line, ColumnOf(line, line.Start));
	}

	private readonly void WarnOfUnreachedOutcomes()
	{
		foreach (var block in _document.Outcomes?.Blocks ?? [])
		{
			if (!_reached.Contains(block))
			{
				Problem(
					DiagnosticSeverity.Warning,
					FigureProblems.Unreached,
					$"No answer leads to the outcome '{block.Display}'. Write one under its question, such as '<answer> -> {block.Names[0].Text}', or leave the outcome out.",
					block.Line,
					block.Column,
					0);
			}
		}
	}
}
