// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class C4Layout extends DiagramLayout {
	late List<CssRule> _elementRules;
	late final List<C4Drawing> drawings;
	late final List<C4RelDrawing> rels;
	C4TextLine? title = null;

	C4Layout(double width, double? height, SvgViewBox viewBox, List<C4Drawing> drawings, List<C4RelDrawing> rels, C4TextLine? title) : super(width, height) {
		this.viewBox = viewBox;
		this.drawings = drawings;
		this.rels = rels;
		this.title = title;
		List<CssRule> rules = <CssRule>[];
		List<C4Drawing> t7596_l = drawings;
		int t7597_n = t7596_l.length;
		for (int t7598_i = 0; t7598_i < t7597_n; t7598_i++) {
			C4Drawing drawing = t7596_l[t7598_i];
			{
				C4ShapeDrawing? shape = null;
				CssDeclaration? color = null;
				if (((shape = drawing is C4ShapeDrawing ? drawing as C4ShapeDrawing : null) != null) && ((color = CssDeclaration.fromSource(chars("color:${shape!.fontColor}"), 0, "color:${shape!.fontColor}".length, false)) != null)) {
					shape!.styleClass = "stm-style-${rules.length.toString()}";
					rules.add(CssStyleRule.ofCssSelectorCssDeclarationSpan(CssSelector.parse(".${shape!.styleClass!}"), <CssDeclaration?>[color!], 0, 1));
				}
			}
		}
		this._elementRules = rules;
	}

	@override
	List<CssRule> get elementRules {
		return this._elementRules;
	}
}
