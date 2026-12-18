namespace SplashTheMusical.Diagrams.Flowchart;

/// <summary>
/// The named character references that HTML decodes without a semicolon. In text, the browser reads
/// <c>&amp;nbsp</c> as U+00A0 and <c>&amp;notit;</c> as <c>¬it;</c>: the longest of these names that starts the text
/// after the <c>&amp;</c>.
/// </summary>
internal static class LegacyCharacterReferences
{
	private static readonly (string Name, char Value)[] References = BuildReferences();

	private static (string Name, char Value)[] BuildReferences() =>
	[
		("AElig", 'Æ'), ("AMP", '&'), ("Aacute", 'Á'), ("Acirc", 'Â'), ("Agrave", 'À'), ("Aring", 'Å'), ("Atilde", 'Ã'),
		("Auml", 'Ä'), ("COPY", '©'), ("Ccedil", 'Ç'), ("ETH", 'Ð'), ("Eacute", 'É'), ("Ecirc", 'Ê'), ("Egrave", 'È'),
		("Euml", 'Ë'), ("GT", '>'), ("Iacute", 'Í'), ("Icirc", 'Î'), ("Igrave", 'Ì'), ("Iuml", 'Ï'), ("LT", '<'),
		("Ntilde", 'Ñ'), ("Oacute", 'Ó'), ("Ocirc", 'Ô'), ("Ograve", 'Ò'), ("Oslash", 'Ø'), ("Otilde", 'Õ'), ("Ouml", 'Ö'),
		("QUOT", '"'), ("REG", '®'), ("THORN", 'Þ'), ("Uacute", 'Ú'), ("Ucirc", 'Û'), ("Ugrave", 'Ù'), ("Uuml", 'Ü'),
		("Yacute", 'Ý'), ("aacute", 'á'), ("acirc", 'â'), ("acute", '´'), ("aelig", 'æ'), ("agrave", 'à'), ("amp", '&'),
		("aring", 'å'), ("atilde", 'ã'), ("auml", 'ä'), ("brvbar", '¦'), ("ccedil", 'ç'), ("cedil", '¸'), ("cent", '¢'),
		("copy", '©'), ("curren", '¤'), ("deg", '°'), ("divide", '÷'), ("eacute", 'é'), ("ecirc", 'ê'), ("egrave", 'è'),
		("eth", 'ð'), ("euml", 'ë'), ("frac12", '½'), ("frac14", '¼'), ("frac34", '¾'), ("gt", '>'), ("iacute", 'í'),
		("icirc", 'î'), ("iexcl", '¡'), ("igrave", 'ì'), ("iquest", '¿'), ("iuml", 'ï'), ("laquo", '«'), ("lt", '<'),
		("macr", '¯'), ("micro", 'µ'), ("middot", '·'), ("nbsp", ' '), ("not", '¬'), ("ntilde", 'ñ'), ("oacute", 'ó'),
		("ocirc", 'ô'), ("ograve", 'ò'), ("ordf", 'ª'), ("ordm", 'º'), ("oslash", 'ø'), ("otilde", 'õ'), ("ouml", 'ö'),
		("para", '¶'), ("plusmn", '±'), ("pound", '£'), ("quot", '"'), ("raquo", '»'), ("reg", '®'), ("sect", '§'),
		("shy", '­'), ("sup1", '¹'), ("sup2", '²'), ("sup3", '³'), ("szlig", 'ß'), ("thorn", 'þ'), ("times", '×'),
		("uacute", 'ú'), ("ucirc", 'û'), ("ugrave", 'ù'), ("uml", '¨'), ("uuml", 'ü'), ("yacute", 'ý'), ("yen", '¥'),
		("yuml", 'ÿ'),
	];

	/// <summary>The longest name that starts <paramref name="text"/>, the text after the <c>&amp;</c>.</summary>
	/// <returns>The name's length, or 0 when no name starts the text.</returns>
	public static int Match(ReadOnlySpan<char> text, out char value)
	{
		var length = 0;
		value = '\0';
		foreach (var (name, decoded) in References)
		{
			if (name.Length > length && text.StartsWith(name, StringComparison.Ordinal))
			{
				length = name.Length;
				value = decoded;
			}
		}

		return length;
	}
}
