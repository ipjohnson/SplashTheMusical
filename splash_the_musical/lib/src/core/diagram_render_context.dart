// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class DiagramRenderContext {
	late final List<ILayoutEngine> _layoutEngines;
	List<MermaidDiagnostic>? _diagnostics = null;
	DateTimeOffset now = DateTimeOffset();
	bool allowRemoteImages = false;
	LookOptions look = LookOptions.default_;
	late final MermaidStyles styles;
	late final String svgId;
	late final ITextMeasurer textMeasurer;
	late final IIconProvider icons;
	late final ResourceLimits limits;
	Checkpoint checkpoint = Checkpoint();
	RenderScratch? scratch = null;
	AnimationDrawings? _drawings = null;
	bool recordDagreInputs = false;
	int mathRandomSeed = 0;

	DiagramRenderContext.ofMermaidConfigStringITextMeasurerIIconProviderIReadOnlyListResourceLimitsBoolICollectionCancellationToken(MermaidConfig config, String svgId, ITextMeasurer textMeasurer, IIconProvider icons, List<ILayoutEngine> layoutEngines, ResourceLimits limits, bool allowRemoteImages, List<MermaidDiagnostic>? diagnostics, CancellationToken cancellationToken) {
		this.initOfMermaidStylesStringITextMeasurerIIconProviderIReadOnlyListResourceLimitsBoolICollectionCheckpoint(MermaidStyles.forConfig(config ?? (throw ArgumentError("ArgumentNullException: config"))), svgId, textMeasurer, icons, layoutEngines, limits, allowRemoteImages, diagnostics, Checkpoint.start(limits, cancellationToken));
	}

	DiagramRenderContext.ofMermaidStylesStringITextMeasurerIIconProviderIReadOnlyListResourceLimitsBoolICollectionCheckpoint(MermaidStyles styles, String svgId, ITextMeasurer textMeasurer, IIconProvider icons, List<ILayoutEngine> layoutEngines, ResourceLimits limits, bool allowRemoteImages, List<MermaidDiagnostic>? diagnostics, Checkpoint checkpoint) {
		this.initOfMermaidStylesStringITextMeasurerIIconProviderIReadOnlyListResourceLimitsBoolICollectionCheckpoint(styles, svgId, textMeasurer, icons, layoutEngines, limits, allowRemoteImages, diagnostics, checkpoint);
	}

	void report(MermaidDiagnostic diagnostic) {
		if (this._diagnostics != null) {
			this._diagnostics!.add(diagnostic);
		}
	}

	MermaidConfig get config {
		return this.styles.config;
	}

	CancellationToken get cancellationToken {
		return this.checkpoint.cancellationToken;
	}

	IElkLayoutEngine? get elkEngine {
		LayoutEngines? engines = null;
		List<ILayoutEngine> t8646_p;
		return ((engines = ((t8646_p = this._layoutEngines) is LayoutEngines) ? (t8646_p as LayoutEngines?) : null) != null) ? engines!.elk : null;
	}

	bool get dagreForElk {
		List<ILayoutEngine> t8647_p;
		return ((t8647_p = this._layoutEngines) is LayoutEngines) && ((t8647_p as LayoutEngines).dagreForElk == true);
	}

	AnimationStylesheet? get animation {
		return (this._drawings == null) ? null : this._drawings!.animation;
	}

	set animation(AnimationStylesheet? value) {
		if ((value != null) || (this._drawings != null)) {
			(this._drawings = this._drawings ?? (AnimationDrawings())).animation = value;
		}
	}

	StateDrawing? get states {
		return (this._drawings == null) ? null : this._drawings!.states;
	}

	set states(StateDrawing? value) {
		if ((value != null) || (this._drawings != null)) {
			(this._drawings = this._drawings ?? (AnimationDrawings())).states = value;
		}
	}

	MessageDrawing? get messages {
		return (this._drawings == null) ? null : this._drawings!.messages;
	}

	set messages(MessageDrawing? value) {
		if ((value != null) || (this._drawings != null)) {
			(this._drawings = this._drawings ?? (AnimationDrawings())).messages = value;
		}
	}

	Set<String>? get scaled {
		return (this._drawings == null) ? null : this._drawings!.scaled;
	}

	set scaled(Set<String>? value) {
		if ((value != null) || (this._drawings != null)) {
			(this._drawings = this._drawings ?? (AnimationDrawings())).scaled = value;
		}
	}

	String? get state {
		return ((this._drawings is StatedDrawings ? this._drawings as StatedDrawings : null) == null) ? null : (this._drawings is StatedDrawings ? this._drawings as StatedDrawings : null)!.state;
	}

	set state(String? value) {
		if (value != null) {
			StatedDrawings t8649_new = StatedDrawings(value!);
			t8649_new.played = (this._drawings == null) ? null : this._drawings!.played;
			this._drawings = t8649_new;
		}
	}

	List<String>? get collapsedGroups {
		return ((this._drawings is CollapsedDrawings ? this._drawings as CollapsedDrawings : null) == null) ? null : (this._drawings is CollapsedDrawings ? this._drawings as CollapsedDrawings : null)!.groups;
	}

	set collapsedGroups(List<String>? value) {
		if ((value != null) && (!(this._drawings is StatedDrawings))) {
			CollapsedDrawings t8651_new = CollapsedDrawings(value!);
			t8651_new.played = (this._drawings == null) ? null : this._drawings!.played;
			this._drawings = t8651_new;
		}
	}

	LevelChoice? get level {
		return ((this._drawings is FocusedDrawings ? this._drawings as FocusedDrawings : null) == null) ? null : (this._drawings is FocusedDrawings ? this._drawings as FocusedDrawings : null)!.choice;
	}

	set level(LevelChoice? value) {
		AnimationDrawings? t8652_p = null;
		if ((value != null) && (!(((t8652_p = this._drawings) is StatedDrawings) || (t8652_p is CollapsedDrawings)))) {
			FocusedDrawings t8653_new = FocusedDrawings(value!);
			t8653_new.played = (this._drawings == null) ? null : this._drawings!.played;
			this._drawings = t8653_new;
		}
	}

	String? get focus {
		return (this.level == null) ? null : this.level!.focus;
	}

	DiagramAnimation? get played {
		return (this._drawings == null) ? null : this._drawings!.played;
	}

	set played(DiagramAnimation? value) {
		if (value != null) {
			(this._drawings = this._drawings ?? (AnimationDrawings())).played = value!;
		}
	}

	LayoutCheck layoutCheck() {
		Checkpoint checkpoint = this.checkpoint;
		ResourceLimits limits = this.limits;
		int nodes = 0;
		return LayoutCheck(checkpoint.isActive ? (() => checkpoint.check(0, 0)) : null, (int count) {
			nodes += count;
			ResourceGuard.nodesAfterLayout(nodes, limits);
		});
	}

	ILayoutEngine? layoutEngine(String name) {
		if (name == null) {
			throw ArgumentError("ArgumentNullException: name");
		}
		List<ILayoutEngine> t8654_l = this._layoutEngines;
		int t8655_n = t8654_l.length;
		for (int t8656_i = 0; t8656_i < t8655_n; t8656_i++) {
			ILayoutEngine engine = t8654_l[t8656_i];
			{
				if (engine.name == name) {
					return engine;
				}
			}
		}
		return null;
	}

	void initOfMermaidStylesStringITextMeasurerIIconProviderIReadOnlyListResourceLimitsBoolICollectionCheckpoint(MermaidStyles styles, String svgId, ITextMeasurer textMeasurer, IIconProvider icons, List<ILayoutEngine> layoutEngines, ResourceLimits limits, bool allowRemoteImages, List<MermaidDiagnostic>? diagnostics, Checkpoint checkpoint) {
		if (styles == null) {
			throw ArgumentError("ArgumentNullException: styles");
		}
		if (svgId == null) {
			throw ArgumentError("ArgumentNullException: svgId");
		}
		if (textMeasurer == null) {
			throw ArgumentError("ArgumentNullException: textMeasurer");
		}
		if (icons == null) {
			throw ArgumentError("ArgumentNullException: icons");
		}
		if (layoutEngines == null) {
			throw ArgumentError("ArgumentNullException: layoutEngines");
		}
		if (limits == null) {
			throw ArgumentError("ArgumentNullException: limits");
		}
		this.styles = styles;
		this.svgId = svgId;
		this.textMeasurer = textMeasurer;
		this.icons = icons;
		this._layoutEngines = layoutEngines;
		this.limits = limits;
		this.allowRemoteImages = allowRemoteImages;
		this._diagnostics = diagnostics;
		this.checkpoint = checkpoint;
		this.now = limits.timeProvider.getUtcNow();
	}
}
