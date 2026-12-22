// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class MermaidStyleKey {
	int _hash = 0;
	static final MermaidStyleKey unkeyed = MermaidStyleKey.of();
	late final String diagramType;
	IDiagramStyleRules? module = null;
	late final MermaidValue documentConfig;
	bool hasCallConfig = false;
	late final ConfigSite site;

	MermaidStyleKey.of() {
		this.initOfStringIDiagramStyleRulesConfigSiteMermaidValueBool("", null, ConfigSite(null, MermaidThemes.default_, null, false, null), PreambleConfig.none, true);
	}

	MermaidStyleKey.ofStringIDiagramStyleRulesConfigSiteMermaidValueBool(String diagramType, IDiagramStyleRules? module, ConfigSite site, MermaidValue documentConfig, bool hasCallConfig) {
		this.initOfStringIDiagramStyleRulesConfigSiteMermaidValueBool(diagramType, module, site, documentConfig, hasCallConfig);
	}

	MermaidValue? get siteConfig {
		return this.site.options;
	}

	IThemeProvider get themes {
		return this.site.themes;
	}

	bool equals(Object? obj) {
		MermaidStyleKey? other = null;
		return ((other = obj is MermaidStyleKey ? obj as MermaidStyleKey : null) != null) && ((identical(this, other!)) || (((((this._hash == other!._hash) && (this.diagramType == other!.diagramType)) && (identical(this.module, other!.module))) && this.site.sameAs(other!.site)) && ((identical(this.documentConfig, other!.documentConfig)) || this.documentConfig.equalsMermaidValue(other!.documentConfig))));
	}

	@override
	bool operator ==(Object other) => equals(other);

	int getHashCode() {
		return this._hash;
	}

	@override
	int get hashCode => getHashCode();

	void initOfStringIDiagramStyleRulesConfigSiteMermaidValueBool(String diagramType, IDiagramStyleRules? module, ConfigSite site, MermaidValue documentConfig, bool hasCallConfig) {
		this.diagramType = diagramType;
		this.module = module;
		this.site = site;
		this.documentConfig = documentConfig;
		this.hasCallConfig = hasCallConfig;
		this._hash = HashCodeCombine.combineIntIntIntIntInt(HashCodeCombine.hashString(diagramType), (module == null) ? 0 : (identityHashCode(module!)), site.hash, identityHashCode(site.themes), ConfigHash.of(documentConfig));
	}
}
