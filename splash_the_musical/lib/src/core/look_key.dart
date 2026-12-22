// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class LookKey {

	static KeyComparer<IDiagramLook> get comparer {
		return LookKeyLookComparer.instance;
	}

	static bool same(IDiagramLook? x, IDiagramLook? y) {
		if (identical(x, y)) {
			return true;
		}
		StmLook? a = null;
		StmLook? b = null;
		if (((a = x is StmLook ? x as StmLook : null) != null) && ((b = y is StmLook ? y as StmLook : null) != null)) {
			return (a!.designHash == b!.designHash) && (a!.design == b!.design);
		}
		ColorSchemeLook? c = null;
		ColorSchemeLook? d = null;
		if (((c = x is ColorSchemeLook ? x as ColorSchemeLook : null) != null) && ((d = y is ColorSchemeLook ? y as ColorSchemeLook : null) != null)) {
			return ((c!.name == d!.name) && (c!.colors == d!.colors)) && (c!.options == d!.options);
		}
		return false;
	}

	static int hash(IDiagramLook look) {
		StmLook? stm = null;
		ColorSchemeLook? scheme = null;
		return ((stm = look is StmLook ? look as StmLook : null) != null) ? stm!.designHash : (((scheme = look is ColorSchemeLook ? look as ColorSchemeLook : null) != null) ? HashCodeCombine.combineIntIntInt(HashCodeCombine.hashString(scheme!.name), HashCodeCombine.combineIntIntIntIntInt(HashCodeCombine.hashString(scheme!.colors.background), HashCodeCombine.hashString(scheme!.colors.foreground), HashCodeCombine.hashString(scheme!.colors.accent), HashCodeCombine.hashString(scheme!.colors.line), HashCodeCombine.hashString(scheme!.colors.muted)), HashCodeCombine.combineIntIntIntIntIntIntIntInt(scheme!.options.opaqueEdgeLabels ? 1 : 0, scheme!.options.separateEdgeLabels ? 1 : 0, scheme!.options.compactOutput ? 1 : 0, (scheme!.options.cornerRadius == null) ? 0 : HashCodeCombine.hashDouble(scheme!.options.cornerRadius!), HashCodeCombine.hashDouble(scheme!.options.layeredSpacing), (scheme!.options.shadow == null) ? 0 : HashCodeCombine.combineIntIntIntIntIntIntIntInt(HashCodeCombine.hashDouble(scheme!.options.shadow!.offsetX), HashCodeCombine.hashDouble(scheme!.options.shadow!.offsetY), HashCodeCombine.hashDouble(scheme!.options.shadow!.blur), HashCodeCombine.hashString(scheme!.options.shadow!.color), HashCodeCombine.hashDouble(scheme!.options.shadow!.opacity), HashCodeCombine.hashString(scheme!.options.shadow!.activeColor), HashCodeCombine.hashDouble(scheme!.options.shadow!.activeOpacity), HashCodeCombine.hashDouble(scheme!.options.shadow!.activeBlur)), (scheme!.options.sheen == null) ? 0 : HashCodeCombine.combineIntIntIntInt(HashCodeCombine.hashDouble(scheme!.options.sheen!.topOpacity), HashCodeCombine.hashDouble(scheme!.options.sheen!.bottomOpacity), HashCodeCombine.hashString(scheme!.options.sheen!.color), HashCodeCombine.hashString(scheme!.options.sheen!.bottomColor)), scheme!.options.handDrawnDetail)) : (identityHashCode(look)));
	}
}
