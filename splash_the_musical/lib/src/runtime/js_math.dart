// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set

import 'dart:math' as math;
import 'dart:typed_data';

import 'bit_converter.dart';
import 'math_fused_multiply_add.dart';
import 'math_round.dart';
import 'math_scale_b.dart';
import 'stack_arena.dart';

abstract final class JsMath {
	static final Float64List AtanHi = Float64List.fromList([0.4636476090008061, 0.7853981633974483, 0.982793723247329, 1.5707963267948966]);
	static final Float64List AtanLo = Float64List.fromList([2.2698777452961687E-17, 3.061616997868383E-17, 1.3903311031230998E-17, 6.123233995736766E-17]);
	static final Float64List AT = Float64List.fromList([0.3333333333333293, -0.19999999999876483, 0.14285714272503466, -0.11111110405462356, 0.09090887133436507, -0.0769187620504483, 0.06661073137387531, -0.058335701337905735, 0.049768779946159324, -0.036531572744216916, 0.016285820115365782]);
	static final Int32List NPiOver2High = Int32List.fromList([1073291771, 1074340347, 1074977148, 1075388923, 1075800698, 1076025724, 1076231611, 1076437499, 1076643386, 1076849274, 1076971356, 1077074300, 1077177244, 1077280187, 1077383131, 1077486075, 1077589019, 1077691962, 1077794906, 1077897850, 1077968460, 1078019932, 1078071404, 1078122876, 1078174348, 1078225820, 1078277292, 1078328763, 1078380235, 1078431707, 1078483179, 1078534651]);
	static final Int32List TwoOverPi = Int32List.fromList([10680707, 7228996, 1387004, 2578385, 16069853, 12639074, 9804092, 4427841, 16666979, 11263675, 12935607, 2387514, 4345298, 14681673, 3074569, 13734428, 16653803, 1880361, 10960616, 8533493, 3062596, 8710556, 7349940, 6258241, 3772886, 3769171, 3798172, 8675211, 12450088, 3874808, 9961438, 366607, 15675153, 9132554, 7151469, 3571407, 2607881, 12013382, 4155038, 6285869, 7677882, 13102053, 15825725, 473591, 9065106, 15363067, 6271263, 9264392, 5636912, 4652155, 7056368, 13614112, 10155062, 1944035, 9527646, 15080200, 6658437, 6231200, 6832269, 16767104, 5075751, 3212806, 1398474, 7579849, 6349435, 12618859]);
	static final Float64List PiOver2Pieces = Float64List.fromList([1.570796251296997, 7.549789415861596E-08, 5.390302529957765E-15, 3.282003415807913E-22, 1.270655753080676E-29, 1.2293330898111133E-36, 2.7337005381646456E-44, 2.1674168387780482E-51]);
	static final Float64List TanT = Float64List.fromList([0.3333333333333341, 0.13333333333320124, 0.05396825397622605, 0.021869488294859542, 0.0088632398235993, 0.0035920791075913124, 0.0014562094543252903, 0.0005880412408202641, 0.0002464631348184699, 7.817944429395571E-05, 7.140724913826082E-05, -1.8558637485527546E-05, 2.590730518636337E-05]);
	static final Float64List HalfPiParts = Float64List.fromList([1.5707963267948966, 6.123233995736766E-17, -1.4973849048591698E-33, 5.562271104316826E-50]);
	static final Float64List InverseFactorials = Float64List.fromList([1.0, 0.0, 1.0, 0.0, 0.5, 0.0, 0.16666666666666666, 9.25185853854297E-18, 0.041666666666666664, 2.3129646346357427E-18, 0.008333333333333333, 1.1564823173178714E-19, 0.001388888888888889, -5.300543954373577E-20, 0.0001984126984126984, 1.7209558293420705E-22, 2.48015873015873E-05, 2.1511947866775882E-23, 2.7557319223985893E-06, -1.858393274046472E-22, 2.755731922398589E-07, 2.3767714622250297E-23, 2.505210838544172E-08, -1.448814070935912E-24, 2.08767569878681E-09, -1.20734505911326E-25, 1.6059043836821613E-10, 1.2585294588752098E-26, 1.1470745597729725E-11, 2.0655512752830745E-28, 7.647163731819816E-13, 7.03872877733453E-30, 4.779477332387385E-14, 4.399205485834081E-31, 2.8114572543455206E-15, 1.6508842730861433E-31, 1.5619206968586225E-16, 1.1910679660273754E-32, 8.22063524662433E-18, 2.2141894119604265E-34, 4.110317623312165E-19, 1.4412973378659527E-36, 1.9572941063391263E-20, -1.3643503830087908E-36, 8.896791392450574E-22, -7.911402614872376E-38, 3.868170170630684E-23, -8.843177655482344E-40, 1.6117375710961184E-24, -3.6846573564509766E-41, 6.446950284384474E-26, -1.9330404233703465E-42, 2.4795962632247976E-27, -1.2953730964765229E-43, 9.183689863795546E-29, 1.4303150396787322E-45, 3.279889237069838E-30, 1.5117542744029879E-46, 1.1309962886447716E-31, 1.0498015412959506E-47, 3.7699876288159054E-33, 2.5870347832750324E-49]);
	static final Float64List SineTail = Float64List.fromList([-0.0001984126984126984, 2.7557319223985893E-06, -2.505210838544172E-08, 1.6059043836821613E-10, -7.647163731819816E-13, 2.8114572543455206E-15, -8.22063524662433E-18, 1.9572941063391263E-20, -3.868170170630684E-23, 6.446950284384474E-26, -9.183689863795546E-29, 1.1309962886447716E-31]);
	static final Float64List CosineTail = Float64List.fromList([-0.001388888888888889, 2.48015873015873E-05, -2.755731922398589E-07, 2.08767569878681E-09, -1.1470745597729725E-11, 4.779477332387385E-14, -1.5619206968586225E-16, 4.110317623312165E-19, -8.896791392450574E-22, 1.6117375710961184E-24, -2.4795962632247976E-27, 3.279889237069838E-30, -3.7699876288159054E-33]);

	static double fma(double a, double b, double c) {
		return MathFusedMultiplyAdd.fusedMultiplyAdd(a, b, c);
	}

	static double round(double value) {
		if (!value.isFinite) {
			return value;
		}
		double floor = value.floorToDouble();
		return ((value - floor) >= 0.5) ? (floor + 1.0) : floor;
	}

	static double hypot(double x, double y) {
		double a = x.abs();
		double b = y.abs();
		double max = math.max(a, b);
		if ((a == double.infinity) || (b == double.infinity)) {
			return double.infinity;
		}
		if (a.isNaN || b.isNaN) {
			return double.nan;
		}
		if (max == 0.0) {
			return 0.0;
		}
		double sum = 0.0;
		double compensation = 0.0;
		for (int i = 0; i < 2; i++) {
			double value = (i == 0) ? a : b;
			double n = value / max;
			double summand = (n * n) - compensation;
			double preliminary = sum + summand;
			compensation = (preliminary - sum) - summand;
			sum = preliminary;
		}
		return math.sqrt(sum) * max;
	}

	static double acosP(double z) {
		double pS0 = 0.16666666666666666;
		double pS1 = -0.3255658186224009;
		double pS2 = 0.20121253213486293;
		double pS3 = -0.04005553450067941;
		double pS4 = 0.0007915349942898145;
		double pS5 = 3.479331075960212E-05;
		return z * JsMath.fma(z, JsMath.fma(z, JsMath.fma(z, JsMath.fma(z, JsMath.fma(z, 3.479331075960212E-05, 0.0007915349942898145), -0.04005553450067941), 0.20121253213486293), -0.3255658186224009), 0.16666666666666666);
	}

	static double acosQ(double z) {
		double qS1 = -2.403394911734414;
		double qS2 = 2.0209457602335057;
		double qS3 = -0.6882839716054533;
		double qS4 = 0.07703815055590194;
		return JsMath.fma(z, JsMath.fma(z, JsMath.fma(z, JsMath.fma(z, 0.07703815055590194, -0.6882839716054533), 2.0209457602335057), -2.403394911734414), 1.0);
	}

	static double acos(double x) {
		int hx = JsMath.high(x);
		int ix = hx & 2147483647;
		if (ix >= 1072693248) {
			if (((ix - 1072693248) | (JsMath.low(x).toSigned(32))) == 0) {
				return (hx > 0) ? 0.0 : 3.141592653589793;
			}
			return double.nan;
		}
		if (ix < 1071644672) {
			if (ix <= 1012924416) {
				return 1.5707963267948966;
			}
			double z = x * x;
			double r = JsMath.acosP(z) / JsMath.acosQ(z);
			return 1.5707963267948966 - (x - JsMath.fma(-x, r, 6.123233995736766E-17));
		}
		if (hx < 0) {
			double z = (1.0 + x) * 0.5;
			double s = math.sqrt(z);
			double r = JsMath.acosP(z) / JsMath.acosQ(z);
			double w = JsMath.fma(r, s, -6.123233995736766E-17);
			return JsMath.fma(-2.0, s + w, 3.141592653589793);
		} else {
			double z = (1.0 - x) * 0.5;
			double s = math.sqrt(z);
			double df = JsMath.withLow(s, 0);
			double c = JsMath.fma(-df, df, z) / (s + df);
			double r = JsMath.acosP(z) / JsMath.acosQ(z);
			double w = JsMath.fma(r, s, c);
			return 2.0 * (df + w);
		}
	}

	static double atan(double x) {
		int hx = JsMath.high(x);
		int ix = hx & 2147483647;
		int id;
		if (ix >= 1141899264) {
			if (x.isNaN) {
				return x + x;
			}
			return (hx > 0) ? (JsMath.AtanHi[3] + JsMath.AtanLo[3]) : ((-JsMath.AtanHi[3]) - JsMath.AtanLo[3]);
		}
		if (ix < 1071382528) {
			if (ix < 1044381696) {
				return x;
			}
			id = -1;
		} else {
			x = x.abs();
			if (ix < 1072889856) {
				if (ix < 1072037888) {
					id = 0;
					x = JsMath.fma(2.0, x, -1.0) / (2.0 + x);
				} else {
					id = 1;
					x = (x - 1.0) / (x + 1.0);
				}
			} else if (ix < 1073971200) {
				id = 2;
				x = (x - 1.5) / JsMath.fma(1.5, x, 1.0);
			} else {
				id = 3;
				x = (-1.0) / x;
			}
		}
		double z = x * x;
		double w = z * z;
		double s1 = z * JsMath.fma(w, JsMath.fma(w, JsMath.fma(w, JsMath.fma(w, JsMath.fma(w, JsMath.AT[10], JsMath.AT[8]), JsMath.AT[6]), JsMath.AT[4]), JsMath.AT[2]), JsMath.AT[0]);
		double s2 = w * JsMath.fma(w, JsMath.fma(w, JsMath.fma(w, JsMath.fma(w, JsMath.AT[9], JsMath.AT[7]), JsMath.AT[5]), JsMath.AT[3]), JsMath.AT[1]);
		if (id < 0) {
			return JsMath.fma(-x, s1 + s2, x);
		}
		z = JsMath.AtanHi[id] - (JsMath.fma(x, s1 + s2, -JsMath.AtanLo[id]) - x);
		return (hx < 0) ? (-z) : z;
	}

	static double atan2(double y, double x) {
		double tiny = 1E-300;
		if (x.isNaN || y.isNaN) {
			return x + y;
		}
		int hx = JsMath.high(x);
		int ix = hx & 2147483647;
		int lx = JsMath.low(x);
		int hy = JsMath.high(y);
		int iy = hy & 2147483647;
		int ly = JsMath.low(y);
		if ((((hx - 1072693248).toSigned(32)) | (lx.toSigned(32))) == 0) {
			return JsMath.atan(y);
		}
		int m = ((hy >> 31) & 1) | ((hx >> 30) & 2);
		if ((iy | (ly.toSigned(32))) == 0) {
			if ((m == 0) || (m == 1)) {
				return y;
			} else if (m == 2) {
				return 3.141592653589793;
			} else {
				return -3.141592653589793;
			}
		}
		if ((ix | (lx.toSigned(32))) == 0) {
			return (hy < 0) ? (-1.5707963267948966) : 1.5707963267948966;
		}
		if (ix == 2146435072) {
			if (iy == 2146435072) {
				int t22095_s;
				return ((t22095_s = m) == 0) ? 0.7853981633974483 : ((t22095_s == 1) ? (-0.7853981633974483) : ((t22095_s == 2) ? 2.356194490192345 : (-2.356194490192345)));
			}
			int t22096_s;
			return ((t22096_s = m) == 0) ? 0.0 : ((t22096_s == 1) ? (-0.0) : ((t22096_s == 2) ? 3.141592653589793 : (-3.141592653589793)));
		}
		if (iy == 2146435072) {
			return (hy < 0) ? (-1.5707963267948966) : 1.5707963267948966;
		}
		int k = (iy - ix) >> 20;
		double z;
		if (k > 60) {
			z = 1.5707963267948966;
			m &= 1;
		} else if ((hx < 0) && (k < (-60))) {
			z = 0.0;
		} else {
			z = JsMath.atan((y / x).abs());
		}
		int t22097_s;
		return ((t22097_s = m) == 0) ? z : ((t22097_s == 1) ? (-z) : ((t22097_s == 2) ? (3.141592653589793 - (z - 1.2246467991473532E-16)) : ((z - 1.2246467991473532E-16) - 3.141592653589793)));
	}

	static double log(double x) {
		double ln2Hi = 0.6931471803691238;
		double ln2Lo = 1.9082149292705877E-10;
		double two54 = 18014398509481984.0;
		double lg1 = 0.6666666666666735;
		double lg2 = 0.3999999999940942;
		double lg3 = 0.2857142874366239;
		double lg4 = 0.22222198432149784;
		double lg5 = 0.1818357216161805;
		double lg6 = 0.15313837699209373;
		double lg7 = 0.14798198605116586;
		int hx = JsMath.high(x);
		int lx = JsMath.low(x);
		int k = 0;
		if (hx < 1048576) {
			if (((hx & 2147483647) | (lx.toSigned(32))) == 0) {
				return double.negativeInfinity;
			}
			if (hx < 0) {
				return double.nan;
			}
			k -= 54;
			x *= 18014398509481984.0;
			hx = JsMath.high(x);
		}
		if (hx >= 2146435072) {
			return x + x;
		}
		k += (hx >> 20) - 1023;
		hx &= 1048575;
		int i = (hx + 614244) & 1048576;
		x = JsMath.withHigh(x, hx | (i ^ 1072693248));
		k += i >> 20;
		double f = x - 1.0;
		double dk;
		if ((1048575 & (2 + hx)) < 3) {
			if (f == 0.0) {
				if (k == 0) {
					return 0.0;
				}
				dk = k.toDouble();
				return JsMath.fma(dk, 0.6931471803691238, dk * 1.9082149292705877E-10);
			}
			double r0 = (f * f) * JsMath.fma(-0.3333333333333333, f, 0.5);
			if (k == 0) {
				return f - r0;
			}
			dk = k.toDouble();
			return JsMath.fma(dk, 0.6931471803691238, -(JsMath.fma(-dk, 1.9082149292705877E-10, r0) - f));
		}
		double s = f / (2.0 + f);
		dk = k.toDouble();
		double z = s * s;
		i = hx - 398458;
		double w = z * z;
		int j = 440401 - hx;
		double t1 = w * JsMath.fma(w, JsMath.fma(w, 0.15313837699209373, 0.22222198432149784), 0.3999999999940942);
		double t2 = z * JsMath.fma(w, JsMath.fma(w, JsMath.fma(w, 0.14798198605116586, 0.1818357216161805), 0.2857142874366239), 0.6666666666666735);
		i |= j;
		double r = t2 + t1;
		if (i > 0) {
			double hfsq = (0.5 * f) * f;
			if (k == 0) {
				return f - JsMath.fma(-s, hfsq + r, hfsq);
			}
			return JsMath.fma(dk, 0.6931471803691238, -((hfsq - JsMath.fma(s, hfsq + r, dk * 1.9082149292705877E-10)) - f));
		}
		if (k == 0) {
			return JsMath.fma(-s, f - r, f);
		}
		return JsMath.fma(dk, 0.6931471803691238, -(JsMath.fma(s, f - r, -(dk * 1.9082149292705877E-10)) - f));
	}

	static double pow(double x, double y) {
		double two53 = 9007199254740992.0;
		double huge = 1E+300;
		double tiny = 1E-300;
		double l1 = 0.5999999999999946;
		double l2 = 0.4285714285785502;
		double l3 = 0.33333332981837743;
		double l4 = 0.272728123808534;
		double l5 = 0.23066074577556175;
		double l6 = 0.20697501780033842;
		double p1 = 0.16666666666666602;
		double p2 = -0.0027777777777015593;
		double p3 = 6.613756321437934E-05;
		double p4 = -1.6533902205465252E-06;
		double p5 = 4.1381367970572385E-08;
		double lg2 = 0.6931471805599453;
		double lg2H = 0.6931471824645996;
		double lg2L = -1.904654299957768E-09;
		double ovt = 8.008566259537294E-17;
		double cp = 0.9617966939259756;
		double cpH = 0.9617967009544373;
		double cpL = -7.028461650952758E-09;
		double ivln2 = 1.4426950408889634;
		double ivln2H = 1.4426950216293335;
		double ivln2L = 1.9259629911266175E-08;
		if (y.isNaN || (y.isInfinite && ((x == 1.0) || (x == (-1.0))))) {
			return double.nan;
		}
		int hx = JsMath.high(x);
		int lx = JsMath.low(x);
		int hy = JsMath.high(y);
		int ly = JsMath.low(y);
		int ix = hx & 2147483647;
		int iy = hy & 2147483647;
		if ((iy | (ly.toSigned(32))) == 0) {
			return 1.0;
		}
		if ((((ix > 2146435072) || ((ix == 2146435072) && (lx != 0))) || (iy > 2146435072)) || ((iy == 2146435072) && (ly != 0))) {
			return x + y;
		}
		int yIsInt = 0;
		int j;
		int k;
		if (hx < 0) {
			if (iy >= 1128267776) {
				yIsInt = 2;
			} else if (iy >= 1072693248) {
				k = (iy >> 20) - 1023;
				if (k > 20) {
					int jl = ly >> ((52 - k) & 31);
					if (((jl << ((52 - k) & 31)).toUnsigned(32)) == ly) {
						yIsInt = 2 - ((jl & 1).toSigned(32));
					}
				} else if (ly == 0) {
					j = iy >> (20 - k);
					if ((j << (20 - k)) == iy) {
						yIsInt = 2 - (j & 1);
					}
				}
			}
		}
		if (ly == 0) {
			if (iy == 2146435072) {
				if (((ix - 1072693248) | (lx.toSigned(32))) == 0) {
					return y - y;
				}
				if (ix >= 1072693248) {
					return (hy >= 0) ? y : 0.0;
				}
				return (hy < 0) ? (-y) : 0.0;
			}
			if (iy == 1072693248) {
				return (hy < 0) ? (1.0 / x) : x;
			}
			if (hy == 1073741824) {
				return x * x;
			}
			if ((hy == 1071644672) && (hx >= 0)) {
				return math.sqrt(x);
			}
		}
		double ax = x.abs();
		double z;
		if ((lx == 0) && (((ix == 2146435072) || (ix == 0)) || (ix == 1072693248))) {
			z = ax;
			if (hy < 0) {
				z = 1.0 / z;
			}
			if (hx < 0) {
				if (((ix - 1072693248) | yIsInt) == 0) {
					z = double.nan;
				} else if (yIsInt == 1) {
					z = -z;
				}
			}
			return z;
		}
		int n = (hx >> 31) + 1;
		if ((n | yIsInt) == 0) {
			return double.nan;
		}
		double s = 1.0;
		if ((n | (yIsInt - 1)) == 0) {
			s = -1.0;
		}
		double t;
		double t1;
		double t2;
		double u;
		double v;
		double w;
		if (iy > 1105199104) {
			if (iy > 1139802112) {
				if (ix <= 1072693247) {
					return (hy < 0) ? double.infinity : 0.0;
				}
				if (ix >= 1072693248) {
					return (hy > 0) ? double.infinity : 0.0;
				}
			}
			if (ix < 1072693247) {
				return (hy < 0) ? ((s * 1E+300) * 1E+300) : ((s * 1E-300) * 1E-300);
			}
			if (ix > 1072693248) {
				return (hy > 0) ? ((s * 1E+300) * 1E+300) : ((s * 1E-300) * 1E-300);
			}
			t = ax - 1.0;
			w = (t * t) * JsMath.fma(-t, JsMath.fma(-t, 0.25, 0.3333333333333333), 0.5);
			u = 1.4426950216293335 * t;
			v = JsMath.fma(t, 1.9259629911266175E-08, -(w * 1.4426950408889634));
			t1 = JsMath.withLow(u + v, 0);
			t2 = v - (t1 - u);
		} else {
			n = 0;
			if (ix < 1048576) {
				ax *= 9007199254740992.0;
				n -= 53;
				ix = JsMath.high(ax);
			}
			n += (ix >> 20) - 1023;
			j = ix & 1048575;
			ix = j | 1072693248;
			if (j <= 235662) {
				k = 0;
			} else if (j < 767610) {
				k = 1;
			} else {
				k = 0;
				n += 1;
				ix -= 1048576;
			}
			ax = JsMath.withHigh(ax, ix);
			double bp = (k == 0) ? 1.0 : 1.5;
			double dpH = (k == 0) ? 0.0 : 0.5849624872207642;
			double dpL = (k == 0) ? 0.0 : 1.350039202129749E-08;
			u = ax - bp;
			v = 1.0 / (ax + bp);
			double ss = u * v;
			double sH = JsMath.withLow(ss, 0);
			double tH = JsMath.fromWords((((ix >> 1) | 536870912) + 524288) + (k << 18), 0);
			double tL = ax - (tH - bp);
			double sL = v * JsMath.fma(-sH, tL, JsMath.fma(-sH, tH, u));
			double s2 = ss * ss;
			double r = (s2 * s2) * JsMath.fma(s2, JsMath.fma(s2, JsMath.fma(s2, JsMath.fma(s2, JsMath.fma(s2, 0.20697501780033842, 0.23066074577556175), 0.272728123808534), 0.33333332981837743), 0.4285714285785502), 0.5999999999999946);
			r = JsMath.fma(sL, sH + ss, r);
			s2 = sH * sH;
			tH = JsMath.withLow((3.0 + s2) + r, 0);
			tL = r - ((tH - 3.0) - s2);
			u = sH * tH;
			v = JsMath.fma(sL, tH, tL * ss);
			double pH0 = JsMath.withLow(u + v, 0);
			double pL0 = v - (pH0 - u);
			double zH = 0.9617967009544373 * pH0;
			double zL = JsMath.fma(-7.028461650952758E-09, pH0, pL0 * 0.9617966939259756) + dpL;
			t = n.toDouble();
			t1 = JsMath.withLow(((zH + zL) + dpH) + t, 0);
			t2 = zL - (((t1 - t) - dpH) - zH);
		}
		double y1 = JsMath.withLow(y, 0);
		double pL = JsMath.fma(y - y1, t1, y * t2);
		double pH = y1 * t1;
		z = pL + pH;
		j = JsMath.high(z);
		int i = JsMath.low(z).toSigned(32);
		if (j >= 1083179008) {
			if ((((j - 1083179008) | i) != 0) || ((pL + 8.008566259537294E-17) > (z - pH))) {
				return (s * 1E+300) * 1E+300;
			}
		} else if ((j & 2147483647) >= 1083231232) {
			if ((((j - (-1064252416)) | i) != 0) || (pL <= (z - pH))) {
				return (s * 1E-300) * 1E-300;
			}
		}
		i = j & 2147483647;
		k = (i >> 20) - 1023;
		n = 0;
		if (i > 1071644672) {
			n = j + (1048576 >> (k + 1));
			k = ((n & 2147483647) >> 20) - 1023;
			t = JsMath.fromWords(n & (~(1048575 >> k)), 0);
			n = ((n & 1048575) | 1048576) >> (20 - k);
			if (j < 0) {
				n = -n;
			}
			pH -= t;
		}
		t = JsMath.withLow(pL + pH, 0);
		u = t * 0.6931471824645996;
		v = JsMath.fma(pL - (t - pH), 0.6931471805599453, t * (-1.904654299957768E-09));
		z = u + v;
		w = v - (z - u);
		t = z * z;
		t1 = JsMath.fma(-t, JsMath.fma(t, JsMath.fma(t, JsMath.fma(t, JsMath.fma(t, 4.1381367970572385E-08, -1.6533902205465252E-06), 6.613756321437934E-05), -0.0027777777777015593), 0.16666666666666602), z);
		double r1 = (z * t1) / ((t1 - 2.0) - JsMath.fma(z, w, w));
		z = 1.0 - (r1 - z);
		j = JsMath.high(z) + (n << 20);
		return ((j >> 20) <= 0) ? (s * MathScaleB.scaleB(z, n)) : (s * JsMath.withHigh(z, j));
	}

	static double sin(double x) {
		int ix = JsMath.high(x) & 2147483647;
		if (ix <= 1072243195) {
			return JsMath.kernelSin(x, 0.0, 0);
		}
		if (ix >= 2146435072) {
			return double.nan;
		}
		Float64List y0 = Float64List(1);
		Float64List y1 = Float64List(1);
		int n = JsMath.remPio2(x, y0, y1);
		int t22098_s;
		return ((t22098_s = n & 3) == 0) ? JsMath.kernelSin(y0[0], y1[0], 1) : ((t22098_s == 1) ? JsMath.kernelCos(y0[0], y1[0]) : ((t22098_s == 2) ? (-JsMath.kernelSin(y0[0], y1[0], 1)) : (-JsMath.kernelCos(y0[0], y1[0]))));
	}

	static double cos(double x) {
		int ix = JsMath.high(x) & 2147483647;
		if (ix <= 1072243195) {
			return JsMath.kernelCos(x, 0.0);
		}
		if (ix >= 2146435072) {
			return double.nan;
		}
		Float64List y0 = Float64List(1);
		Float64List y1 = Float64List(1);
		int n = JsMath.remPio2(x, y0, y1);
		int t22099_s;
		return ((t22099_s = n & 3) == 0) ? JsMath.kernelCos(y0[0], y1[0]) : ((t22099_s == 1) ? (-JsMath.kernelSin(y0[0], y1[0], 1)) : ((t22099_s == 2) ? (-JsMath.kernelCos(y0[0], y1[0])) : JsMath.kernelSin(y0[0], y1[0], 1)));
	}

	static double kernelSin(double x, double y, int iy) {
		double s1 = -0.16666666666666632;
		double s2 = 0.00833333333332249;
		double s3 = -0.0001984126982985795;
		double s4 = 2.7557313707070068E-06;
		double s5 = -2.5050760253406863E-08;
		double s6 = 1.58969099521155E-10;
		int ix = JsMath.high(x) & 2147483647;
		if ((ix < 1044381696) && ((x.toInt()) == 0)) {
			return x;
		}
		double z = x * x;
		double v = z * x;
		double r = JsMath.fma(z, JsMath.fma(z, JsMath.fma(z, JsMath.fma(z, 1.58969099521155E-10, -2.5050760253406863E-08), 2.7557313707070068E-06), -0.0001984126982985795), 0.00833333333332249);
		return (iy == 0) ? JsMath.fma(v, JsMath.fma(z, r, -0.16666666666666632), x) : (x - JsMath.fma(-v, -0.16666666666666632, JsMath.fma(z, JsMath.fma(0.5, y, -(v * r)), -y)));
	}

	static double kernelCos(double x, double y) {
		double c1 = 0.0416666666666666;
		double c2 = -0.001388888888887411;
		double c3 = 2.480158728947673E-05;
		double c4 = -2.7557314351390663E-07;
		double c5 = 2.087572321298175E-09;
		double c6 = -1.1359647557788195E-11;
		int ix = JsMath.high(x) & 2147483647;
		if ((ix < 1044381696) && ((x.toInt()) == 0)) {
			return 1.0;
		}
		double z = x * x;
		double r = z * JsMath.fma(z, JsMath.fma(z, JsMath.fma(z, JsMath.fma(z, JsMath.fma(z, -1.1359647557788195E-11, 2.087572321298175E-09), -2.7557314351390663E-07), 2.480158728947673E-05), -0.001388888888887411), 0.0416666666666666);
		if (ix < 1070805811) {
			return 1.0 - JsMath.fma(0.5, z, -JsMath.fma(z, r, -(x * y)));
		}
		double qx = (ix > 1072234496) ? 0.28125 : JsMath.fromWords(ix - 2097152, 0);
		double hz = JsMath.fma(0.5, z, -qx);
		double a = 1.0 - qx;
		return a - (hz - JsMath.fma(z, r, -(x * y)));
	}

	static int remPio2(double x, Float64List y0, Float64List y1) {
		double invpio2 = 0.6366197723675814;
		double pio2_1 = 1.5707963267341256;
		double pio2_1t = 6.077100506506192E-11;
		double pio2_2 = 6.077100506303966E-11;
		double pio2_2t = 2.0222662487959506E-21;
		double pio2_3 = 2.0222662487111665E-21;
		double pio2_3t = 8.4784276603689E-32;
		int hx = JsMath.high(x);
		int ix = hx & 2147483647;
		if (ix < 1073928572) {
			double z;
			if (hx > 0) {
				z = x - 1.5707963267341256;
				if (ix != 1073291771) {
					y0[0] = z - 6.077100506506192E-11;
					y1[0] = (z - y0[0]) - 6.077100506506192E-11;
				} else {
					z -= 6.077100506303966E-11;
					y0[0] = z - 2.0222662487959506E-21;
					y1[0] = (z - y0[0]) - 2.0222662487959506E-21;
				}
				return 1;
			}
			z = x + 1.5707963267341256;
			if (ix != 1073291771) {
				y0[0] = z + 6.077100506506192E-11;
				y1[0] = (z - y0[0]) + 6.077100506506192E-11;
			} else {
				z += 6.077100506303966E-11;
				y0[0] = z + 2.0222662487959506E-21;
				y1[0] = (z - y0[0]) + 2.0222662487959506E-21;
			}
			return -1;
		}
		if (ix > 1094263291) {
			return JsMath.remPio2Large(x, y0, y1);
		}
		double t = x.abs();
		int n = JsMath.fma(t, 0.6366197723675814, 0.5).toInt();
		double fn = n.toDouble();
		double r = JsMath.fma(-fn, 1.5707963267341256, t);
		double w = fn * 6.077100506506192E-11;
		if ((n < 32) && (ix != JsMath.NPiOver2High[n - 1])) {
			y0[0] = r - w;
		} else {
			int j = ix >> 20;
			y0[0] = r - w;
			int i = j - ((JsMath.high(y0[0]) >> 20) & 2047);
			if (i > 16) {
				t = r;
				w = fn * 6.077100506303966E-11;
				r = t - w;
				w = JsMath.fma(fn, 2.0222662487959506E-21, -((t - r) - w));
				y0[0] = r - w;
				i = j - ((JsMath.high(y0[0]) >> 20) & 2047);
				if (i > 49) {
					t = r;
					w = fn * 2.0222662487111665E-21;
					r = t - w;
					w = JsMath.fma(fn, 8.4784276603689E-32, -((t - r) - w));
					y0[0] = r - w;
				}
			}
		}
		y1[0] = (r - y0[0]) - w;
		if (hx < 0) {
			y0[0] = -y0[0];
			y1[0] = -y1[0];
			n = -n;
		}
		return n;
	}

	static int remPio2Large(double x, Float64List y0, Float64List y1) {
		int fq_n = 20;
		int fq_o = stack.allocF64(fq_n);
		Float64List fq_a = stack.f64;
		final fq_ma = fq_a;
		final fq_mo = fq_o;
		try {
			Int32List jz = Int32List(1);
			Int32List ih = Int32List(1);
			int n = JsMath.kernelRemPio2(x, 4, fq_a, fq_o, fq_n, jz, ih);
			double fw = 0.0;
			for (int i = jz[0]; i >= 0; i--) {
				fw += fq_a[fq_o + i];
			}
			y0[0] = (ih[0] == 0) ? fw : (-fw);
			fw = fq_a[fq_o] - fw;
			for (int i = 1; i <= jz[0]; i++) {
				fw += fq_a[fq_o + i];
			}
			y1[0] = (ih[0] == 0) ? fw : (-fw);
			if (x < 0.0) {
				y0[0] = -y0[0];
				y1[0] = -y1[0];
				return -n;
			}
			return n;
		} finally {
			stack.freeF64(fq_ma, fq_mo);
		}
	}

	static int kernelRemPio2(double x, int jk, Float64List fq_a, int fq_o, int fq_n, Int32List jz, Int32List ih) {
		double two24 = 16777216.0;
		double twon24 = 5.960464477539063E-08;
		int ix = JsMath.high(x) & 2147483647;
		int e0 = (ix >> 20) - 1046;
		double z = JsMath.fromWords(ix - (e0 << 20), JsMath.low(x));
		int tx_n = 3;
		int tx_o = stack.allocF64(tx_n);
		Float64List tx_a = stack.f64;
		final tx_ma = tx_a;
		final tx_mo = tx_o;
		try {
			for (int t = 0; t < 2; t++) {
				tx_a[tx_o + t] = (z.toInt()).toDouble();
				z = (z - tx_a[tx_o + t]) * 16777216.0;
			}
			tx_a[tx_o + 2] = z;
			int nx = 3;
			while (tx_a[tx_o + (nx - 1)] == 0.0) {
				nx--;
			}
			Int32List twoOverPi_a = JsMath.TwoOverPi;
			int twoOverPi_o = 0;
			int twoOverPi_n = JsMath.TwoOverPi.length;
			int iq_n = 20;
			int iq_o = stack.allocI32(iq_n);
			Int32List iq_a = stack.i32;
			final iq_ma = iq_a;
			final iq_mo = iq_o;
			try {
				int f_n = 20;
				int f_o = stack.allocF64(f_n);
				Float64List f_a = stack.f64;
				final f_ma = f_a;
				final f_mo = f_o;
				try {
					int q_n = 20;
					int q_o = stack.allocF64(q_n);
					Float64List q_a = stack.f64;
					final q_ma = q_a;
					final q_mo = q_o;
					try {
						int jp = jk;
						int jx = nx - 1;
						int jv = (e0 - 3) ~/ 24;
						if (jv < 0) {
							jv = 0;
						}
						int q0 = e0 - (24 * (jv + 1));
						int i;
						int j;
						int k;
						double fw;
						j = jv - jx;
						int m = jx + jk;
						for (i = 0; i <= m; i++, j++) {
							f_a[f_o + i] = (j < 0) ? 0.0 : (twoOverPi_a[twoOverPi_o + j].toDouble());
						}
						for (i = 0; i <= jk; i++) {
							fw = 0.0;
							for (j = 0; j <= jx; j++) {
								fw += tx_a[tx_o + j] * f_a[f_o + ((jx + i) - j)];
							}
							q_a[q_o + i] = fw;
						}
						jz[0] = jk;
						int n;
						while (true) {
							z = q_a[q_o + jz[0]];
							i = 0;
							for (j = jz[0]; j > 0; j--) {
								fw = ((5.960464477539063E-08 * z).toInt()).toDouble();
								iq_a[iq_o + i] = (z - (16777216.0 * fw)).toInt();
								z = q_a[q_o + (j - 1)] + fw;
								i++;
							}
							z = MathScaleB.scaleB(z, q0);
							z -= 8.0 * (z * 0.125).floorToDouble();
							n = z.toInt();
							z -= n.toDouble();
							ih[0] = 0;
							if (q0 > 0) {
								i = iq_a[iq_o + (jz[0] - 1)] >> (24 - q0);
								n += i;
								iq_a[iq_o + (jz[0] - 1)] -= i << (24 - q0);
								ih[0] = iq_a[iq_o + (jz[0] - 1)] >> (23 - q0);
							} else if (q0 == 0) {
								ih[0] = iq_a[iq_o + (jz[0] - 1)] >> 23;
							} else if (z >= 0.5) {
								ih[0] = 2;
							}
							if (ih[0] > 0) {
								n += 1;
								int carry = 0;
								for (i = 0; i < jz[0]; i++) {
									j = iq_a[iq_o + i];
									if (carry == 0) {
										if (j != 0) {
											carry = 1;
											iq_a[iq_o + i] = 16777216 - j;
										}
									} else {
										iq_a[iq_o + i] = 16777215 - j;
									}
								}
								if (q0 == 1) {
									iq_a[iq_o + (jz[0] - 1)] &= 8388607;
								} else if (q0 == 2) {
									iq_a[iq_o + (jz[0] - 1)] &= 4194303;
								}
								if (ih[0] == 2) {
									z = 1.0 - z;
									if (carry != 0) {
										z -= MathScaleB.scaleB(1.0, q0);
									}
								}
							}
							if (z != 0.0) {
								break;
							}
							j = 0;
							for (i = jz[0] - 1; i >= jk; i--) {
								j |= iq_a[iq_o + i];
							}
							if (j != 0) {
								break;
							}
							k = 1;
							while ((jk >= k) && (iq_a[iq_o + (jk - k)] == 0)) {
								k++;
							}
							for (i = jz[0] + 1; i <= (jz[0] + k); i++) {
								f_a[f_o + (jx + i)] = twoOverPi_a[twoOverPi_o + (jv + i)].toDouble();
								fw = 0.0;
								for (j = 0; j <= jx; j++) {
									fw += tx_a[tx_o + j] * f_a[f_o + ((jx + i) - j)];
								}
								q_a[q_o + i] = fw;
							}
							jz[0] += k;
						}
						if (z == 0.0) {
							jz[0] -= 1;
							q0 -= 24;
							while (iq_a[iq_o + jz[0]] == 0) {
								jz[0]--;
								q0 -= 24;
							}
						} else {
							z = MathScaleB.scaleB(z, -q0);
							if (z >= 16777216.0) {
								fw = ((5.960464477539063E-08 * z).toInt()).toDouble();
								iq_a[iq_o + jz[0]] = (z - (16777216.0 * fw)).toInt();
								jz[0] += 1;
								q0 += 24;
								iq_a[iq_o + jz[0]] = fw.toInt();
							} else {
								iq_a[iq_o + jz[0]] = z.toInt();
							}
						}
						fw = MathScaleB.scaleB(1.0, q0);
						for (i = jz[0]; i >= 0; i--) {
							q_a[q_o + i] = fw * (iq_a[iq_o + i].toDouble());
							fw *= 5.960464477539063E-08;
						}
						Float64List pieces_a = JsMath.PiOver2Pieces;
						int pieces_o = 0;
						int pieces_n = JsMath.PiOver2Pieces.length;
						for (i = jz[0]; i >= 0; i--) {
							fw = 0.0;
							for (k = 0; (k <= jp) && (k <= (jz[0] - i)); k++) {
								fw += pieces_a[pieces_o + k] * q_a[q_o + (i + k)];
							}
							fq_a[fq_o + (jz[0] - i)] = fw;
						}
						return n & 7;
					} finally {
						stack.freeF64(q_ma, q_mo);
					}
				} finally {
					stack.freeF64(f_ma, f_mo);
				}
			} finally {
				stack.freeI32(iq_ma, iq_mo);
			}
		} finally {
			stack.freeF64(tx_ma, tx_mo);
		}
	}

	static int high(double x) {
		return (doubleToInt64Bits(x) >> 32).toSigned(32);
	}

	static int low(double x) {
		return doubleToInt64Bits(x).toUnsigned(32);
	}

	static double withLow(double x, int low) {
		return int64BitsToDouble((doubleToInt64Bits(x) & (-4294967296)) | (low));
	}

	static double withHigh(double x, int high) {
		return JsMath.fromWords(high, JsMath.low(x));
	}

	static double fromWords(int high, int low) {
		return int64BitsToDouble(((high) << 32) | (low));
	}

	static double asin(double x) {
		double pio4Hi = 0.7853981633974483;
		int hx = JsMath.high(x);
		int ix = hx & 2147483647;
		double t;
		if (ix >= 1072693248) {
			if (((ix - 1072693248) | (JsMath.low(x).toSigned(32))) == 0) {
				return JsMath.fma(x, 1.5707963267948966, x * 6.123233995736766E-17);
			}
			return double.nan;
		}
		if (ix < 1071644672) {
			if (ix < 1044381696) {
				return x;
			}
			t = x * x;
			double w0 = JsMath.acosP(t) / JsMath.acosQ(t);
			return JsMath.fma(x, w0, x);
		}
		double w = 1.0 - x.abs();
		t = w * 0.5;
		double p = JsMath.acosP(t);
		double q = JsMath.acosQ(t);
		double s = math.sqrt(t);
		if (ix >= 1072640819) {
			w = p / q;
			t = 1.5707963267948966 - JsMath.fma(2.0, JsMath.fma(s, w, s), -6.123233995736766E-17);
		} else {
			w = JsMath.withLow(s, 0);
			double c = JsMath.fma(-w, w, t) / (s + w);
			double r = p / q;
			p = JsMath.fma(2.0 * s, r, -JsMath.fma(-2.0, c, 6.123233995736766E-17));
			q = JsMath.fma(-2.0, w, 0.7853981633974483);
			t = 0.7853981633974483 - (p - q);
		}
		return (hx > 0) ? t : (-t);
	}

	static double tan(double x) {
		int ix = JsMath.high(x) & 2147483647;
		if (ix <= 1072243195) {
			return JsMath.kernelTan(x, 0.0, 1);
		}
		if (ix >= 2146435072) {
			return double.nan;
		}
		Float64List y0 = Float64List(1);
		Float64List y1 = Float64List(1);
		int n = JsMath.remPio2(x, y0, y1);
		return JsMath.kernelTan(y0[0], y1[0], 1 - ((n & 1) << 1));
	}

	static double kernelTan(double x, double y, int iy) {
		double pio4 = 0.7853981633974483;
		double pio4Lo = 3.061616997868383E-17;
		int hx = JsMath.high(x);
		int ix = hx & 2147483647;
		double z;
		double v;
		double w;
		double s;
		if ((ix < 1043333120) && ((x.toInt()) == 0)) {
			if (((ix | (JsMath.low(x).toSigned(32))) | (iy + 1)) == 0) {
				return 1.0 / x.abs();
			}
			if (iy == 1) {
				return x;
			}
			w = x + y;
			z = JsMath.withLow(w, 0);
			v = y - (z - x);
			double a0 = (-1.0) / w;
			double t0 = JsMath.withLow(a0, 0);
			s = JsMath.fma(t0, z, 1.0);
			return JsMath.fma(a0, JsMath.fma(t0, v, s), t0);
		}
		bool big = ix >= 1072010280;
		if (big) {
			if (hx < 0) {
				x = -x;
				y = -y;
			}
			z = 0.7853981633974483 - x;
			w = 3.061616997868383E-17 - y;
			x = z + w;
			y = 0.0;
		}
		Float64List t_a = JsMath.TanT;
		int t_o = 0;
		int t_n = JsMath.TanT.length;
		z = x * x;
		w = z * z;
		double r = JsMath.fma(w, JsMath.fma(w, JsMath.fma(w, JsMath.fma(w, JsMath.fma(w, t_a[t_o + 11], t_a[t_o + 9]), t_a[t_o + 7]), t_a[t_o + 5]), t_a[t_o + 3]), t_a[t_o + 1]);
		v = z * JsMath.fma(w, JsMath.fma(w, JsMath.fma(w, JsMath.fma(w, JsMath.fma(w, t_a[t_o + 12], t_a[t_o + 10]), t_a[t_o + 8]), t_a[t_o + 6]), t_a[t_o + 4]), t_a[t_o + 2]);
		s = z * x;
		r = JsMath.fma(z, JsMath.fma(s, r + v, y), y);
		r = JsMath.fma(t_a[t_o], s, r);
		w = x + r;
		if (big) {
			v = iy.toDouble();
			return ((1 - ((hx >> 30) & 2)).toDouble()) * JsMath.fma(-2.0, x - (((w * w) / (w + v)) - r), v);
		}
		if (iy == 1) {
			return w;
		}
		z = JsMath.withLow(w, 0);
		v = r - (z - x);
		double a = (-1.0) / w;
		double tl = JsMath.withLow(a, 0);
		s = JsMath.fma(tl, z, 1.0);
		return JsMath.fma(a, JsMath.fma(tl, v, s), tl);
	}

	static double log2(double x) {
		double two54 = 18014398509481984.0;
		double ivln2Hi = 1.4426950407214463;
		double ivln2Lo = 1.6751713164886512E-10;
		int hx = JsMath.high(x);
		int lx = JsMath.low(x);
		int k = 0;
		if (hx < 1048576) {
			if (((hx & 2147483647) | (lx.toSigned(32))) == 0) {
				return double.negativeInfinity;
			}
			if (hx < 0) {
				return double.nan;
			}
			k -= 54;
			x *= 18014398509481984.0;
			hx = JsMath.high(x);
		}
		if (hx >= 2146435072) {
			return x + x;
		}
		if ((hx == 1072693248) && (lx == 0)) {
			return 0.0;
		}
		k += (hx >> 20) - 1023;
		hx &= 1048575;
		int i = (hx + 614244) & 1048576;
		x = JsMath.withHigh(x, hx | (i ^ 1072693248));
		k += i >> 20;
		double y = k.toDouble();
		double f = x - 1.0;
		double hfsq = (0.5 * f) * f;
		double r = JsMath.kernelLog1p(f);
		double hi = JsMath.withLow(f - hfsq, 0);
		double lo = ((f - hi) - hfsq) + r;
		double valHi = hi * 1.4426950407214463;
		double valLo = JsMath.fma(lo + hi, 1.6751713164886512E-10, lo * 1.4426950407214463);
		double sum = y + valHi;
		valLo += (y - sum) + valHi;
		return valLo + sum;
	}

	static double log10(double x) {
		double two54 = 18014398509481984.0;
		double ivln10 = 0.4342944819032518;
		double log10_2Hi = 0.30102999566361177;
		double log10_2Lo = 3.694239077158931E-13;
		int hx = JsMath.high(x);
		int lx = JsMath.low(x);
		int k = 0;
		if (hx < 1048576) {
			if (((hx & 2147483647) | (lx.toSigned(32))) == 0) {
				return double.negativeInfinity;
			}
			if (hx < 0) {
				return double.nan;
			}
			k -= 54;
			x *= 18014398509481984.0;
			hx = JsMath.high(x);
			lx = JsMath.low(x);
		}
		if (hx >= 2146435072) {
			return x + x;
		}
		if ((hx == 1072693248) && (lx == 0)) {
			return 0.0;
		}
		k += (hx >> 20) - 1023;
		int i = (k < 0) ? 1 : 0;
		hx = (hx & 1048575) | ((1023 - i) << 20);
		double y = (k + i).toDouble();
		x = JsMath.fromWords(hx, lx);
		double z = JsMath.fma(y, 3.694239077158931E-13, 0.4342944819032518 * JsMath.log(x));
		return JsMath.fma(y, 0.30102999566361177, z);
	}

	static double kernelLog1p(double f) {
		double lg1 = 0.6666666666666735;
		double lg2 = 0.3999999999940942;
		double lg3 = 0.2857142874366239;
		double lg4 = 0.22222198432149784;
		double lg5 = 0.1818357216161805;
		double lg6 = 0.15313837699209373;
		double lg7 = 0.14798198605116586;
		double s = f / (2.0 + f);
		double z = s * s;
		double w = z * z;
		double t1 = w * JsMath.fma(w, JsMath.fma(w, 0.15313837699209373, 0.22222198432149784), 0.3999999999940942);
		double t2 = z * JsMath.fma(w, JsMath.fma(w, JsMath.fma(w, 0.14798198605116586, 0.1818357216161805), 0.2857142874366239), 0.6666666666666735);
		double hfsq = (0.5 * f) * f;
		return s * (hfsq + (t2 + t1));
	}

	static double chromiumSinExact(double x) {
		if (!x.isFinite) {
			return double.nan;
		}
		if (x.abs() < 7.450580596923828E-09) {
			return x;
		}
		Float64List rHi = Float64List(1);
		Float64List rLo = Float64List(1);
		int quadrant = JsMath.reduce(x, rHi, rLo);
		return (quadrant == 0) ? JsMath.sineSeries(rHi[0], rLo[0]) : ((quadrant == 1) ? JsMath.cosineSeries(rHi[0], rLo[0]) : ((quadrant == 2) ? (-JsMath.sineSeries(rHi[0], rLo[0])) : (-JsMath.cosineSeries(rHi[0], rLo[0]))));
	}

	static double chromiumCosExact(double x) {
		if (!x.isFinite) {
			return double.nan;
		}
		if (x.abs() < 7.450580596923828E-09) {
			return 1.0;
		}
		Float64List rHi = Float64List(1);
		Float64List rLo = Float64List(1);
		int quadrant = JsMath.reduce(x, rHi, rLo);
		return (quadrant == 0) ? JsMath.cosineSeries(rHi[0], rLo[0]) : ((quadrant == 1) ? (-JsMath.sineSeries(rHi[0], rLo[0])) : ((quadrant == 2) ? (-JsMath.cosineSeries(rHi[0], rLo[0])) : JsMath.sineSeries(rHi[0], rLo[0])));
	}

	static int reduce(double x, Float64List rHi, Float64List rLo) {
		if (x.abs() > 1686629713.0652523) {
			return JsMath.reduceLarge(x, rHi, rLo);
		}
		return JsMath.reduceExactly(x, rHi, rLo);
	}

	static int reduceExactly(double x, Float64List rHi, Float64List rLo) {
		double n = MathRound.roundDouble(x * 0.6366197723675814);
		if (n == 0.0) {
			rHi[0] = x;
			rLo[0] = 0.0;
			return 0;
		}
		int expansion_n = 9;
		int expansion_o = stack.allocF64(expansion_n);
		Float64List expansion_a = stack.f64;
		final expansion_ma = expansion_a;
		final expansion_mo = expansion_o;
		try {
			int length = JsMath.grow(expansion_a, expansion_o, expansion_n, 0, x);
			Float64List t22100_a = JsMath.HalfPiParts;
			int t22101_o = 0;
			int t22102_n = JsMath.HalfPiParts.length;
			for (int t22103_i = 0; t22103_i < t22102_n; t22103_i++) {
				double part_ = t22100_a[t22101_o + t22103_i];
				{
					double product = (-n) * part_;
					length = JsMath.grow(expansion_a, expansion_o, expansion_n, length, product);
					length = JsMath.grow(expansion_a, expansion_o, expansion_n, length, MathFusedMultiplyAdd.fusedMultiplyAdd(-n, part_, -product));
				}
			}
			JsMath.sum(expansion_a, expansion_o, expansion_n, length, rHi, rLo);
			return ((n.toInt()) & 3).toSigned(32);
		} finally {
			stack.freeF64(expansion_ma, expansion_mo);
		}
	}

	static int reduceLarge(double x, Float64List rHi, Float64List rLo) {
		int fq_n = 20;
		int fq_o = stack.allocF64(fq_n);
		Float64List fq_a = stack.f64;
		final fq_ma = fq_a;
		final fq_mo = fq_o;
		try {
			Int32List jz = Int32List(1);
			Int32List ih = Int32List(1);
			int n = JsMath.kernelRemPio2(x, 6, fq_a, fq_o, fq_n, jz, ih);
			int expansion_n = 20;
			int expansion_o = stack.allocF64(expansion_n);
			Float64List expansion_a = stack.f64;
			final expansion_ma = expansion_a;
			final expansion_mo = expansion_o;
			try {
				int length = 0;
				for (int i = jz[0]; i >= 0; i--) {
					length = JsMath.grow(expansion_a, expansion_o, expansion_n, length, fq_a[fq_o + i]);
				}
				Float64List sumHi = Float64List(1);
				Float64List sumLo = Float64List(1);
				JsMath.sum(expansion_a, expansion_o, expansion_n, length, sumHi, sumLo);
				bool negated = (ih[0] != 0) != (x < 0.0);
				rHi[0] = negated ? (-sumHi[0]) : sumHi[0];
				rLo[0] = negated ? (-sumLo[0]) : sumLo[0];
				return ((x < 0.0) ? (-n) : n) & 3;
			} finally {
				stack.freeF64(expansion_ma, expansion_mo);
			}
		} finally {
			stack.freeF64(fq_ma, fq_mo);
		}
	}

	static void sum(Float64List expansion_a, int expansion_o, int expansion_n, int length, Float64List hi, Float64List lo) {
		Float64List sumHi = Float64List(1);
		sumHi[0] = 0.0;
		Float64List sumLo = Float64List(1);
		sumLo[0] = 0.0;
		for (int i = 0; i < length; i++) {
			JsMath.addDoubleDouble(sumHi[0], sumLo[0], expansion_a[expansion_o + i], 0.0, sumHi, sumLo);
		}
		hi[0] = sumHi[0];
		lo[0] = sumLo[0];
	}

	static int grow(Float64List expansion_a, int expansion_o, int expansion_n, int length, double b) {
		double q = b;
		int kept = 0;
		Float64List sum = Float64List(1);
		Float64List error = Float64List(1);
		for (int i = 0; i < length; i++) {
			JsMath.twoSum(q, expansion_a[expansion_o + i], sum, error);
			q = sum[0];
			if (error[0] != 0.0) {
				expansion_a[expansion_o + (kept++)] = error[0];
			}
		}
		expansion_a[expansion_o + (kept++)] = q;
		return kept;
	}

	static double sineSeries(double rHi, double rLo) {
		Float64List zHi = Float64List(1);
		Float64List zLo = Float64List(1);
		JsMath.multiplyDoubleDouble(rHi, rLo, rHi, rLo, zHi, zLo);
		Float64List sumHi = Float64List(1);
		Float64List sumLo = Float64List(1);
		JsMath.term(29, sumHi, sumLo);
		Float64List productHi = Float64List(1);
		Float64List productLo = Float64List(1);
		Float64List termHi = Float64List(1);
		Float64List termLo = Float64List(1);
		for (int k = 27; k >= 1; k -= 2) {
			JsMath.multiplyDoubleDouble(sumHi[0], sumLo[0], zHi[0], zLo[0], productHi, productLo);
			JsMath.term(k, termHi, termLo);
			JsMath.addDoubleDouble(productHi[0], productLo[0], termHi[0], termLo[0], sumHi, sumLo);
		}
		Float64List hi = Float64List(1);
		Float64List lo = Float64List(1);
		JsMath.multiplyDoubleDouble(rHi, rLo, sumHi[0], sumLo[0], hi, lo);
		return hi[0] + lo[0];
	}

	static double cosineSeries(double rHi, double rLo) {
		Float64List zHi = Float64List(1);
		Float64List zLo = Float64List(1);
		JsMath.multiplyDoubleDouble(rHi, rLo, rHi, rLo, zHi, zLo);
		Float64List sumHi = Float64List(1);
		Float64List sumLo = Float64List(1);
		JsMath.term(30, sumHi, sumLo);
		Float64List productHi = Float64List(1);
		Float64List productLo = Float64List(1);
		Float64List termHi = Float64List(1);
		Float64List termLo = Float64List(1);
		for (int k = 28; k >= 0; k -= 2) {
			JsMath.multiplyDoubleDouble(sumHi[0], sumLo[0], zHi[0], zLo[0], productHi, productLo);
			JsMath.term(k, termHi, termLo);
			JsMath.addDoubleDouble(productHi[0], productLo[0], termHi[0], termLo[0], sumHi, sumLo);
		}
		return sumHi[0] + sumLo[0];
	}

	static void term(int k, Float64List hi, Float64List lo) {
		Float64List factorials_a = JsMath.InverseFactorials;
		int factorials_o = 0;
		int factorials_n = JsMath.InverseFactorials.length;
		double sign = (((k ~/ 2).remainder(2)) == 0) ? 1.0 : (-1.0);
		hi[0] = sign * factorials_a[factorials_o + (2 * k)];
		lo[0] = sign * factorials_a[factorials_o + ((2 * k) + 1)];
	}

	static void twoSum(double a, double b, Float64List sum, Float64List error) {
		double s = a + b;
		double bVirtual = s - a;
		double aVirtual = s - bVirtual;
		sum[0] = s;
		error[0] = (a - aVirtual) + (b - bVirtual);
	}

	static void quickTwoSum(double a, double b, Float64List sum, Float64List error) {
		double s = a + b;
		sum[0] = s;
		error[0] = b - (s - a);
	}

	static void addDoubleDouble(double aHi, double aLo, double bHi, double bLo, Float64List hi, Float64List lo) {
		Float64List s = Float64List(1);
		Float64List e = Float64List(1);
		JsMath.twoSum(aHi, bHi, s, e);
		Float64List t = Float64List(1);
		Float64List f = Float64List(1);
		JsMath.twoSum(aLo, bLo, t, f);
		e[0] += t[0];
		Float64List s2 = Float64List(1);
		Float64List e2 = Float64List(1);
		JsMath.quickTwoSum(s[0], e[0], s2, e2);
		e2[0] += f[0];
		JsMath.quickTwoSum(s2[0], e2[0], hi, lo);
	}

	static void multiplyDoubleDouble(double aHi, double aLo, double bHi, double bLo, Float64List hi, Float64List lo) {
		double p = aHi * bHi;
		double e = MathFusedMultiplyAdd.fusedMultiplyAdd(aHi, bHi, -p);
		e += (aHi * bLo) + (aLo * bHi);
		JsMath.quickTwoSum(p, e, hi, lo);
	}

	static double chromiumSin(double x) {
		Float64List result = Float64List(1);
		return JsMath.tryChromiumFast(x, true, result) ? result[0] : JsMath.chromiumSinExact(x);
	}

	static double chromiumCos(double x) {
		Float64List result = Float64List(1);
		return JsMath.tryChromiumFast(x, false, result) ? result[0] : JsMath.chromiumCosExact(x);
	}

	static bool tryChromiumFast(double x, bool sine, Float64List result) {
		result[0] = 0.0;
		double magnitude = x.abs();
		if ((!(magnitude < 1048576.0)) || (magnitude < 7.450580596923828E-09)) {
			return false;
		}
		double n = JsMath.fma(x, 0.6366197723675814, 0.5).floorToDouble();
		double p0 = n * 1.5707963267948966;
		double a = x - p0;
		double p1 = n * 6.123233995736766E-17;
		double p2 = n * (-1.4973849048591698E-33);
		Float64List sum = Float64List(1);
		Float64List error = Float64List(1);
		JsMath.twoSum(a, -JsMath.fma(n, 1.5707963267948966, -p0), sum, error);
		Float64List rHi = Float64List(1);
		Float64List rLo = Float64List(1);
		JsMath.addDoubleDouble(sum[0], error[0], -p1, -JsMath.fma(n, 6.123233995736766E-17, -p1), rHi, rLo);
		JsMath.addDoubleDouble(rHi[0], rLo[0], -p2, (-JsMath.fma(n, -1.4973849048591698E-33, -p2)) - (n * 5.562271104316826E-50), rHi, rLo);
		int quadrant = ((n.toInt()) & 3).toSigned(32);
		Float64List hi = Float64List(1);
		Float64List lo = Float64List(1);
		if (((quadrant & 1) == 0) == sine) {
			JsMath.sineNear(rHi[0], rLo[0], hi, lo);
		} else {
			JsMath.cosineNear(rHi[0], rLo[0], hi, lo);
		}
		double bound = (hi[0].abs() * 8.673617379884035E-19) + (7.888609052210118E-31 * (a.abs() + p1.abs()));
		if (((hi[0] + (lo[0] + bound)) != hi[0]) || ((hi[0] + (lo[0] - bound)) != hi[0])) {
			return false;
		}
		bool negative = sine ? (quadrant >= 2) : ((quadrant == 1) || (quadrant == 2));
		result[0] = negative ? (-hi[0]) : hi[0];
		return true;
	}

	static void sineNear(double rh, double rl, Float64List hi, Float64List lo) {
		double z = rh * rh;
		double zl = JsMath.fma(rh, rh, -z) + ((2.0 * rh) * rl);
		double z2 = z * z;
		double z2l = JsMath.fma(z, z, -z2) + ((2.0 * z) * zl);
		double tail = JsMath.horner(JsMath.SineTail, 0, JsMath.SineTail.length, z);
		double h1 = z * (-0.16666666666666666);
		double l1 = (JsMath.fma(z, -0.16666666666666666, -h1) + (z * (-9.25185853854297E-18))) + (zl * (-0.16666666666666666));
		double h2 = z2 * 0.008333333333333333;
		double l2 = (JsMath.fma(z2, 0.008333333333333333, -h2) + (z2 * 1.1564823173178714E-19)) + (z2l * 0.008333333333333333);
		Float64List a = Float64List(1);
		Float64List ae = Float64List(1);
		JsMath.quickTwoSum(1.0, h1, a, ae);
		Float64List b = Float64List(1);
		Float64List be = Float64List(1);
		JsMath.quickTwoSum(a[0], h2, b, be);
		double rest = (((ae[0] + be[0]) + l1) + l2) + ((z2 * z) * tail);
		double product = rh * b[0];
		JsMath.quickTwoSum(product, (JsMath.fma(rh, b[0], -product) + (rh * rest)) + (rl * b[0]), hi, lo);
	}

	static void cosineNear(double rh, double rl, Float64List hi, Float64List lo) {
		double z = rh * rh;
		double zl = JsMath.fma(rh, rh, -z) + ((2.0 * rh) * rl);
		double z2 = z * z;
		double z2l = JsMath.fma(z, z, -z2) + ((2.0 * z) * zl);
		double tail = JsMath.horner(JsMath.CosineTail, 0, JsMath.CosineTail.length, z);
		double h2 = z2 * 0.041666666666666664;
		double l2 = (JsMath.fma(z2, 0.041666666666666664, -h2) + (z2 * 2.3129646346357427E-18)) + (z2l * 0.041666666666666664);
		Float64List a = Float64List(1);
		Float64List ae = Float64List(1);
		JsMath.quickTwoSum(1.0, (-0.5) * z, a, ae);
		Float64List b = Float64List(1);
		Float64List be = Float64List(1);
		JsMath.quickTwoSum(a[0], h2, b, be);
		JsMath.quickTwoSum(b[0], (((ae[0] + be[0]) + ((-0.5) * zl)) + l2) + ((z2 * z) * tail), hi, lo);
	}

	static double horner(Float64List coefficients_a, int coefficients_o, int coefficients_n, double z) {
		double sum = coefficients_a[coefficients_o + (coefficients_n - 1)];
		for (int k = coefficients_n - 2; k >= 0; k--) {
			sum = JsMath.fma(sum, z, coefficients_a[coefficients_o + k]);
		}
		return sum;
	}

	static double chromiumPow(double x, double y) {
		if (((((((((!x.isFinite) || (!y.isFinite)) || (x == 0.0)) || (x == 1.0)) || (y == 0.0)) || (y == 1.0)) || (y == (-1.0))) || (y == 2.0)) || (y == 0.5)) {
			return JsMath.pow(x, y);
		}
		bool negative = false;
		if (x < 0.0) {
			if (y.floorToDouble() != y) {
				return double.nan;
			}
			negative = (y.abs() < 9007199254740992.0) && ((y * 0.5).floorToDouble() != (y * 0.5));
			x = -x;
		}
		Float64List logHi = Float64List(1);
		Float64List logLo = Float64List(1);
		JsMath.logDoubleDouble(x, logHi, logLo);
		Float64List tHi = Float64List(1);
		Float64List tLo = Float64List(1);
		JsMath.multiplyDoubleDouble(logHi[0], logLo[0], y, 0.0, tHi, tLo);
		if (tHi[0].isNaN) {
			tHi[0] = logHi[0] * y;
		}
		double result;
		if (tHi[0] > 710.0) {
			result = double.infinity;
		} else if (tHi[0] < (-746.0)) {
			result = 0.0;
		} else {
			double n = JsMath.fma(tHi[0], 1.4426950408889634, 0.5).floorToDouble();
			Float64List nLn2Hi = Float64List(1);
			Float64List nLn2Lo = Float64List(1);
			JsMath.multiplyDoubleDouble(0.6931471805599453, 2.3190468138462996E-17, -n, 0.0, nLn2Hi, nLn2Lo);
			Float64List rHi = Float64List(1);
			Float64List rLo = Float64List(1);
			JsMath.addDoubleDouble(tHi[0], tLo[0], nLn2Hi[0], nLn2Lo[0], rHi, rLo);
			Float64List eHi = Float64List(1);
			Float64List eLo = Float64List(1);
			JsMath.expSeries(rHi[0], rLo[0], eHi, eLo);
			result = JsMath.timesPowerOfTwo(eHi[0], eLo[0], n.toInt());
		}
		return negative ? (-result) : result;
	}

	static void logDoubleDouble(double x, Float64List hi, Float64List lo) {
		int k = 0;
		if (x < 2.2250738585072014E-308) {
			x *= 18014398509481984.0;
			k = -54;
		}
		int hx = JsMath.high(x);
		k += (hx >> 20) - 1023;
		double m = JsMath.fromWords((hx & 1048575) | 1072693248, JsMath.low(x));
		if (m > 1.4142135623730951) {
			m *= 0.5;
			k++;
		}
		Float64List denominatorHi = Float64List(1);
		Float64List denominatorLo = Float64List(1);
		JsMath.twoSum(m, 1.0, denominatorHi, denominatorLo);
		Float64List sHi = Float64List(1);
		Float64List sLo = Float64List(1);
		JsMath.divide(m - 1.0, 0.0, denominatorHi[0], denominatorLo[0], sHi, sLo);
		Float64List zHi = Float64List(1);
		Float64List zLo = Float64List(1);
		JsMath.multiplyDoubleDouble(sHi[0], sLo[0], sHi[0], sLo[0], zHi, zLo);
		Float64List sumHi = Float64List(1);
		Float64List sumLo = Float64List(1);
		JsMath.oddReciprocal(22, sumHi, sumLo);
		Float64List productHi = Float64List(1);
		Float64List productLo = Float64List(1);
		Float64List termHi = Float64List(1);
		Float64List termLo = Float64List(1);
		for (int i = 21; i >= 0; i--) {
			JsMath.multiplyDoubleDouble(sumHi[0], sumLo[0], zHi[0], zLo[0], productHi, productLo);
			JsMath.oddReciprocal(i, termHi, termLo);
			JsMath.addDoubleDouble(productHi[0], productLo[0], termHi[0], termLo[0], sumHi, sumLo);
		}
		Float64List lnMHi = Float64List(1);
		Float64List lnMLo = Float64List(1);
		JsMath.multiplyDoubleDouble(sHi[0], sLo[0], 2.0 * sumHi[0], 2.0 * sumLo[0], lnMHi, lnMLo);
		Float64List kLn2Hi = Float64List(1);
		Float64List kLn2Lo = Float64List(1);
		JsMath.multiplyDoubleDouble(0.6931471805599453, 2.3190468138462996E-17, k.toDouble(), 0.0, kLn2Hi, kLn2Lo);
		JsMath.addDoubleDouble(kLn2Hi[0], kLn2Lo[0], lnMHi[0], lnMLo[0], hi, lo);
	}

	static void oddReciprocal(int i, Float64List hi, Float64List lo) {
		double d = (2.0 * (i.toDouble())) + 1.0;
		double reciprocal = 1.0 / d;
		hi[0] = reciprocal;
		lo[0] = JsMath.fma(-reciprocal, d, 1.0) / d;
	}

	static void expSeries(double rHi, double rLo, Float64List hi, Float64List lo) {
		Float64List factorials_a = JsMath.InverseFactorials;
		int factorials_o = 0;
		int factorials_n = JsMath.InverseFactorials.length;
		Float64List sumHi = Float64List(1);
		sumHi[0] = factorials_a[factorials_o + 48];
		Float64List sumLo = Float64List(1);
		sumLo[0] = factorials_a[factorials_o + 49];
		Float64List productHi = Float64List(1);
		Float64List productLo = Float64List(1);
		for (int k = 23; k >= 0; k--) {
			JsMath.multiplyDoubleDouble(sumHi[0], sumLo[0], rHi, rLo, productHi, productLo);
			JsMath.addDoubleDouble(productHi[0], productLo[0], factorials_a[factorials_o + (2 * k)], factorials_a[factorials_o + ((2 * k) + 1)], sumHi, sumLo);
		}
		hi[0] = sumHi[0];
		lo[0] = sumLo[0];
	}

	static double timesPowerOfTwo(double eHi, double eLo, int n) {
		if (n > (-1022)) {
			return (n > 1023) ? (((eHi + eLo) * 2.0) * JsMath.powerOfTwo(n - 1)) : ((eHi + eLo) * JsMath.powerOfTwo(n));
		}
		double scale = JsMath.powerOfTwo(n + 1074);
		double u = eHi * scale;
		double whole = u.floorToDouble();
		double fraction = (u - whole) + (eLo * scale);
		if ((fraction > 0.5) || ((fraction == 0.5) && ((whole * 0.5).floorToDouble() != (whole * 0.5)))) {
			whole++;
		}
		return (whole * JsMath.powerOfTwo(-52)) * JsMath.powerOfTwo(-1022);
	}

	static double powerOfTwo(int n) {
		return JsMath.fromWords((n + 1023) << 20, 0);
	}

	static void divide(double aHi, double aLo, double bHi, double bLo, Float64List hi, Float64List lo) {
		double q1 = aHi / bHi;
		Float64List pHi = Float64List(1);
		Float64List pLo = Float64List(1);
		JsMath.multiplyDoubleDouble(bHi, bLo, -q1, 0.0, pHi, pLo);
		Float64List rHi = Float64List(1);
		Float64List rLo = Float64List(1);
		JsMath.addDoubleDouble(aHi, aLo, pHi[0], pLo[0], rHi, rLo);
		double q2 = rHi[0] / bHi;
		JsMath.multiplyDoubleDouble(bHi, bLo, -q2, 0.0, pHi, pLo);
		JsMath.addDoubleDouble(rHi[0], rLo[0], pHi[0], pLo[0], rHi, rLo);
		double q3 = rHi[0] / bHi;
		Float64List sumHi = Float64List(1);
		Float64List sumLo = Float64List(1);
		JsMath.twoSum(q1, q2, sumHi, sumLo);
		JsMath.addDoubleDouble(sumHi[0], sumLo[0], q3, 0.0, hi, lo);
	}
}
