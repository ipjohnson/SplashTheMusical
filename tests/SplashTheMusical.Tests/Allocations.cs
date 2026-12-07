namespace SplashTheMusical.Tests;

/// <summary>Measures the bytes one call allocates on the current thread.</summary>
public static class Allocations
{
	/// <summary>
	/// The fewest bytes one of three calls allocates, after a first call. The first call runs the static constructors and
	/// the JIT, which allocate on the same thread. When memory is short, a gen2 collection another thread starts makes
	/// the runtime trim <c>ArrayPool&lt;T&gt;.Shared</c>, and the next call allocates the arrays it rents. The fewest of
	/// three leaves that call out.
	/// </summary>
	public static long Measure(Action action)
	{
		action();
		var fewest = long.MaxValue;
		for (var i = 0; i < 3; i++)
		{
			fewest = Math.Min(fewest, Once(action));
		}

		return fewest;
	}

	/// <summary>
	/// The fewest bytes one of three calls allocates, and the bytes one call allocates right after a gen0 collection, on
	/// the first of <paramref name="tries"/> tries where the two agree, or on the last. A call that rebuilds what the
	/// collector dropped, such as the runtime's cache of an enum's names, allocates more after the collection on every
	/// try. Under the JIT a method can move to another tier between calls and change its bytes, which a later try leaves
	/// behind. The fewest of three keeps a collection another thread starts out of the first figure.
	/// </summary>
	public static (long Steady, long AfterCollection) MeasureAfterCollection(Action action, int tries = 5)
	{
		action();
		long steady = 0;
		long afterCollection = 0;
		for (var i = 0; i < tries; i++)
		{
			steady = long.MaxValue;
			for (var j = 0; j < 3; j++)
			{
				steady = Math.Min(steady, Once(action));
			}

			GC.Collect(0);
			afterCollection = Once(action);
			if (afterCollection == steady)
			{
				break;
			}
		}

		return (steady, afterCollection);
	}

	/// <summary>Throws when one call does not allocate exactly <paramref name="bytes"/> bytes.</summary>
	public static void ShouldAllocateExactly(long bytes, Action action)
	{
		var actual = Measure(action);
		if (actual != bytes)
		{
			throw new AllocationException($"Expected the call to allocate {bytes} bytes, but it allocated {actual}.");
		}
	}

	private static long Once(Action action)
	{
		var before = GC.GetAllocatedBytesForCurrentThread();
		action();
		return GC.GetAllocatedBytesForCurrentThread() - before;
	}
}

/// <summary>A call allocated a different number of bytes than the test expects.</summary>
public sealed class AllocationException(string message) : Exception(message);
