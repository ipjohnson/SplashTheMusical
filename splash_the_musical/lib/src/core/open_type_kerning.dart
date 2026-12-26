// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class OpenTypeKerning {
	static const int Latin = 1818326126;
	static const int DefaultScript = 1145457748;
	static const int KernFeature = 1801810542;
	static final OpenTypeKerning None = OpenTypeKerning.of();
	late final List<List<OpenTypeKerningPairAdjustment?>?> _lookups;

	OpenTypeKerning.of() {
		this.initOfOpenTypeKerningPairAdjustmentArrayArray(<List<OpenTypeKerningPairAdjustment?>?>[]);
	}

	OpenTypeKerning.ofOpenTypeKerningPairAdjustmentArrayArray(List<List<OpenTypeKerningPairAdjustment?>?> lookups) {
		this.initOfOpenTypeKerningPairAdjustmentArrayArray(lookups);
	}

	bool get isEmpty {
		return this._lookups.length == 0;
	}

	int kerning(int left, int right) {
		int total = 0;
		List<List<OpenTypeKerningPairAdjustment?>?> t22682_a = this._lookups;
		int t22683_o = 0;
		int t22684_n = this._lookups.length;
		for (int t22685_i = 0; t22685_i < t22684_n; t22685_i++) {
			List<OpenTypeKerningPairAdjustment?> lookup = t22682_a[t22683_o + t22685_i]!;
			{
				List<OpenTypeKerningPairAdjustment?> t22686_a = lookup;
				int t22687_o = 0;
				int t22688_n = lookup.length;
				for (int t22689_i = 0; t22689_i < t22688_n; t22689_i++) {
					OpenTypeKerningPairAdjustment subtable = t22686_a[t22687_o + t22689_i]!;
					{
						Int32List value = Int32List(1);
						if (subtable.tryAdjust(left, right, value)) {
							total += value[0];
							break;
						}
					}
				}
			}
		}
		return total;
	}

	static bool hasKernFeature(FontData gpos) {
		FontData features = gpos.from(gpos.u16(6));
		int count = features.u16(0);
		features.require(2, count, 6);
		for (int i = 0; i < count; i++) {
			if (features.u32(2 + (6 * i)) == 1801810542) {
				return true;
			}
		}
		return false;
	}

	static OpenTypeKerning fromGpos(FontData gpos) {
		SortedSet<int> lookupIndices = OpenTypeKerning.kernLookups(gpos);
		if (lookupIndices.count == 0) {
			return OpenTypeKerning.None;
		}
		OpenTypeKerningGposReader reader = OpenTypeKerningGposReader(gpos.length);
		FontData lookupList = gpos.from(gpos.u16(8));
		int lookupCount = lookupList.u16(0);
		List<List<OpenTypeKerningPairAdjustment?>> lookups = <List<OpenTypeKerningPairAdjustment?>>[];
		SortedSet<int> t22690_q = lookupIndices;
		int t22691_n = t22690_q.count;
		for (int t22692_i = 0; t22692_i < t22691_n; t22692_i++) {
			int index = t22690_q.at(t22692_i);
			{
				if (index >= lookupCount) {
					throw gpos.invalid("names lookup ${index} of ${lookupCount}");
				}
				int lookupOffset = gpos.u16(8) + lookupList.u16(2 + (2 * index));
				FontData lookup = gpos.from(lookupOffset);
				int type = lookup.u16(0);
				int subtableCount = lookup.u16(4);
				lookup.require(6, subtableCount, 2);
				List<OpenTypeKerningPairAdjustment> subtables = <OpenTypeKerningPairAdjustment>[];
				for (int s = 0; s < subtableCount; s++) {
					int offset = lookupOffset + lookup.u16(6 + (2 * s));
					int subtableType = type;
					if (type == 9) {
						FontData extension = gpos.from(offset);
						subtableType = extension.u16(2);
						offset += extension.u32(4);
					}
					if (subtableType == 2) {
						subtables.add(reader.pairAdjustment(gpos, offset));
					}
				}
				if (subtables.length > 0) {
					lookups.add(List<OpenTypeKerningPairAdjustment?>.of(<OpenTypeKerningPairAdjustment?>[...subtables], growable: false));
				}
			}
		}
		return OpenTypeKerning.ofOpenTypeKerningPairAdjustmentArrayArray(List<List<OpenTypeKerningPairAdjustment?>?>.of(<List<OpenTypeKerningPairAdjustment?>?>[...lookups], growable: false));
	}

	static SortedDictionary<(int, int), int> kernTablePairs(FontData kern) {
		SortedDictionary<(int, int), int> pairs = SortedDictionary<(int, int), int>(((int, int) t22693_a, (int, int) t22694_b) {
			int t22695_c = (t22693_a.$1 < t22694_b.$1) ? (-1) : ((t22693_a.$1 > t22694_b.$1) ? 1 : 0);
			if (t22695_c != 0) {
				return t22695_c;
			}
			return (t22693_a.$2 < t22694_b.$2) ? (-1) : ((t22693_a.$2 > t22694_b.$2) ? 1 : 0);
		});
		if (kern.u16(0) != 0) {
			return pairs;
		}
		int offset = 4;
		int budget = kern.length ~/ 6;
		for (int t = kern.u16(2); t > 0; t--) {
			int length = kern.u16(offset + 2);
			int coverage = kern.u16(offset + 4);
			if (((coverage >> 8) == 0) && ((coverage & 7) == 1)) {
				int count = kern.u16(offset + 6);
				kern.require(offset + 14, count, 6);
				budget -= count;
				if (budget < 0) {
					throw kern.invalid("has overlapping subtables");
				}
				for (int p = 0; p < count; p++) {
					int at = (offset + 14) + (6 * p);
					pairs.setItem((kern.u16(at), kern.u16(at + 2)), kern.s16(at + 4));
				}
			}
			offset += length;
		}
		return pairs;
	}

	static OpenTypeKerning fromKernTable(FontData kern) {
		SortedDictionary<(int, int), int> pairs = OpenTypeKerning.kernTablePairs(kern);
		if (pairs.count == 0) {
			return OpenTypeKerning.None;
		}
		Uint32List keys = Uint32List(pairs.count);
		Int32List values = Int32List(pairs.count);
		int i = 0;
		SortedDictionary<(int, int), int> t22698_d = pairs;
		int t22699_n = t22698_d.count;
		for (int t22700_i = 0; t22700_i < t22699_n; t22700_i++) {
			(int, int) t22696_k = t22698_d.keyAt(t22700_i);
			int t22697_v = t22698_d.valueAt(t22700_i);
			{
				keys[i] = (((t22696_k.$1.toUnsigned(32)) << 16).toUnsigned(32)) | (t22696_k.$2.toUnsigned(32));
				values[i] = t22697_v.toSigned(16);
				i++;
			}
		}
		return OpenTypeKerning.ofOpenTypeKerningPairAdjustmentArrayArray(<List<OpenTypeKerningPairAdjustment?>?>[<OpenTypeKerningPairAdjustment?>[OpenTypeKerningGlyphPairs(keys, values)]]);
	}

	static SortedSet<int> kernLookups(FontData gpos) {
		SortedSet<int> result = SortedSet<int>((int t22701_a, int t22702_b) => (t22701_a < t22702_b) ? (-1) : ((t22701_a > t22702_b) ? 1 : 0));
		FontData scripts = gpos.from(gpos.u16(4));
		int scriptCount = scripts.u16(0);
		scripts.require(2, scriptCount, 6);
		int script = -1;
		for (int i = 0; i < scriptCount; i++) {
			int tag = scripts.u32(2 + (6 * i));
			if ((tag == 1818326126) || ((tag == 1145457748) && (script < 0))) {
				script = scripts.u16((2 + (6 * i)) + 4);
			}
		}
		if (script < 0) {
			return result;
		}
		FontData scriptTable = scripts.from(script);
		int langSysOffset = scriptTable.u16(0);
		if (langSysOffset == 0) {
			return result;
		}
		FontData langSys = scriptTable.from(langSysOffset);
		FontData features = gpos.from(gpos.u16(6));
		int featureCount = features.u16(0);
		int required_ = langSys.u16(2);
		int indexCount = langSys.u16(4);
		langSys.require(6, indexCount, 2);
		for (int i = -1; i < indexCount; i++) {
			int feature = (i < 0) ? required_ : langSys.u16(6 + (2 * i));
			if ((feature == 65535) && (i < 0)) {
				continue;
			}
			if (feature >= featureCount) {
				throw gpos.invalid("names feature ${feature} of ${featureCount}");
			}
			if (features.u32(2 + (6 * feature)) != 1801810542) {
				continue;
			}
			FontData table = features.from(features.u16((2 + (6 * feature)) + 4));
			int lookupCount = table.u16(2);
			table.require(4, lookupCount, 2);
			for (int l = 0; l < lookupCount; l++) {
				result.add(table.u16(4 + (2 * l)));
			}
		}
		return result;
	}

	void initOfOpenTypeKerningPairAdjustmentArrayArray(List<List<OpenTypeKerningPairAdjustment?>?> lookups) {
		this._lookups = lookups;
	}
}
