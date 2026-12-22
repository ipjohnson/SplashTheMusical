// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class SvgName {
	static final Map<String, SvgName> Known = SvgName.build();
	static final SvgName G = dictionaryGet<String, SvgName>(SvgName.Known, "g");
	static final SvgName TextElement = dictionaryGet<String, SvgName>(SvgName.Known, "text");
	static final SvgName Tspan = dictionaryGet<String, SvgName>(SvgName.Known, "tspan");
	static final SvgName Path = dictionaryGet<String, SvgName>(SvgName.Known, "path");
	static final SvgName Rect = dictionaryGet<String, SvgName>(SvgName.Known, "rect");
	static final SvgName Class = dictionaryGet<String, SvgName>(SvgName.Known, "class");
	static final SvgName Id = dictionaryGet<String, SvgName>(SvgName.Known, "id");
	static final SvgName Transform = dictionaryGet<String, SvgName>(SvgName.Known, "transform");
	static final SvgName X = dictionaryGet<String, SvgName>(SvgName.Known, "x");
	static final SvgName Y = dictionaryGet<String, SvgName>(SvgName.Known, "y");
	static final SvgName Width = dictionaryGet<String, SvgName>(SvgName.Known, "width");
	static final SvgName Height = dictionaryGet<String, SvgName>(SvgName.Known, "height");
	static final SvgName D = dictionaryGet<String, SvgName>(SvgName.Known, "d");
	static final SvgName Fill = dictionaryGet<String, SvgName>(SvgName.Known, "fill");
	static final SvgName Stroke = dictionaryGet<String, SvgName>(SvgName.Known, "stroke");
	static final SvgName TextAnchor = dictionaryGet<String, SvgName>(SvgName.Known, "text-anchor");
	static final SvgName FontSize = dictionaryGet<String, SvgName>(SvgName.Known, "font-size");
	static final SvgName DataId = dictionaryGet<String, SvgName>(SvgName.Known, "data-id");
	static final SvgName DataLook = dictionaryGet<String, SvgName>(SvgName.Known, "data-look");
	static final SvgName StrokeWidth = SvgName.of("stroke-width");
	static final SvgName FillRule = SvgName.of("fill-rule");
	static final SvgName StrokeDashArray = SvgName.of("stroke-dasharray");
	static final SvgName StrokeDashOffset = SvgName.of("stroke-dashoffset");
	static final SvgName Image = SvgName.of("image");
	late final String text;
	late final Int32List utf8;
	bool isWriterElement = false;
	bool isWriterAttribute = false;
	bool isDataOrAria = false;
	bool isAttributeOutputElement = false;
	bool isAttributeOutputAttribute = false;
	bool isFoldedElement = false;
	bool isFoldedAttribute = false;
	int grammar = 0;

	SvgName(String text) {
		this.text = text;
		this.utf8 = Utf8Encoding.uTF8.getBytesString(text);
		this.isWriterElement = SvgValues.WriterElements.contains(text);
		this.isWriterAttribute = SvgValues.WriterAttributes.contains(text);
		this.isDataOrAria = SvgValues.isDataOrAriaName(chars(text), 0, text.length);
		this.isAttributeOutputElement = SvgValues.AttributeOutputElements.contains(text);
		this.isAttributeOutputAttribute = SvgValues.AttributeOutputAttributes.contains(text);
		this.isFoldedElement = SvgValues.AttributeOutputFoldedElements.contains(text);
		this.isFoldedAttribute = SvgValues.AttributeOutputFoldedAttributes.contains(text);
		this.grammar = SvgValues.grammarOf(text);
	}

	static SvgName of(String text) {
		if (text == null) {
			throw ArgumentError("ArgumentNullException: text");
		}
		List<SvgName?> name = List<SvgName?>.filled(1, null);
		return (dictionaryTryGetValue<String, SvgName>(SvgName.Known, text, name, null)) ? name[0]! : (SvgName(text));
	}

	String toString() {
		return this.text;
	}

	static Map<String, SvgName> build() {
		List<String?> dataAndAria = <String?>["aria-describedby", "aria-hidden", "aria-labelledby", "aria-roledescription", "data-color-id", "data-edge", "data-et", "data-from", "data-id", "data-look", "data-participant", "data-point", "data-points", "data-step", "data-store", "data-to", "data-type", "data-venn-sets"];
		Map<String, SvgName> names = <String, SvgName>{};
		for (final String text in SvgValues.Elements) {
			{
				dictionaryTryAdd(names, text, SvgName(text));
			}
		}
		for (final String text in SvgValues.Attributes) {
			{
				dictionaryTryAdd(names, text, SvgName(text));
			}
		}
		List<String?> t21343_a = dataAndAria;
		int t21344_o = 0;
		int t21345_n = dataAndAria.length;
		for (int t21346_i = 0; t21346_i < t21345_n; t21346_i++) {
			String text = t21343_a[t21344_o + t21346_i]!;
			{
				dictionaryTryAdd(names, text, SvgName(text));
			}
		}
		return Map<String, SvgName>.of(names);
	}
}
