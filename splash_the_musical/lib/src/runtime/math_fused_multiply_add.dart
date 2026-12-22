// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set

import 'dart:math' as math;
import 'dart:typed_data';

import 'math_scale_b.dart';

abstract final class MathFusedMultiplyAdd {

	static double fusedMultiplyAdd(double x, double y, double z) {
		if ((((x == 0.0) || (y == 0.0)) || (!x.isFinite)) || (!y.isFinite)) {
			return (x * y) + z;
		}
		if (!z.isFinite) {
			return z;
		}
		if (z == 0.0) {
			return x * y;
		}
		Int32List ex = Int32List(1);
		int mx = MathFusedMultiplyAdd.significand(x, ex);
		Int32List ey = Int32List(1);
		int my = MathFusedMultiplyAdd.significand(y, ey);
		Int32List ez = Int32List(1);
		int mz = MathFusedMultiplyAdd.significand(z, ez);
		int x1 = mx >> 31;
		int x0 = mx & 2147483647;
		int y1 = my >> 31;
		int y0 = my & 2147483647;
		int middle = (x0 * y1) + (x1 * y0);
		int low = (x0 * y0) + ((middle & 2147483647) << 31);
		int high = ((x1 * y1) + (middle >> 31)) + (low >> 62);
		low = low & 4611686018427387903;
		int e = ex[0] + ey[0];
		int zHigh;
		int zLow;
		int d = ez[0] - e;
		if (d >= 62) {
			zHigh = mz;
			zLow = 0;
			e = ez[0] - 62;
			int count = d - 62;
			if (count >= 124) {
				high = 0;
				low = 1;
			} else if (count >= 62) {
				int below = count - 62;
				bool lost = (low != 0) || ((high & ((1 << (below & 63)) - 1)) != 0);
				low = (high >> (below & 63)) | (lost ? 1 : 0);
				high = 0;
			} else if (count > 0) {
				bool lost = (low & ((1 << (count & 63)) - 1)) != 0;
				low = ((low >> (count & 63)) | ((high & ((1 << (count & 63)) - 1)) << ((62 - count) & 63))) | (lost ? 1 : 0);
				high = high >> (count & 63);
			}
		} else if (d > 0) {
			zHigh = mz >> ((62 - d) & 63);
			zLow = (mz & ((1 << ((62 - d) & 63)) - 1)) << (d & 63);
		} else {
			zHigh = 0;
			int count = -d;
			zLow = (count >= 62) ? 1 : ((mz >> (count & 63)) | (((mz & ((1 << (count & 63)) - 1)) != 0) ? 1 : 0));
		}
		bool negative = (x < 0.0) != (y < 0.0);
		if (negative == (z < 0.0)) {
			low += zLow;
			high += zHigh + (low >> 62);
			low = low & 4611686018427387903;
		} else {
			low -= zLow;
			high -= zHigh;
			if (low < 0) {
				low += 4611686018427387904;
				high--;
			}
			if (high < 0) {
				high = -high;
				low = -low;
				if (low < 0) {
					low += 4611686018427387904;
					high--;
				}
				negative = !negative;
			}
		}
		if ((high == 0) && (low == 0)) {
			return (x * y) + z;
		}
		int length = (high != 0) ? (62 + MathFusedMultiplyAdd.bitLength(high)) : MathFusedMultiplyAdd.bitLength(low);
		int top;
		if (length <= 63) {
			top = ((high << 62) | low) << ((63 - length) & 63);
		} else {
			int shift = length - 63;
			int lost = low & ((1 << (shift & 63)) - 1);
			top = ((high << ((62 - shift) & 63)) | (low >> (shift & 63))) | ((lost != 0) ? 1 : 0);
		}
		int exponent = (e + length) - 63;
		double result = top.toDouble();
		if (exponent < (-1085)) {
			result = (((top >> 10) | (((top & 1023) != 0) ? 1 : 0)) << 10).toDouble();
		} else if (((exponent == (-1085)) && (result != 9.223372036854776E+18)) && ((top & 2047) != 0)) {
			result = (((top >> 1) | (top & 1)) | 4611686018427387904).toDouble();
			result = (2.0 * result) - 9.223372036854776E+18;
		}
		return MathScaleB.scaleB(negative ? (-result) : result, exponent);
	}

	static int significand(double value, Int32List exponent) {
		double a = value.abs();
		exponent[0] = 0;
		if (a < 7.458340731200207E-155) {
			a *= 1.3407807929942597E+154;
			exponent[0] = -512;
		}
		int step = 512;
		double up = 1.3407807929942597E+154;
		double down = 7.458340731200207E-155;
		while (step > 0) {
			if ((a * up) < 18014398509481984.0) {
				a *= up;
				exponent[0] -= step;
			} else if ((a * down) >= 9007199254740992.0) {
				a *= down;
				exponent[0] += step;
			}
			step >>= 1;
			up = math.sqrt(up);
			down = math.sqrt(down);
		}
		return a.toInt();
	}

	static int bitLength(int value) {
		int length = 0;
		int width = 32;
		while (width > 0) {
			if (value >= (1 << (width & 63))) {
				value = value >> (width & 63);
				length += width;
			}
			width >>= 1;
		}
		return length + (value.toSigned(32));
	}
}
