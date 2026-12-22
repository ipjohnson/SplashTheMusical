// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class SequencePalette {
	List<MermaidValue>? _borders = null;
	List<MermaidValue>? _backgrounds = null;
	MermaidValue? _mainBackground = null;
	final Map<(int, bool), String?> _classes = <(int, bool), String?>{};
	final List<CssRule> _rules = <CssRule>[];
	bool enabled = false;

	SequencePalette(MermaidConfig config) {
		if (config == null) {
			throw ArgumentError("ArgumentNullException: config");
		}
		MermaidValue? options = config.themeVariables;
		MermaidValue? option(String name) => ((options != null) && (options!.kind == 5)) ? options!.getItem(name) : null;
		if (!SequenceStyles.isColorTheme(config)) {
			return;
		}
		MermaidValue? borders = option("borderColorArray");
		this._borders = (((borders != null) && (borders!.kind == 4)) && (borders!.items.length > 0)) ? borders!.items : null;
		MermaidValue? backgrounds = option("bkgColorArray");
		this._backgrounds = (((backgrounds != null) && (backgrounds!.kind == 4)) && (backgrounds!.items.length > 0)) ? backgrounds!.items : null;
		this._mainBackground = option("mainBkg");
		this.enabled = true;
	}

	List<CssRule> get rules {
		return this._rules;
	}

	String? actor(int index) {
		return this.classOf(index, false);
	}

	String? activation(int index) {
		return this.classOf(index, true);
	}

	String? classOf(int index, bool activation) {
		if (!this.enabled) {
			return null;
		}
		List<String?> known = List<String?>.filled(1, null);
		if (dictionaryTryGetValue<(int, bool), String?>(this._classes, (index, activation), known, null)) {
			return known[0];
		}
		List<MermaidValue>? borders = null;
		CssDeclaration? stroke = ((borders = this._borders) != null) ? CssDeclaration.fromThemeStringMermaidValueString("stroke", borders![index.remainder(borders!.length)], "") : null;
		List<MermaidValue>? backgrounds = null;
		MermaidValue? fillValue = ((backgrounds = this._backgrounds) != null) ? backgrounds![index.remainder(backgrounds!.length)] : (activation ? this._mainBackground : null);
		CssDeclaration? fill = (fillValue == null) ? null : CssDeclaration.fromThemeStringMermaidValueString("fill", fillValue!, "");
		String? name = null;
		if ((stroke != null) || (fill != null)) {
			name = "stm-style-${this._rules.length.toString()}";
			this._rules.add(CssStyleRule.ofCssSelectorCssDeclarationSpan(CssSelector.parse(".${name!}"), <CssDeclaration?>[stroke, fill], 0, 2));
		}
		this._classes[(index, activation)] = name;
		return name;
	}
}
