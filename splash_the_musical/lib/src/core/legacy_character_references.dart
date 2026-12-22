// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class LegacyCharacterReferences {
	static final List<(String, int)?> References = LegacyCharacterReferences.buildReferences();

	static List<(String, int)?> buildReferences() {
		return <(String, int)?>[("AElig", 198), ("AMP", 38), ("Aacute", 193), ("Acirc", 194), ("Agrave", 192), ("Aring", 197), ("Atilde", 195), ("Auml", 196), ("COPY", 169), ("Ccedil", 199), ("ETH", 208), ("Eacute", 201), ("Ecirc", 202), ("Egrave", 200), ("Euml", 203), ("GT", 62), ("Iacute", 205), ("Icirc", 206), ("Igrave", 204), ("Iuml", 207), ("LT", 60), ("Ntilde", 209), ("Oacute", 211), ("Ocirc", 212), ("Ograve", 210), ("Oslash", 216), ("Otilde", 213), ("Ouml", 214), ("QUOT", 34), ("REG", 174), ("THORN", 222), ("Uacute", 218), ("Ucirc", 219), ("Ugrave", 217), ("Uuml", 220), ("Yacute", 221), ("aacute", 225), ("acirc", 226), ("acute", 180), ("aelig", 230), ("agrave", 224), ("amp", 38), ("aring", 229), ("atilde", 227), ("auml", 228), ("brvbar", 166), ("ccedil", 231), ("cedil", 184), ("cent", 162), ("copy", 169), ("curren", 164), ("deg", 176), ("divide", 247), ("eacute", 233), ("ecirc", 234), ("egrave", 232), ("eth", 240), ("euml", 235), ("frac12", 189), ("frac14", 188), ("frac34", 190), ("gt", 62), ("iacute", 237), ("icirc", 238), ("iexcl", 161), ("igrave", 236), ("iquest", 191), ("iuml", 239), ("laquo", 171), ("lt", 60), ("macr", 175), ("micro", 181), ("middot", 183), ("nbsp", 160), ("not", 172), ("ntilde", 241), ("oacute", 243), ("ocirc", 244), ("ograve", 242), ("ordf", 170), ("ordm", 186), ("oslash", 248), ("otilde", 245), ("ouml", 246), ("para", 182), ("plusmn", 177), ("pound", 163), ("quot", 34), ("raquo", 187), ("reg", 174), ("sect", 167), ("shy", 173), ("sup1", 185), ("sup2", 178), ("sup3", 179), ("szlig", 223), ("thorn", 254), ("times", 215), ("uacute", 250), ("ucirc", 251), ("ugrave", 249), ("uml", 168), ("uuml", 252), ("yacute", 253), ("yen", 165), ("yuml", 255)];
	}

	static int match(Uint16List text_a, int text_o, int text_n, Uint16List value) {
		int length = 0;
		value[0] = 0;
		List<(String, int)?> t11566_l = LegacyCharacterReferences.References;
		int t11567_n = t11566_l.length;
		for (int t11568_i = 0; t11568_i < t11567_n; t11568_i++) {
			(String, int) t11569_e = t11566_l[t11568_i]!;
			String name = t11569_e.$1;
			int decoded = t11569_e.$2;
			{
				if ((name!.length > length) && CharSpan.startsWithCharSpanCharSpan(text_a, text_o, text_n, chars(name!), 0, name!.length)) {
					length = name!.length;
					value[0] = decoded;
				}
			}
		}
		return length;
	}
}
