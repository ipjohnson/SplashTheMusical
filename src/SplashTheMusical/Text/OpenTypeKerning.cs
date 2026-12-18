using System.Numerics;

namespace SplashTheMusical.Text;

/// <summary>
/// The horizontal kerning of glyph pairs, from the pair adjustment lookups of the <c>GPOS</c> <c>kern</c> feature, or
/// from the <c>kern</c> table when <c>GPOS</c> has no <c>kern</c> feature, as HarfBuzz picks them.
/// </summary>
/// <remarks>
/// The feature is the one of the Latin script's default language system, or of the default script's when the font has
/// no Latin script. Each lookup adds the adjustment of its first subtable that applies to the pair: the advance of the
/// first glyph and the advance of the second. Placements, device tables and the lookup flags are not read.
/// </remarks>
internal sealed class OpenTypeKerning
{
	private const uint Latin = 0x6C61746E;
	private const uint DefaultScript = 0x44464C54;
	private const uint KernFeature = 0x6B65726E;

	public static readonly OpenTypeKerning None = new();

	private readonly PairAdjustment[][] _lookups;

	private OpenTypeKerning()
		: this([])
	{
	}

	private OpenTypeKerning(PairAdjustment[][] lookups) => _lookups = lookups;

	public bool IsEmpty => _lookups.Length == 0;

	/// <summary>The kerning between glyphs <paramref name="left"/> and <paramref name="right"/>, in design units.</summary>
	public int Kerning(int left, int right)
	{
		var total = 0;
		foreach (var lookup in _lookups)
		{
			foreach (var subtable in lookup)
			{
				if (subtable.TryAdjust(left, right, out var value))
				{
					total += value;
					break;
				}
			}
		}

		return total;
	}

	/// <summary>True when the <c>GPOS</c> table has a <c>kern</c> feature in any script.</summary>
	public static bool HasKernFeature(FontData gpos)
	{
		var features = gpos.From(gpos.U16(6));
		var count = features.U16(0);
		features.Require(2, count, 6);
		for (var i = 0; i < count; i++)
		{
			if (features.U32(2 + (6 * i)) == KernFeature)
			{
				return true;
			}
		}

		return false;
	}

	public static OpenTypeKerning FromGpos(FontData gpos)
	{
		var lookupIndices = KernLookups(gpos);
		if (lookupIndices.Count == 0)
		{
			return None;
		}

		var reader = new GposReader(gpos.Length);
		var lookupList = gpos.From(gpos.U16(8));
		var lookupCount = lookupList.U16(0);
		var lookups = new List<PairAdjustment[]>();
		foreach (var index in lookupIndices)
		{
			if (index >= lookupCount)
			{
				throw gpos.Invalid($"names lookup {index} of {lookupCount}");
			}

			var lookupOffset = gpos.U16(8) + lookupList.U16(2 + (2 * index));
			var lookup = gpos.From(lookupOffset);
			var type = lookup.U16(0);
			var subtableCount = lookup.U16(4);
			lookup.Require(6, subtableCount, 2);
			var subtables = new List<PairAdjustment>();
			for (var s = 0; s < subtableCount; s++)
			{
				long offset = lookupOffset + lookup.U16(6 + (2 * s));
				var subtableType = type;
				if (type == 9)
				{
					var extension = gpos.From(offset);
					subtableType = extension.U16(2);
					offset += extension.U32(4);
				}

				if (subtableType == 2)
				{
					subtables.Add(reader.PairAdjustment(gpos, offset));
				}
			}

			if (subtables.Count > 0)
			{
				lookups.Add([.. subtables]);
			}
		}

		return new OpenTypeKerning([.. lookups]);
	}

	/// <summary>The horizontal pairs of the format 0 subtables of a version 0 <c>kern</c> table, by glyph. A later subtable's pair replaces an earlier one's.</summary>
	public static SortedDictionary<(int Left, int Right), int> KernTablePairs(FontData kern)
	{
		var pairs = new SortedDictionary<(int, int), int>();
		if (kern.U16(0) != 0)
		{
			return pairs;
		}

		long offset = 4;
		// Subtables that do not overlap hold at most this many pairs together.
		long budget = kern.Length / 6;
		for (var t = kern.U16(2); t > 0; t--)
		{
			var length = kern.U16(offset + 2);
			var coverage = kern.U16(offset + 4);
			if ((coverage >> 8) == 0 && (coverage & 0x7) == 0x1)
			{
				var count = kern.U16(offset + 6);
				kern.Require(offset + 14, count, 6);
				budget -= count;
				if (budget < 0)
				{
					throw kern.Invalid("has overlapping subtables");
				}

				for (var p = 0; p < count; p++)
				{
					var at = offset + 14 + (6 * p);
					pairs[(kern.U16(at), kern.U16(at + 2))] = kern.S16(at + 4);
				}
			}

			offset += length;
		}

		return pairs;
	}

	public static OpenTypeKerning FromKernTable(FontData kern)
	{
		var pairs = KernTablePairs(kern);
		if (pairs.Count == 0)
		{
			return None;
		}

		var keys = new uint[pairs.Count];
		var values = new short[pairs.Count];
		var i = 0;
		foreach (var pair in pairs)
		{
			keys[i] = ((uint)pair.Key.Left << 16) | (uint)pair.Key.Right;
			values[i] = (short)pair.Value;
			i++;
		}

		return new OpenTypeKerning([[new GlyphPairs(keys, values)]]);
	}

	/// <summary>The lookup indices of the <c>kern</c> features of the chosen script's default language system, ascending.</summary>
	private static SortedSet<int> KernLookups(FontData gpos)
	{
		var result = new SortedSet<int>();
		var scripts = gpos.From(gpos.U16(4));
		var scriptCount = scripts.U16(0);
		scripts.Require(2, scriptCount, 6);
		var script = -1;
		for (var i = 0; i < scriptCount; i++)
		{
			var tag = scripts.U32(2 + (6 * i));
			if (tag == Latin || (tag == DefaultScript && script < 0))
			{
				script = scripts.U16(2 + (6 * i) + 4);
			}
		}

		if (script < 0)
		{
			return result;
		}

		var scriptTable = scripts.From(script);
		var langSysOffset = scriptTable.U16(0);
		if (langSysOffset == 0)
		{
			return result;
		}

		var langSys = scriptTable.From(langSysOffset);
		var features = gpos.From(gpos.U16(6));
		var featureCount = features.U16(0);
		var required = langSys.U16(2);
		var indexCount = langSys.U16(4);
		langSys.Require(6, indexCount, 2);
		for (var i = -1; i < indexCount; i++)
		{
			var feature = i < 0 ? required : langSys.U16(6 + (2 * i));
			if (feature == 0xFFFF && i < 0)
			{
				continue;
			}

			if (feature >= featureCount)
			{
				throw gpos.Invalid($"names feature {feature} of {featureCount}");
			}

			if (features.U32(2 + (6 * feature)) != KernFeature)
			{
				continue;
			}

			var table = features.From(features.U16(2 + (6 * feature) + 4));
			var lookupCount = table.U16(2);
			table.Require(4, lookupCount, 2);
			for (var l = 0; l < lookupCount; l++)
			{
				result.Add(table.U16(4 + (2 * l)));
			}
		}

		return result;
	}

	/// <summary>
	/// Reads pair adjustment subtables, each coverage and class definition once by offset. It counts the values it keeps
	/// against the length of the table: a well-formed table stores each in two bytes or more and shares by offset, so
	/// only a corrupted table whose records overlap runs out.
	/// </summary>
	private sealed class GposReader(int length)
	{
		private readonly Dictionary<long, PairAdjustment> _subtables = [];
		private readonly Dictionary<long, GlyphRanges> _coverages = [];
		private readonly Dictionary<long, GlyphRanges> _classes = [];
		private readonly Dictionary<long, (int Start, int Count)> _pairSets = [];
		private long _budget = length;

		public PairAdjustment PairAdjustment(FontData gpos, long offset)
		{
			if (_subtables.TryGetValue(offset, out var known))
			{
				return known;
			}

			var subtable = gpos.From(offset);
			var format = subtable.U16(0);
			var coverage = Coverage(gpos, offset + subtable.U16(2));
			var format1 = subtable.U16(4);
			var format2 = subtable.U16(6);
			var size1 = ValueSize(format1);
			var size2 = ValueSize(format2);
			var advance1 = AdvanceAt(format1);
			var advance2 = AdvanceAt(format2);
			PairAdjustment result;
			if (format == 1)
			{
				var setCount = subtable.U16(8);
				subtable.Require(10, setCount, 2);
				var seconds = new List<ushort>();
				var values = new List<short>();
				var starts = new List<int>();
				var counts = new List<int>();
				for (var i = 0; i < setCount; i++)
				{
					var setOffset = offset + subtable.U16(10 + (2 * i));
					if (!_pairSets.TryGetValue(setOffset, out var known2))
					{
						var set = gpos.From(setOffset);
						var count = set.U16(0);
						var recordSize = 2 + size1 + size2;
						set.Require(2, count, recordSize);
						Spend(count);
						var pairs = new List<(ushort Second, short Value)>(count);
						for (var p = 0; p < count; p++)
						{
							var record = 2 + (p * recordSize);
							var value = (advance1 >= 0 ? set.S16(record + 2 + advance1) : 0) + (advance2 >= 0 ? set.S16(record + 2 + size1 + advance2) : 0);
							pairs.Add(((ushort)set.U16(record), (short)value));
						}

						// The records are sorted by the second glyph in a well-formed table. Sorting them keeps the
						// binary search right for one that is not.
						pairs.Sort((a, b) => a.Second.CompareTo(b.Second));
						known2 = (seconds.Count, count);
						foreach (var (second, value) in pairs)
						{
							seconds.Add(second);
							values.Add(value);
						}

						_pairSets[setOffset] = known2;
					}

					starts.Add(known2.Start);
					counts.Add(known2.Count);
				}

				result = new PairSets(coverage, [.. starts], [.. counts], [.. seconds], [.. values]);
				_pairSets.Clear();
			}
			else if (format == 2)
			{
				var class1 = ClassDefinition(gpos, offset + subtable.U16(8));
				var class2 = ClassDefinition(gpos, offset + subtable.U16(10));
				var class1Count = subtable.U16(12);
				var class2Count = subtable.U16(14);
				short[] values = [];
				if (advance1 >= 0 || advance2 >= 0)
				{
					var recordSize = size1 + size2;
					subtable.Require(16, (long)class1Count * class2Count, recordSize);
					Spend((long)class1Count * class2Count);
					values = new short[class1Count * class2Count];
					for (var i = 0; i < values.Length; i++)
					{
						var record = 16 + ((long)i * recordSize);
						values[i] = (short)((advance1 >= 0 ? subtable.S16(record + advance1) : 0) + (advance2 >= 0 ? subtable.S16(record + size1 + advance2) : 0));
					}
				}

				result = new ClassPairs(coverage, class1, class2, class1Count, class2Count, values);
			}
			else
			{
				throw gpos.Invalid($"has a pair adjustment subtable of format {format}");
			}

			_subtables[offset] = result;
			return result;
		}

		private GlyphRanges Coverage(FontData gpos, long offset)
		{
			if (_coverages.TryGetValue(offset, out var known))
			{
				return known;
			}

			var table = gpos.From(offset);
			var format = table.U16(0);
			var count = table.U16(2);
			var ranges = new GlyphRanges.Builder();
			if (format == 1)
			{
				table.Require(4, count, 2);
				Spend(count);
				for (var i = 0; i < count; i++)
				{
					var glyph = table.U16(4 + (2 * i));
					ranges.Add(glyph, glyph, i, consecutive: true);
				}
			}
			else if (format == 2)
			{
				table.Require(4, count, 6);
				Spend(count);
				for (var i = 0; i < count; i++)
				{
					var record = 4 + (6 * i);
					ranges.Add(table.U16(record), table.U16(record + 2), table.U16(record + 4), consecutive: true);
				}
			}
			else
			{
				throw gpos.Invalid($"has a coverage table of format {format}");
			}

			return _coverages[offset] = ranges.Build();
		}

		private GlyphRanges ClassDefinition(FontData gpos, long offset)
		{
			if (_classes.TryGetValue(offset, out var known))
			{
				return known;
			}

			var table = gpos.From(offset);
			var format = table.U16(0);
			var ranges = new GlyphRanges.Builder();
			if (format == 1)
			{
				var start = table.U16(2);
				var count = table.U16(4);
				table.Require(6, count, 2);
				Spend(count);
				for (var i = 0; i < count && start + i <= 0xFFFF; i++)
				{
					var value = table.U16(6 + (2 * i));
					ranges.Add(start + i, start + i, value, consecutive: false);
				}
			}
			else if (format == 2)
			{
				var count = table.U16(2);
				table.Require(4, count, 6);
				Spend(count);
				for (var i = 0; i < count; i++)
				{
					var record = 4 + (6 * i);
					ranges.Add(table.U16(record), table.U16(record + 2), table.U16(record + 4), consecutive: false);
				}
			}
			else
			{
				throw gpos.Invalid($"has a class definition of format {format}");
			}

			return _classes[offset] = ranges.Build();
		}

		private void Spend(long values)
		{
			_budget -= values;
			if (_budget < 0)
			{
				throw new InvalidDataException("The font's GPOS table has overlapping kerning records.");
			}
		}

		private static int ValueSize(int format) => 2 * BitOperations.PopCount((uint)format & 0xFF);

		/// <summary>The byte offset of the horizontal advance in a value record, or -1 when the record has none.</summary>
		private static int AdvanceAt(int format) => (format & 0x4) == 0 ? -1 : 2 * BitOperations.PopCount((uint)format & 0x3);
	}

	private abstract class PairAdjustment
	{
		public abstract bool TryAdjust(int left, int right, out int value);
	}

	/// <summary>Pairs listed glyph by glyph: the <c>kern</c> table's.</summary>
	private sealed class GlyphPairs(uint[] keys, short[] values) : PairAdjustment
	{
		public override bool TryAdjust(int left, int right, out int value)
		{
			var index = Array.BinarySearch(keys, ((uint)left << 16) | (uint)right);
			value = index >= 0 ? values[index] : 0;
			return index >= 0;
		}
	}

	/// <summary>A format 1 subtable: for each covered first glyph, a set of second glyphs sorted by glyph.</summary>
	private sealed class PairSets(GlyphRanges coverage, int[] starts, int[] counts, ushort[] seconds, short[] values) : PairAdjustment
	{
		public override bool TryAdjust(int left, int right, out int value)
		{
			value = 0;
			var index = coverage.Find(left);
			if (index < 0 || index >= starts.Length)
			{
				return false;
			}

			var found = Array.BinarySearch(seconds, starts[index], counts[index], (ushort)right);
			if (found < 0 || right > 0xFFFF)
			{
				return false;
			}

			value = values[found];
			return true;
		}
	}

	/// <summary>A format 2 subtable: a value for each class of the first glyph and class of the second.</summary>
	private sealed class ClassPairs(GlyphRanges coverage, GlyphRanges class1, GlyphRanges class2, int class1Count, int class2Count, short[] values) : PairAdjustment
	{
		public override bool TryAdjust(int left, int right, out int value)
		{
			value = 0;
			if (coverage.Find(left) < 0)
			{
				return false;
			}

			var first = Math.Max(class1.Find(left), 0);
			var second = Math.Max(class2.Find(right), 0);
			if (first >= class1Count || second >= class2Count)
			{
				return false;
			}

			if (values.Length > 0)
			{
				value = values[(first * class2Count) + second];
			}

			return true;
		}
	}

	/// <summary>
	/// Ranges of glyphs, each with a value: a coverage index that counts up along the range, or a class that holds for
	/// the whole range.
	/// </summary>
	private sealed class GlyphRanges
	{
		private readonly int[] _starts;
		private readonly int[] _ends;
		private readonly int[] _values;
		private readonly bool _consecutive;

		private GlyphRanges(int[] starts, int[] ends, int[] values, bool consecutive)
		{
			_starts = starts;
			_ends = ends;
			_values = values;
			_consecutive = consecutive;
		}

		/// <summary>The value of <paramref name="glyph"/>, or -1 when no range holds it.</summary>
		public int Find(int glyph)
		{
			var lo = 0;
			var hi = _starts.Length - 1;
			while (lo <= hi)
			{
				var mid = (lo + hi) >>> 1;
				if (glyph < _starts[mid])
				{
					hi = mid - 1;
				}
				else if (glyph > _ends[mid])
				{
					lo = mid + 1;
				}
				else
				{
					return _consecutive ? _values[mid] + (glyph - _starts[mid]) : _values[mid];
				}
			}

			return -1;
		}

		public sealed class Builder
		{
			private readonly List<(int Start, int End, int Value)> _ranges = [];
			private bool _consecutive;

			public void Add(int start, int end, int value, bool consecutive)
			{
				_consecutive = consecutive;
				if (start > end)
				{
					return;
				}

				if (_ranges.Count > 0)
				{
					var (lastStart, lastEnd, lastValue) = _ranges[^1];
					var follows = consecutive ? value == lastValue + (start - lastStart) : value == lastValue;
					if (start == lastEnd + 1 && follows)
					{
						_ranges[^1] = (lastStart, end, lastValue);
						return;
					}
				}

				_ranges.Add((start, end, value));
			}

			public GlyphRanges Build()
			{
				// A well-formed table lists its ranges in glyph order. Sorting them keeps the binary search right for
				// one that does not, and an overlapping range then hides part of another.
				_ranges.Sort((a, b) => a.Start.CompareTo(b.Start));
				var starts = new int[_ranges.Count];
				var ends = new int[_ranges.Count];
				var values = new int[_ranges.Count];
				for (var i = 0; i < _ranges.Count; i++)
				{
					(starts[i], ends[i], values[i]) = _ranges[i];
				}

				return new GlyphRanges(starts, ends, values, _consecutive);
			}
		}
	}
}
