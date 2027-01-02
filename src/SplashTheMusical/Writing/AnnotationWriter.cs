using System.Text;
using SplashTheMusical.Parsing;

namespace SplashTheMusical.Writing;

/// <summary>
/// Writes annotations as <see cref="AnnotationReader"/> reads them: words with a short value that follow each other share
/// a line, as <c>%% @owner Mei @progress 10%</c>, and a text has a line of its own.
/// </summary>
internal static class AnnotationWriter
{
	/// <summary>Writes the lines of <paramref name="annotations"/>, each starting with <paramref name="indent"/>.</summary>
	/// <exception cref="ArgumentException">A word or a value would read as something else.</exception>
	public static void Write(StringBuilder output, IReadOnlyList<MermaidAnnotation> annotations, string indent)
	{
		var open = false;
		for (var i = 0; i < annotations.Count; i++)
		{
			var annotation = annotations[i];
			var isShort = AnnotationWords.FormOf(annotation.Word) == AnnotationForm.Short;
			Check(annotation, isShort);
			if (open && !isShort)
			{
				output.Append('\n');
				open = false;
			}

			if (open)
			{
				output.Append(' ');
			}
			else
			{
				output.Append(indent).Append("%% ");
			}

			output.Append('@').Append(annotation.Word);
			if (annotation.Value is { } value)
			{
				output.Append(' ').Append(value);
			}

			open = isShort;
			if (!isShort)
			{
				output.Append('\n');
			}
		}

		if (open)
		{
			output.Append('\n');
		}
	}

	/// <summary><see cref="Write"/> for the annotations above a statement of a type whose words are <paramref name="words"/>.</summary>
	/// <exception cref="ArgumentException">A word is about the whole diagram, or a word or a value would read as something else.</exception>
	public static void WriteAbove(StringBuilder output, IReadOnlyList<MermaidAnnotation> annotations, AnnotationWords words, string indent)
	{
		for (var i = 0; i < annotations.Count; i++)
		{
			if (words.Find(annotations[i].Word) is { OfDiagram: true })
			{
				throw new ArgumentException($"'@{annotations[i].Word}' is about the whole diagram, so it reads back as one of the diagram. Add it to DiagramAnnotations.", nameof(annotations));
			}
		}

		Write(output, annotations, indent);
	}

	private static void Check(MermaidAnnotation annotation, bool isShort)
	{
		var word = annotation.Word;
		if (AnnotationWords.WordEnd(word, 0) != word.Length)
		{
			throw new ArgumentException($"The word '@{word}' of an annotation has a character other than the letters a to z.", nameof(annotation));
		}

		if (annotation.Value is not { } value)
		{
			return;
		}

		if (value.Length == 0 || PreambleParser.IsSpace(value[0]) || PreambleParser.IsSpace(value[^1]))
		{
			throw new ArgumentException($"The value of '@{word}' is empty or has space around it.", nameof(annotation));
		}

		if (value.AsSpan().IndexOfAny('\r', '\n') >= 0 || value.Contains("%%{", StringComparison.Ordinal))
		{
			throw new ArgumentException($"The value of '@{word}' has a line break or starts a directive, so it does not read back.", nameof(annotation));
		}

		if (isShort && AnnotationWords.NextWord(value, 0) < value.Length)
		{
			throw new ArgumentException($"The value of '@{word}' has another annotation in it.", nameof(annotation));
		}
	}
}
