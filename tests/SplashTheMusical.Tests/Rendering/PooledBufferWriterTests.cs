using System.Buffers;
using CsCheck;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Tests.Rendering;

public class PooledBufferWriterTests
{
	[VerifyTest]
	[Row(0)]
	[Row(10)]
	[Row(1_000)]
	public void AnEmptyBufferGrowsAsArrayBufferWriterDoes(int sizeHint)
	{
		var buffer = new PooledBufferWriter(0);
		buffer.Capacity.Should().Be(0);

		buffer.GetSpan(sizeHint).Length.Should().Be(new ArrayBufferWriter<byte>().GetSpan(sizeHint).Length);
		buffer.Capacity.Should().Be(Math.Max(sizeHint, PooledBufferWriter.MinimumGrowth));
	}

	[VerifyTest]
	public void AWriteLongerThanTheFreeSpaceDoublesTheArrayUntilItFits()
	{
		var buffer = new PooledBufferWriter(8);
		buffer.Write([1, 2, 3]);

		buffer.Write(Enumerable.Range(0, 20).Select(i => (byte)i).ToArray());

		buffer.Capacity.Should().Be(32);
		VerifyEquivalent(buffer.WrittenSpan.ToArray(), new byte[] { 1, 2, 3 }.Concat(Enumerable.Range(0, 20).Select(i => (byte)i)).ToArray());
	}

	[VerifyTest]
	public void WritesTheBytesBuffersExtensionsWritesToAnArrayBufferWriter() =>
		Gen.Int[0, 600].Array[1, 12].Sample(lengths =>
		{
			var buffer = new PooledBufferWriter(0);
			var reference = new ArrayBufferWriter<byte>();
			var value = 0;
			foreach (var length in lengths)
			{
				var bytes = new byte[length];
				for (var i = 0; i < length; i++)
				{
					bytes[i] = (byte)value++;
				}

				buffer.Write(bytes);
				reference.Write(bytes);
			}

			VerifyEquivalent(buffer.WrittenSpan.ToArray(), reference.WrittenSpan.ToArray());
			buffer.WrittenCount.Should().Be(reference.WrittenCount);
		});

	[VerifyTest]
	public void ABufferWithASinkGivesItItsBytesInsteadOfGrowing() =>
		Gen.Int[0, 600].Array[1, 12].Sample(lengths =>
		{
			var sink = new ListSink();
			var buffer = new PooledBufferWriter(256) { Sink = sink };
			var reference = new ArrayBufferWriter<byte>();
			var value = 0;
			foreach (var length in lengths)
			{
				var bytes = new byte[length];
				for (var i = 0; i < length; i++)
				{
					bytes[i] = (byte)value++;
				}

				if (length % 2 == 0)
				{
					buffer.Write(bytes);
				}
				else
				{
					bytes.CopyTo(buffer.GetSpan(length));
					buffer.Advance(length);
				}

				reference.Write(bytes);
			}

			buffer.Flush();
			buffer.WrittenCount.Should().Be(0);
			if (lengths.All(length => length % 2 == 0 || length <= 256))
			{
				buffer.Capacity.Should().Be(256);
			}

			VerifyEquivalent(sink.Bytes.ToArray(), reference.WrittenSpan.ToArray());
		});

	[VerifyTest]
	public void AdvanceTakesOnlyWhatTheSpanHolds()
	{
		var buffer = new PooledBufferWriter(4);
		buffer.GetSpan(4).Length.Should().Be(4);

		Throws<ArgumentOutOfRangeException>(() => buffer.Advance(-1));
		Throws<ArgumentOutOfRangeException>(() => buffer.Advance(5));
		buffer.Advance(4);
		buffer.WrittenCount.Should().Be(4);
	}

	[VerifyTest]
	public void ResetKeepsTheArrayAndTrimGoesBackToTheInitialCapacity()
	{
		var buffer = new PooledBufferWriter();
		buffer.Write(new byte[10_000]);
		var grown = buffer.Capacity;

		buffer.Reset();
		buffer.WrittenCount.Should().Be(0);
		buffer.Capacity.Should().Be(grown);

		buffer.Trim();
		buffer.Capacity.Should().Be(PooledBufferWriter.InitialCapacity);
	}

	private sealed class ListSink : BufferSink
	{
		public List<byte> Bytes { get; } = [];

		public override void Write(byte[] bytes, int count) => Bytes.AddRange(bytes.AsSpan(0, count));
	}
}
