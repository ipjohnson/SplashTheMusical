using System.Runtime.CompilerServices;

namespace SplashTheMusical.Tests;

// A test running beside a measurement can take the array pool's arrays, start a background collection that the
// thread's byte count includes, or end the measurement's no-GC region.
[ScheduleGroup("Alone", Exclusive = true, MaxParallel = 1)]
public class AllocationsTests
{
	// An object with no fields is 24 bytes on a 64-bit runtime: the header, the method table pointer and one minimum-size slot.
	private const long ObjectBytes = 24;

	private static object? Sink;

	[VerifyTest]
	public void MeasuresOneObject() => Allocations.Measure(() => Sink = OneObject()).Should().Be(ObjectBytes);

	[VerifyTest]
	public void MeasuresNothingForACallThatDoesNotAllocate() => Allocations.Measure(() => Sink = null).Should().Be(0);

	[VerifyTest]
	public void LeavesOutACallThatAllocatesMoreOnce()
	{
		var calls = 0;

		var bytes = Allocations.Measure(() =>
		{
			if (++calls == 2)
			{
				Sink = TwoObjects();
			}

			Sink = OneObject();
		});

		bytes.Should().Be(ObjectBytes);
	}

	[VerifyTest]
	public void PassesWhenTheCallAllocatesExactlyTheBytes() =>
		Allocations.ShouldAllocateExactly(ObjectBytes, () => Sink = OneObject());

	[VerifyTest]
	public void FailsWhenTheCallAllocatesOneMoreObject() =>
		Throws<AllocationException>(() => Allocations.ShouldAllocateExactly(ObjectBytes, () => Sink = TwoObjects()))
			.Message.Should().Be($"Expected the call to allocate {ObjectBytes} bytes, but it allocated {2 * ObjectBytes}.");

	[VerifyTest]
	public void MeasuresTheSameBytesAfterACollectionForACallThatKeepsNothingWeakly()
	{
		var (steady, afterCollection) = Allocations.MeasureAfterCollection(() => Sink = OneObject());

		steady.Should().Be(ObjectBytes);
		afterCollection.Should().Be(ObjectBytes);
	}

	[VerifyTest]
	public void MeasuresMoreAfterACollectionForACallThatRebuildsACacheACollectionDrops()
	{
		var cache = new CollectedCache();

		var (steady, afterCollection) = Allocations.MeasureAfterCollection(() => GC.KeepAlive(cache.Get()));

		steady.Should().Be(0);
		afterCollection.Should().BeGreaterThan(1000);
	}

	[VerifyTest]
	public void MeasuresTheSameBytesWhileAnotherThreadStartsBackgroundCollections()
	{
		using var stop = new CancellationTokenSource();
		// The load threads use up the region's budget in a few milliseconds. When they hold every core, the scheduler can
		// keep the measuring thread off a core for that long, and the load ends each region before the call is measured.
		var threads = Math.Clamp(Environment.ProcessorCount - 1, 1, 4);
		var load = Enumerable.Range(0, threads).Select(_ => new Thread(() =>
		{
			// A live set the background collections mark for a while, and arrays on the large object heap that start them.
			var kept = new object[10_000];
			for (var i = 0; !stop.IsCancellationRequested; i++)
			{
				kept[i % kept.Length] = i % 200 == 0 ? new byte[100_000] : new byte[200];
			}

			GC.KeepAlive(kept);
		})
		{ Priority = ThreadPriority.Lowest }).ToList();
		load.ForEach(thread => thread.Start());
		try
		{
			var measured = Enumerable.Range(0, 200).Select(_ => Allocations.WithoutCollections(() => Allocations.Once(() => ManyObjects(10_000)))).ToList();

			measured.Where(bytes => bytes != 10_000 * ObjectBytes).Should().BeEmpty($"{string.Join(", ", measured.Distinct())}");
		}
		finally
		{
			stop.Cancel();
			load.ForEach(thread => thread.Join());
		}
	}

	// A weak reference's target can outlive a gen0 collection: one that another test's thread starts while a call holds
	// the target promotes it. This cache drops its value at every gen0 collection instead.
	private sealed class CollectedCache
	{
		private int _collections = -1;
		private byte[]? _kept;

		[MethodImpl(MethodImplOptions.NoInlining)]
		public byte[] Get()
		{
			var collections = GC.CollectionCount(0);
			if (_kept is null || collections != _collections)
			{
				_collections = collections;
				_kept = new byte[1000];
			}

			return _kept;
		}
	}

	// NoInlining and the static sink keep the JIT from allocating the objects on the stack.
	[MethodImpl(MethodImplOptions.NoInlining)]
	private static object OneObject() => new();

	private static void ManyObjects(int count)
	{
		for (var i = 0; i < count; i++)
		{
			Sink = OneObject();
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static object TwoObjects()
	{
		Sink = new object();
		return new object();
	}
}
