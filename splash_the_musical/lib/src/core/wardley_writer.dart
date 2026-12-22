// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class WardleyWriter {

	static void write(WardleyDocument document, StringBuffer output) {
		if (document == null) {
			throw ArgumentError("ArgumentNullException: document");
		}
		if (output == null) {
			throw ArgumentError("ArgumentNullException: output");
		}
		String? error = null;
		if ((error = WardleyParser.populateError(document)) != null) {
			throw ArgumentError("ArgumentException");
		}
		StringBuffer body = StringBuffer();
		(body..write("wardley-beta\n" ?? ""));
		WardleyWriter.writeTitleAndAccessibility(body, document);
		WardleySize? t17678_p;
		if ((t17678_p = document.size) != null) {
			(((body..write("  " ?? "")))..write("size [" ?? ""));
			WardleyWriter.writeInt(body, t17678_p!.width);
			(body..write(", " ?? ""));
			WardleyWriter.writeInt(body, t17678_p!.height);
			(body..write("]\n" ?? ""));
		}
		WardleyWriter.writeStages(body, document.stages);
		List<WardleyAnchor> t17679_l = document.anchors;
		int t17680_n = t17679_l.length;
		for (int t17681_i = 0; t17681_i < t17680_n; t17681_i++) {
			WardleyAnchor anchor = t17679_l[t17681_i];
			{
				(((body..write("  " ?? "")))..write("anchor " ?? ""));
				WardleyWriter.writeName(body, anchor.name, true);
				WardleyWriter.writePosition(body, anchor.visibility, anchor.evolution);
				(body..writeCharCode(10));
			}
		}
		List<WardleyComponent> t17682_l = document.components;
		int t17683_n = t17682_l.length;
		for (int t17684_i = 0; t17684_i < t17683_n; t17684_i++) {
			WardleyComponent component = t17682_l[t17684_i];
			{
				WardleyWriter.writeComponent(body, component);
			}
		}
		List<WardleyPipeline> t17685_l = document.pipelines;
		int t17686_n = t17685_l.length;
		for (int t17687_i = 0; t17687_i < t17686_n; t17687_i++) {
			WardleyPipeline pipeline = t17685_l[t17687_i];
			{
				WardleyWriter.writePipeline(body, pipeline);
			}
		}
		List<WardleyNote> t17688_l = document.notes;
		int t17689_n = t17688_l.length;
		for (int t17690_i = 0; t17690_i < t17689_n; t17690_i++) {
			WardleyNote note = t17688_l[t17690_i];
			{
				(((body..write("  " ?? "")))..write("note " ?? ""));
				PieWriter.writeLabel(body, note.text);
				WardleyWriter.writePosition(body, note.visibility, note.evolution);
				(body..writeCharCode(10));
			}
		}
		WardleyPosition? t17691_p;
		if ((t17691_p = document.annotationsBox) != null) {
			(((body..write("  " ?? "")))..write("annotations" ?? ""));
			WardleyWriter.writePosition(body, t17691_p!.visibility, t17691_p!.evolution);
			(body..writeCharCode(10));
		}
		List<WardleyAnnotation> t17692_l = document.annotations;
		int t17693_n = t17692_l.length;
		for (int t17694_i = 0; t17694_i < t17693_n; t17694_i++) {
			WardleyAnnotation annotation = t17692_l[t17694_i];
			{
				(((body..write("  " ?? "")))..write("annotation " ?? ""));
				WardleyWriter.writeInt(body, annotation.number);
				(body..writeCharCode(44));
				WardleyWriter.writePosition(body, annotation.visibility, annotation.evolution);
				(body..writeCharCode(32));
				PieWriter.writeLabel(body, annotation.text);
				(body..writeCharCode(10));
			}
		}
		WardleyWriter.writeAccelerators(body, "accelerator ", document.accelerators);
		WardleyWriter.writeAccelerators(body, "deaccelerator ", document.deaccelerators);
		List<WardleyLink> t17695_l = document.links;
		int t17696_n = t17695_l.length;
		for (int t17697_i = 0; t17697_i < t17696_n; t17697_i++) {
			WardleyLink link = t17695_l[t17697_i];
			{
				WardleyWriter.writeLink(body, link);
			}
		}
		List<WardleyEvolve> t17698_l = document.evolves;
		int t17699_n = t17698_l.length;
		for (int t17700_i = 0; t17700_i < t17699_n; t17700_i++) {
			WardleyEvolve evolve = t17698_l[t17700_i];
			{
				(((body..write("  " ?? "")))..write("evolve " ?? ""));
				WardleyWriter.writeName(body, evolve.component, true);
				(body..writeCharCode(32));
				WardleyWriter.writeDecimal(body, evolve.target);
				(body..writeCharCode(10));
			}
		}
		String written = body.toString();
		if ((written.contains("\ufb02\u00b0") || written.contains("\u00b6\u00df")) || (!PieWriter.survives(written))) {
			throw ArgumentError("ArgumentException");
		}
		(output..write(written ?? ""));
	}

	static void writeTitleAndAccessibility(StringBuffer body, WardleyDocument document) {
		String? title = null;
		if ((title = document.diagramTitle) != null) {
			String line = (title!.length > 0) ? "title ${title!}" : "title";
			WardleyWriter.checkLine(line, title!, 33);
			(((((body..write("  " ?? "")))..write(line ?? "")))..writeCharCode(10));
		}
		String? accTitle = null;
		if ((accTitle = document.accessibilityTitle) != null) {
			WardleyWriter.checkLine("accTitle: ${accTitle!}", accTitle!, 32);
		}
		String? accDescr = null;
		if ((accDescr = document.accessibilityDescription) != null) {
			WardleyWriter.checkLine((CharSpan.indexOfAnyCharSpanCharChar(chars(accDescr!), 0, accDescr!.length, 13, 10) < 0) ? "accDescr: ${accDescr!}" : "accDescr {\n${accDescr!}\n}", accDescr!, 31);
		}
		PreambleWriter.writeAccessibility(body, document, "  ");
	}

	static void writeStages(StringBuffer body, List<WardleyStage> stages) {
		if (stages.length == 0) {
			return;
		}
		if (stages.length == 1) {
			throw ArgumentError("ArgumentException: An evolution statement has two stages or more.");
		}
		(((body..write("  " ?? "")))..write("evolution " ?? ""));
		for (int i = 0; i < stages.length; i++) {
			WardleyStage stage = stages[i] ?? (throw ArgumentError("ArgumentException: A stage is null."));
			if (i > 0) {
				(body..write(" -> " ?? ""));
			}
			WardleyWriter.writeName(body, stage.name, true);
			double? t17704_p;
			if ((t17704_p = stage.boundary) != null) {
				(body..writeCharCode(64));
				WardleyWriter.writeDecimal(body, t17704_p!);
			}
			String? second = null;
			if ((second = stage.secondName) != null) {
				(body..write(" / " ?? ""));
				WardleyWriter.writeName(body, second!, true);
			}
		}
		(body..writeCharCode(10));
	}

	static void writeComponent(StringBuffer body, WardleyComponent component) {
		(((body..write("  " ?? "")))..write("component " ?? ""));
		WardleyWriter.writeName(body, component.name, true);
		WardleyWriter.writePosition(body, component.visibility, component.evolution);
		WardleyWriter.writeLabel(body, component.label);
		int? t17706_p;
		if ((t17706_p = component.strategy) != null) {
			(body..write(((t17706_p! == 0) ? " (build)" : ((t17706_p! == 1) ? " (buy)" : ((t17706_p! == 2) ? " (outsource)" : ((t17706_p! == 3) ? " (market)" : (throw ArgumentError("ArgumentException")))))) ?? ""));
		}
		if (component.inertia) {
			(body..write(" inertia" ?? ""));
		}
		(body..writeCharCode(10));
	}

	static void writePipeline(StringBuffer body, WardleyPipeline pipeline) {
		if (pipeline.components.length == 0) {
			throw ArgumentError("ArgumentException");
		}
		(((body..write("  " ?? "")))..write("pipeline " ?? ""));
		WardleyWriter.writeName(body, pipeline.parent, true);
		(body..write(" {\n" ?? ""));
		List<WardleyPipelineComponent> t17707_l = pipeline.components;
		int t17708_n = t17707_l.length;
		for (int t17709_i = 0; t17709_i < t17708_n; t17709_i++) {
			WardleyPipelineComponent component = t17707_l[t17709_i];
			{
				(((((body..write("  " ?? "")))..write("  " ?? "")))..write("component " ?? ""));
				WardleyWriter.writeName(body, component.name, true);
				(body..write(" [" ?? ""));
				WardleyWriter.writeDecimal(body, component.evolution);
				(body..writeCharCode(93));
				WardleyWriter.writeLabel(body, component.label);
				(body..writeCharCode(10));
			}
		}
		(((body..write("  " ?? "")))..write("}\n" ?? ""));
	}

	static void writeAccelerators(StringBuffer body, String keyword, List<WardleyAccelerator> accelerators) {
		List<WardleyAccelerator> t17710_l = accelerators;
		int t17711_n = t17710_l.length;
		for (int t17712_i = 0; t17712_i < t17711_n; t17712_i++) {
			WardleyAccelerator accelerator = t17710_l[t17712_i];
			{
				(((body..write("  " ?? "")))..write(keyword ?? ""));
				WardleyWriter.writeName(body, accelerator.name, true);
				WardleyWriter.writePosition(body, accelerator.visibility, accelerator.evolution);
				(body..writeCharCode(10));
			}
		}
	}

	static void writeLink(StringBuffer body, WardleyLink link) {
		(body..write("  " ?? ""));
		WardleyWriter.writeName(body, link.from, true);
		WardleyWriter.writePort(body, link.fromPort);
		int? t17713_s = link.arrow;
		if (((((t17713_s == null) || ((t17713_s != null) && (t17713_s! == 0))) || ((t17713_s != null) && (t17713_s! == 1))) || ((t17713_s != null) && (t17713_s! == 2))) || ((t17713_s != null) && (t17713_s! == 3))) {
			if ((link.arrowLabel != null) || (link.arrowFlow != null)) {
				throw ArgumentError("ArgumentException: Only a flow arrow has a label and a direction.");
			}
			if (link.arrow != null) {
				((body..writeCharCode(32))..write(WardleyData.arrowText(link) ?? ""));
			}
		} else if ((t17713_s != null) && (t17713_s! == 4)) {
			String? label = null;
			if ((((label = link.arrowLabel) == null) || label!.contains(String.fromCharCode(39))) || (link.arrowFlow == null)) {
				throw ArgumentError("ArgumentException: A flow arrow has a direction and a label without '.");
			}
			((body..writeCharCode(32))..write(WardleyData.arrowText(link) ?? ""));
		} else {
			throw ArgumentError("ArgumentException");
		}
		(body..writeCharCode(32));
		WardleyWriter.writeName(body, link.to, (link.arrow != null) || (link.fromPort != null));
		WardleyWriter.writePort(body, link.toPort);
		String? text = null;
		if ((text = link.label) != null) {
			if ((CharSpan.indexOfAnyCharSpanCharChar(chars(text!), 0, text!.length, 10, 13) >= 0) || ((text!.length > 0) && (PreambleParser.isSpace(text!.codeUnitAt(0)) || PreambleParser.isSpace(text!.codeUnitAt(text!.length - 1))))) {
				throw ArgumentError("ArgumentException");
			}
			(((body..write(" ; " ?? "")))..write(text! ?? ""));
		}
		(body..writeCharCode(10));
	}

	static void writePort(StringBuffer body, int? port) {
		if (port != null) {
			(body..write(((port! == 0) ? " +>" : ((port! == 1) ? " +<" : ((port! == 2) ? " +<>" : (throw ArgumentError("ArgumentException"))))) ?? ""));
		}
	}

	static void writeLabel(StringBuffer body, WardleyOffset? label) {
		if (label == null) {
			return;
		}
		(body..write(" label [" ?? ""));
		WardleyWriter.writeSigned(body, label!.x);
		(body..write(", " ?? ""));
		WardleyWriter.writeSigned(body, label!.y);
		(body..writeCharCode(93));
	}

	static void writeSigned(StringBuffer body, double value) {
		if (DoubleTests.isNegative(value)) {
			(body..writeCharCode(45));
		}
		WardleyWriter.writeInt(body, value.abs());
	}

	static void writePosition(StringBuffer body, double visibility, double evolution) {
		(body..write(" [" ?? ""));
		WardleyWriter.writeDecimal(body, visibility);
		(body..write(", " ?? ""));
		WardleyWriter.writeDecimal(body, evolution);
		(body..writeCharCode(93));
	}

	static void writeName(StringBuffer body, String name, bool bare) {
		if (name == null) {
			throw ArgumentError("ArgumentNullException: name");
		}
		if ((((bare && (name.length > 0)) && (WardleyLexer.name(chars(name), 0, name.length) == name.length)) && (WardleyLexer.strategy(chars(name), 0, name.length) == 0)) && (WardleyLexer.keyword(chars(name), 0, name.length, Int32List(1)) == 0)) {
			(body..write(name ?? ""));
			return;
		}
		PieWriter.writeLabel(body, name);
	}

	static void writeDecimal(StringBuffer body, double value) {
		if (value.isNaN || DoubleTests.isNegative(value)) {
			throw ArgumentError("ArgumentException");
		}
		int start = body.length;
		PieWriter.writeNumber(body, value);
		if (StringBuilderMembers.substring(body, start, body.length - start).indexOf(String.fromCharCode(46)) < 0) {
			(body..write(".0" ?? ""));
		}
	}

	static void writeInt(StringBuffer body, double value) {
		if (DoubleTests.isNegative(value) || (!(DoubleTests.isInteger(value) || (value == double.infinity)))) {
			throw ArgumentError("ArgumentException");
		}
		PieWriter.writeNumber(body, value);
	}

	static void checkLine(String statement, String value, int kind) {
		PooledChars read = PooledChars.ofInt(statement.length);
		try {
			int length = (kind == 33) ? CommonTerminals.title(chars(statement), 0, statement.length) : ((kind == 32) ? CommonTerminals.accTitle(chars(statement), 0, statement.length) : CommonTerminals.accDescr(chars(statement), 0, statement.length));
			if (length == statement.length) {
				if (kind == 33) {
					CommonTerminals.titleValue(chars(statement), 0, statement.length, read);
				} else if (kind == 32) {
					CommonTerminals.accTitleValue(chars(statement), 0, statement.length, read);
				} else {
					CommonTerminals.accDescrValue(chars(statement), 0, statement.length, read);
				}
			}
			bool t17721_b = length != statement.length;
			if (!t17721_b) {
				int t17720_p = read.asSpan();
				Uint16List t17717_a = read._items ?? emptyU16;
				int t17718_o = t17720_p ~/ 67108864;
				int t17719_n = t17720_p % 67108864;
				t17721_b = !CharSpan.sequenceEqual(t17717_a, t17718_o, t17719_n, chars(value), 0, value.length);
			}
			if (t17721_b) {
				throw ArgumentError("ArgumentException");
			}
		} finally {
			read.dispose();
		}
	}
}
