using SplashTheMusical.Parsing;
using SplashTheMusical.Rendering.Shapes;

namespace SplashTheMusical.Tests;

/// <summary>The fields of a struct without value equality of its own, as the tuple a check compares.</summary>
internal static class FieldTuples
{
	public static (int Line, int Column, int Length) Fields(this YamlSpan span) => (span.Line, span.Column, span.Length);

	public static (TokenKind Kind, int Start, int Length, TokenFlags Flags) Fields(this Token token) =>
		(token.Kind, token.Start, token.Length, token.Flags);

	public static (JsonProblemKind Kind, string Message, int Offset, int Line, int Column) Fields(this JsonProblem problem) =>
		(problem.Kind, problem.Message, problem.Offset, problem.Line, problem.Column);

	public static (int Year, int Month, int Day, int Hour, int Minute, int Second, int Nanosecond, int OffsetMinutes) Fields(this TomlDateTime value) =>
		(value.Year, value.Month, value.Day, value.Hour, value.Minute, value.Second, value.Nanosecond, value.OffsetMinutes);

	public static (double X, double Y) Fields(this ShapePoint point) => (point.X, point.Y);

	public static (double MinX, double MinY, double MaxX, double MaxY) Fields(this ShapeBounds bounds) =>
		(bounds.MinX, bounds.MinY, bounds.MaxX, bounds.MaxY);
}
