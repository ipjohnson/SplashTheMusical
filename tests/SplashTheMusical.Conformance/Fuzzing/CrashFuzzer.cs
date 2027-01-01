using System.Collections.Concurrent;
using System.Diagnostics;
using System.Text;
using SplashTheMusical.Diagrams;

namespace SplashTheMusical.Conformance.Fuzzing;

/// <param name="Signature">The cause: <see cref="CrashFuzzer.Signature"/> of the exception, or <see cref="CrashFuzzer.Deadline"/>.</param>
/// <param name="Index">The index of the shortest source with the signature, which with the run's seed makes it again.</param>
/// <param name="Source">The shortest source of the run with the signature.</param>
/// <param name="Problem">The exception of <see cref="Source"/> with its stack trace, or how long it took.</param>
/// <param name="Count">The number of sources of the run with the signature.</param>
public sealed record CrashFind(string Type, string Signature, long Index, string Source, string Problem, long Count);

public sealed record CrashRun(string Type, long Sources, IReadOnlyList<CrashFind> Finds);

/// <summary>
/// Section 6's fuzz job: feeds mutated corpus cases to a target on several threads, and keeps each cause of a source on
/// which it throws anything but <see cref="MermaidParseException"/>, takes longer than the deadline, or does not return.
/// A source past the deadline is rendered once more, and is kept only when that render misses it too. A source that runs
/// past twice the deadline ends the run, since its thread cannot be stopped.
/// </summary>
public static class CrashFuzzer
{
	/// <summary>The most signatures a run keeps before it stops.</summary>
	public const int MaxSignatures = 50;

	/// <summary>The signature of a source that took longer than the deadline or did not return.</summary>
	public const string Deadline = "deadline";

	private const string FramePrefix = "at SplashTheMusical.";

	private const string HarnessPrefix = "at SplashTheMusical.Conformance.";

	/// <summary>
	/// STM's parser and renderer under <see cref="ResourceLimits.Default"/>. The renderer's refusal of a type STM parses
	/// and does not draw is not a find.
	/// </summary>
	public static Action<string> Stm()
	{
		var stm = new Mermaid(new MermaidOptions { Look = StmFactsProvider.OracleLook, Limits = ResourceLimits.Default });
		return source =>
		{
			if (!stm.TryParse(source, out var document, out _))
			{
				return;
			}

			try
			{
				_ = stm.RenderSvg(document!);
			}
			catch (DiagramNotDrawnException)
			{
			}
		};
	}

	/// <param name="targets">Makes the action that runs one source. Each thread makes its own.</param>
	/// <param name="maxSignatures">The run stops once it has kept this many signatures.</param>
	public static CrashRun Run(string type, IReadOnlyList<string> seeds, long count, long seed, Func<Action<string>> targets, TimeSpan deadline, int threads, int maxSignatures = MaxSignatures)
	{
		ArgumentOutOfRangeException.ThrowIfZero(seeds.Count);
		var kept = new ConcurrentDictionary<string, Kept>(StringComparer.Ordinal);
		var next = -1L;
		var stop = false;
		var started = new long[threads];
		var running = new long[threads];
		var workers = new Thread[threads];

		void Keep(string signature, long index, string source, string problem)
		{
			var entry = kept.GetOrAdd(signature, _ => new Kept());
			lock (entry)
			{
				entry.Count++;
				if (entry.Source is null || source.Length < entry.Source.Length || (source.Length == entry.Source.Length && index < entry.Index))
				{
					entry.Index = index;
					entry.Source = source;
					entry.Problem = problem;
				}
			}

			if (kept.Count >= maxSignatures)
			{
				Volatile.Write(ref stop, true);
			}
		}

		for (var w = 0; w < threads; w++)
		{
			var worker = w;
			Volatile.Write(ref running[worker], -1);
			workers[w] = new Thread(() =>
			{
				var target = targets();
				for (var index = Interlocked.Increment(ref next); index < count && !Volatile.Read(ref stop); index = Interlocked.Increment(ref next))
				{
					var source = Source(seeds, seed, index);
					Volatile.Write(ref started[worker], Stopwatch.GetTimestamp());
					Volatile.Write(ref running[worker], index);
					Exception? exception = null;
					try
					{
						target(source);
					}
					catch (MermaidParseException)
					{
					}
					catch (Exception e) when (e is not OutOfMemoryException)
					{
						exception = e;
					}

					var elapsed = Stopwatch.GetElapsedTime(Volatile.Read(ref started[worker]));
					if (exception is not null)
					{
						Volatile.Write(ref running[worker], -1);
						Keep(Signature(exception.GetType().FullName!, exception.StackTrace), index, source, exception.GetType().FullName + ": " + exception.Message + "\n" + exception.StackTrace);
						continue;
					}

					if (elapsed > deadline)
					{
						Volatile.Write(ref started[worker], Stopwatch.GetTimestamp());
						Time(target, source);
						var again = Stopwatch.GetElapsedTime(Volatile.Read(ref started[worker]));
						if (again > deadline)
						{
							Keep(Deadline, index, source, $"took {elapsed.TotalSeconds:0.000} s and {again.TotalSeconds:0.000} s, past the {deadline.TotalSeconds} s deadline");
						}
					}

					Volatile.Write(ref running[worker], -1);
				}
			})
			{
				IsBackground = true,
				Name = $"fuzz {type} {w}",
			};
			workers[w].Start();
		}

		while (workers.Any(t => t.IsAlive))
		{
			_ = workers[0].Join(TimeSpan.FromMilliseconds(100));
			for (var w = 0; w < threads; w++)
			{
				var index = Volatile.Read(ref running[w]);
				if (index >= 0 && Stopwatch.GetElapsedTime(Volatile.Read(ref started[w])) > deadline * 2 && Volatile.Read(ref running[w]) == index)
				{
					Volatile.Write(ref stop, true);
					var source = Source(seeds, seed, index);
					if (Again(targets, source, deadline) is not { } again || again > deadline)
					{
						Keep(Deadline, index, source, $"did not return within {(deadline * 2).TotalSeconds} s");
					}

					return Result(type, Math.Min(Volatile.Read(ref next), count), kept);
				}
			}
		}

		return Result(type, Math.Min(Volatile.Read(ref next), count), kept);
	}

	/// <summary>Source <paramref name="index"/> of a run with <paramref name="seed"/>.</summary>
	public static string Source(IReadOnlyList<string> seeds, long seed, long index)
	{
		var random = FuzzRandom.For(seed, index);
		return Mutator.Mutate(random.Pick(seeds), random);
	}

	/// <summary>
	/// The cause of an exception: its type and the method of <see cref="FirstFrame"/>, without its parameters and line, so
	/// that an edit elsewhere in the file keeps the signature. The numbers the compiler gives lambdas and their closures
	/// are dropped for the same reason.
	/// </summary>
	public static string Signature(string exceptionType, string? stackTrace)
	{
		if (FirstFrame(stackTrace) is not { } frame)
		{
			return exceptionType;
		}

		var method = frame["at ".Length..];
		var end = method.IndexOf('(', StringComparison.Ordinal);
		if (end >= 0)
		{
			method = method[..end];
		}

		var builder = new StringBuilder(method.Length);
		foreach (var part in method.Split('.'))
		{
			if (builder.Length > 0)
			{
				_ = builder.Append('.');
			}

			if (part.Contains('>', StringComparison.Ordinal))
			{
				_ = builder.Append(new string([.. part.Where(c => !char.IsAsciiDigit(c))]).TrimEnd('_'));
			}
			else
			{
				_ = builder.Append(part);
			}
		}

		return exceptionType + " at " + builder;
	}

	/// <summary>The first line of a stack trace in STM's code, outside this harness, trimmed, or null when it has none.</summary>
	public static string? FirstFrame(string? stackTrace)
	{
		if (stackTrace is null)
		{
			return null;
		}

		foreach (var line in stackTrace.Split('\n'))
		{
			var frame = line.Trim();
			if (frame.StartsWith(FramePrefix, StringComparison.Ordinal) && !frame.StartsWith(HarnessPrefix, StringComparison.Ordinal))
			{
				return frame;
			}
		}

		return null;
	}

	private static void Time(Action<string> target, string source)
	{
		try
		{
			target(source);
		}
		catch (Exception e) when (e is not OutOfMemoryException)
		{
		}
	}

	/// <summary>How long a new target takes on <paramref name="source"/>, or null when it does not return within twice the deadline.</summary>
	private static TimeSpan? Again(Func<Action<string>> targets, string source, TimeSpan deadline)
	{
		var elapsed = TimeSpan.Zero;
		var thread = new Thread(() =>
		{
			var target = targets();
			var start = Stopwatch.GetTimestamp();
			Time(target, source);
			elapsed = Stopwatch.GetElapsedTime(start);
		})
		{
			IsBackground = true,
			Name = "fuzz again",
		};
		thread.Start();
		return thread.Join(deadline * 2) ? elapsed : null;
	}

	private static CrashRun Result(string type, long sources, ConcurrentDictionary<string, Kept> kept)
	{
		var finds = new List<CrashFind>();
		foreach (var (signature, entry) in kept)
		{
			lock (entry)
			{
				// A run that ends on a source that does not return leaves the other threads running, which may have added an entry they have not filled yet.
				if (entry.Source is not null)
				{
					finds.Add(new CrashFind(type, signature, entry.Index, entry.Source, entry.Problem!, entry.Count));
				}
			}
		}

		return new CrashRun(type, sources, [.. finds.OrderBy(f => f.Index)]);
	}

	private sealed class Kept
	{
		public long Index { get; set; }

		public string? Source { get; set; }

		public string? Problem { get; set; }

		public long Count { get; set; }
	}
}
