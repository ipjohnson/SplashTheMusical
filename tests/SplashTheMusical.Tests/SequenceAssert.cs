using VerificationGlue.Fluent;

namespace SplashTheMusical.Tests;

/// <summary>Compares sequences, and lists both sides one item per line in the failure.</summary>
internal static class SequenceAssert
{
	public static void Equal<T>(IEnumerable<T> actual, params T[] expected) => Equal(actual, (IEnumerable<T>)expected);

	public static void Equal<T>(IEnumerable<T> actual, IEnumerable<T> expected)
	{
		var expectedItems = expected.ToArray();
		var actualItems = actual.ToArray();
		actualItems.Should().Equal(expectedItems, $"expected:\n{string.Join('\n', expectedItems)}\nactual:\n{string.Join('\n', actualItems)}");
	}
}
