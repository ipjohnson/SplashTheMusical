using System.Runtime.CompilerServices;

namespace SplashTheMusical.Tests;

public class AllocationsTests
{
	// An object with no fields is 24 bytes on a 64-bit runtime: the header, the method table pointer and one minimum-size slot.
	private const long ObjectBytes = 24;

	private static object? Sink;

	[Test]
	public void MeasuresOneObject() => Allocations.Measure(() => Sink = OneObject()).Should().Be(ObjectBytes);

	[Test]
	public void MeasuresNothingForACallThatDoesNotAllocate() => Allocations.Measure(() => Sink = null).Should().Be(0);

	[Test]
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

	[Test]
	public void PassesWhenTheCallAllocatesExactlyTheBytes() =>
		Allocations.ShouldAllocateExactly(ObjectBytes, () => Sink = OneObject());

	[Test]
	public void FailsWhenTheCallAllocatesOneMoreObject() =>
		Throws<AllocationException>(() => Allocations.ShouldAllocateExactly(ObjectBytes, () => Sink = TwoObjects()))
			.Message.Should().Be($"Expected the call to allocate {ObjectBytes} bytes, but it allocated {2 * ObjectBytes}.");

	[Test]
	public void MeasuresTheSameBytesAfterACollectionForACallThatKeepsNothingWeakly()
	{
		var (steady, afterCollection) = Allocations.MeasureAfterCollection(() => Sink = OneObject());

		steady.Should().Be(ObjectBytes);
		afterCollection.Should().Be(ObjectBytes);
	}

	[Test]
	public void MeasuresMoreAfterACollectionForACallThatRebuildsACacheACollectionDrops()
	{
		var cache = new CollectedCache();

		var (steady, afterCollection) = Allocations.MeasureAfterCollection(() => GC.KeepAlive(cache.Get()));

		steady.Should().Be(0);
		afterCollection.Should().BeGreaterThan(1000);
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

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static object TwoObjects()
	{
		Sink = new object();
		return new object();
	}
}
