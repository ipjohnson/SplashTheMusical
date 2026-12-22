// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class SequenceConf {
	late String look;
	double width = 0.0;
	double height = 0.0;
	double actorMargin = 0.0;
	double boxMargin = 0.0;
	double boxTextMargin = 0.0;
	double noteMargin = 0.0;
	double wrapPadding = 0.0;
	double activationWidth = 0.0;
	double diagramMarginX = 0.0;
	double diagramMarginY = 0.0;
	bool mirrorActors = false;
	double bottomMarginAdj = 0.0;
	bool rightAngles = false;
	bool showSequenceNumbers = false;
	bool hideUnusedParticipants = false;
	late String messageAlign;
	double labelBoxHeight = 0.0;
	double labelBoxWidth = 0.0;
	late String noteAlign;
	FontSpec actorFont = FontSpec();
	FontSpec noteFont = FontSpec();
	FontSpec messageFont = FontSpec();

	static SequenceConf from(MermaidConfig config) {
		FontSpec font(String? family, MermaidValue? size, MermaidValue? weight) => FontSpec.ofStringDoubleIntFontStyle(StringTrim.trimEndStringChar(config.fontFamily ?? (family ?? "sans-serif"), 59), config.fontSize ?? (SequenceConf.size(size) ?? 16.0), SequenceConf.weight(weight), 0);
		SequenceDiagramConfig sequence = config.sequence;
		SequenceConf t14808_new = SequenceConf();
		t14808_new.look = config.look ?? "classic";
		t14808_new.width = sequence.width ?? 150.0;
		t14808_new.height = sequence.height ?? 65.0;
		t14808_new.actorMargin = sequence.actorMargin ?? 50.0;
		t14808_new.boxMargin = sequence.boxMargin ?? 10.0;
		t14808_new.boxTextMargin = sequence.boxTextMargin ?? 5.0;
		t14808_new.noteMargin = sequence.noteMargin ?? 10.0;
		t14808_new.wrapPadding = sequence.wrapPadding ?? 10.0;
		t14808_new.activationWidth = sequence.activationWidth ?? 10.0;
		t14808_new.diagramMarginX = sequence.diagramMarginX ?? 50.0;
		t14808_new.diagramMarginY = sequence.diagramMarginY ?? 10.0;
		t14808_new.mirrorActors = sequence.mirrorActors ?? true;
		t14808_new.bottomMarginAdj = sequence.bottomMarginAdj ?? 1.0;
		t14808_new.rightAngles = sequence.rightAngles ?? false;
		t14808_new.showSequenceNumbers = sequence.showSequenceNumbers ?? false;
		t14808_new.hideUnusedParticipants = sequence.hideUnusedParticipants ?? false;
		t14808_new.messageAlign = sequence.messageAlign ?? "center";
		t14808_new.labelBoxHeight = sequence.labelBoxHeight ?? 20.0;
		t14808_new.labelBoxWidth = sequence.labelBoxWidth ?? 50.0;
		t14808_new.noteAlign = sequence.noteAlign ?? "center";
		t14808_new.actorFont = font(sequence.actorFontFamily, sequence.actorFontSize, sequence.actorFontWeight);
		t14808_new.noteFont = font(sequence.noteFontFamily, sequence.noteFontSize, sequence.noteFontWeight);
		t14808_new.messageFont = font(sequence.messageFontFamily, sequence.messageFontSize, sequence.messageFontWeight);
		return t14808_new;
	}

	static double? size(MermaidValue? value) {
		if (value == null) {
			return null;
		}
		if (value!.kind == 2) {
			return value!.number;
		}
		if (value!.kind != 3) {
			return null;
		}
		Uint16List text_a = chars(value!.string);
		int text_o = 0;
		int text_n = text_a.length;
		int end = 0;
		while ((end < text_n) && (CharIsAscii.isAsciiDigit(text_a[text_o + end]) || (text_a[text_o + end] == 46))) {
			end++;
		}
		Float64List size = Float64List(1);
		return (doubleTryParseSpan(text_a, text_o, end, 167, size)) ? size[0] : null;
	}

	static int weight(MermaidValue? value) {
		if (value == null) {
			return 400;
		}
		if (value!.kind == 2) {
			return MathClamp.clampDoubleDoubleDouble(value!.number, 1.0, 1000.0).toInt();
		}
		if (value!.kind == 3) {
			Int32List weight = Int32List(1);
			String t14809_s;
			return (((t14809_s = value!.string) == "bold") || (t14809_s == "bolder")) ? 700 : (IntParse.tryParseStringOutInt(value!.string, weight) ? weight[0].clamp(1, 1000) : 400);
		}
		return 400;
	}
}
