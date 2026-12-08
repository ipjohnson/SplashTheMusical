namespace SplashTheMusical.Tests;

/// <summary>Measures the bytes one call allocates on the current thread.</summary>
/// <remarks>
/// Each measurement runs in a no-GC region. While a background collection runs, <see cref="GC.GetAllocatedBytesForCurrentThread"/>
/// can count bytes the thread did not allocate, from 8 B to several kilobytes at a time, even across code that allocates
/// nothing. Large renders on other test threads start such collections. No collection runs in the region, and a region
/// that a collection ends, because other threads allocated past its budget, is measured again.
/// </remarks>
public static class Allocations
{
	// Room for every thread's allocations while one measurement runs.
	private const long RegionBytes = 64L << 20;

	private const int RegionTries = 10;

	// The runtime has one no-GC region at a time, and tests measure on many threads.
	private static readonly Lock Region = new();

	/// <summary>
	/// The fewest bytes one of three calls allocates, after a first call. The first call runs the static constructors and
	/// the JIT, which allocate on the same thread. When memory is short, a gen2 collection that ends before the region
	/// starts makes the runtime trim <c>ArrayPool&lt;T&gt;.Shared</c> on the finalizer thread, and the next call allocates
	/// the arrays it rents. The fewest of three leaves that call out.
	/// </summary>
	public static long Measure(Action action)
	{
		action();
		return WithoutCollections(() => Fewest(action));
	}

	/// <summary>
	/// The fewest bytes one of three calls allocates, and the bytes one call allocates right after a gen0 collection, on
	/// the first of <paramref name="tries"/> tries where the two agree, or on the last. A call that rebuilds what the
	/// collector dropped, such as the runtime's cache of an enum's names, allocates more after the collection on every
	/// try. Under the JIT a method can move to another tier between calls and change its bytes, which a later try leaves
	/// behind.
	/// </summary>
	public static (long Steady, long AfterCollection) MeasureAfterCollection(Action action, int tries = 5)
	{
		action();
		long steady = 0;
		long afterCollection = 0;
		for (var i = 0; i < tries; i++)
		{
			steady = WithoutCollections(() => Fewest(action));
			GC.Collect(0);
			afterCollection = WithoutCollections(() => Once(action));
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

	/// <summary>The bytes one call allocates on the current thread.</summary>
	internal static long Once(Action action)
	{
		var before = GC.GetAllocatedBytesForCurrentThread();
		action();
		return GC.GetAllocatedBytesForCurrentThread() - before;
	}

	/// <summary>
	/// What <paramref name="measure"/> gives in a no-GC region that no collection ended. Starting the region with
	/// <c>disallowFullBlockingGC</c> skips the full blocking collection after which the runtime trims
	/// <c>ArrayPool&lt;T&gt;.Shared</c>. When the runtime cannot give the budget that way, the start runs that collection.
	/// </summary>
	/// <exception cref="AllocationException">A collection ended each region.</exception>
	internal static long WithoutCollections(Func<long> measure)
	{
		lock (Region)
		{
			for (var i = 0; i < RegionTries; i++)
			{
				if (!GC.TryStartNoGCRegion(RegionBytes, disallowFullBlockingGC: true) && !GC.TryStartNoGCRegion(RegionBytes))
				{
					continue;
				}

				long bytes;
				try
				{
					bytes = measure();
				}
				catch
				{
					EndRegion();
					throw;
				}

				if (EndRegion())
				{
					return bytes;
				}
			}
		}

		throw new AllocationException($"A collection ended each of {RegionTries} no-GC regions, so no call was measured without one.");
	}

	private static long Fewest(Action action)
	{
		var fewest = long.MaxValue;
		for (var i = 0; i < 3; i++)
		{
			fewest = Math.Min(fewest, Once(action));
		}

		return fewest;
	}

	// False when a collection ended the region before the measurement did.
	private static bool EndRegion()
	{
		try
		{
			GC.EndNoGCRegion();
			return true;
		}
		catch (InvalidOperationException)
		{
			return false;
		}
	}
}

/// <summary>A call allocated a different number of bytes than the test expects.</summary>
public sealed class AllocationException(string message) : Exception(message);
