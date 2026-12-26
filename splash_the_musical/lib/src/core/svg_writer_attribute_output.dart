// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class SvgWriterAttributeOutput extends SvgWriterOutputMode {
	final AttributeStyles Styles = AttributeStyles();
	final CssDocument Elements = CssDocument();
	late final ResolvedAttributes Resolved;
	final Map<String, RecordedMarker> Markers = <String, RecordedMarker>{};
	final Set<String> Unresolved = <String>{};
	final List<ComputedStyle> MarkerStyles = <ComputedStyle>[];
	TextPlacement? _text = null;
	PooledBufferWriter? _document = null;
	PooledBufferWriter? _target = null;
	PooledBufferWriter? RecordingTarget = null;
	int RecordingDepth = -1;
	List<CssElement?> Nodes = List<CssElement?>.filled(16, null);
	List<String?> OutputNames = List<String?>.filled(16, null);
	List<SvgWriterMarkerUse?> Uses = List<SvgWriterMarkerUse?>.filled(16, null);
	List<Affine?> Matrices = List<Affine?>.filled(16, null);
	List<bool> Isolates = List<bool>.filled(16, false);
	bool TextPending = false;
	int SkipDepth = -1;
	int DefinitionsDepth = -1;
	LayerRecording? Layers = null;
	bool HoldsText = false;
	int ClipCount = 0;
	bool RootWaiting = false;
	PooledBufferWriter? Waiting = null;
	final List<RecordedMarker> _recorded = <RecordedMarker>[];
	int _recordedUsed = 0;

	SvgWriterAttributeOutput() {
		this.Resolved = ResolvedAttributes(this.Elements);
	}

	TextPlacement get text {
		return this._text!;
	}

	set text(TextPlacement value) {
		this._text = value;
	}

	PooledBufferWriter get document {
		return this._document!;
	}

	set document(PooledBufferWriter value) {
		this._document = value;
	}

	PooledBufferWriter get target {
		return this._target!;
	}

	set target(PooledBufferWriter value) {
		this._target = value;
	}

	int get retainedBytes {
		return ((this.Elements.retainedBytes + ((this.Waiting == null) ? 0 : this.Waiting!.capacity)) + ((this.Nodes.length) * (((3 * 8) + 48) + 1))) + this.recordedBytes();
	}

	int recordedBytes() {
		int bytes = 0;
		List<RecordedMarker> t22509_l = this._recorded;
		int t22510_n = t22509_l.length;
		for (int t22511_i = 0; t22511_i < t22510_n; t22511_i++) {
			RecordedMarker recorded = t22509_l[t22511_i];
			{
				bytes = CheckedMath.addLongLong(CheckedMath.addLongLong(bytes, recorded.content.capacity), 128);
			}
		}
		return bytes;
	}

	RecordedMarker readMarker(CssElement node) {
		RecordedMarker? reuse = (this._recordedUsed < this._recorded.length) ? this._recorded[this._recordedUsed] : null;
		(Uint16List, int, int) t22515_r = node.id;
		Uint16List t22512_a = t22515_r.$1;
		int t22513_o = t22515_r.$2;
		int t22514_n = t22515_r.$3;
		RecordedMarker marker = RecordedMarker.read(node, this.Styles.intern(t22512_a, t22513_o, t22514_n), reuse);
		if (reuse == null) {
			this._recorded.add(marker);
		}
		this._recordedUsed++;
		return marker;
	}

	void start(PooledBufferWriter document, TextPlacement text) {
		this.document = document;
		this.target = document;
		this.text = text;
		this.RecordingTarget = null;
		this.RecordingDepth = -1;
		this.SkipDepth = -1;
		this.DefinitionsDepth = -1;
		this.Layers = null;
		this.HoldsText = false;
		this.TextPending = false;
		this.ClipCount = 0;
		this.RootWaiting = false;
		if (this.Waiting != null) {
			this.Waiting!.reset();
		}
		this.Resolved.clear();
		this.Elements.clear();
		this.clearMarkers();
	}

	void clearMarkers() {
		List<ComputedStyle> t22516_l = this.MarkerStyles;
		int t22517_n = t22516_l.length;
		for (int t22518_i = 0; t22518_i < t22517_n; t22518_i++) {
			ComputedStyle style = t22516_l[t22518_i];
			{
				this.Elements.freeComputedStyle(style);
			}
		}
		this.MarkerStyles.clear();
		this.Markers.clear();
		this._recordedUsed = 0;
	}

	void release() {
		this._document = null;
		this._target = null;
		this._text = null;
		this.RecordingTarget = null;
		this.Layers = null;
		this.clearMarkers();
		this.Unresolved.clear();
		this.Resolved.clear();
		this.Elements.clear();
		this.Nodes.fillRange(0, this.Nodes.length, null);
		this.Uses.fillRange(0, this.Uses.length, null);
		if (this.Waiting != null) {
			this.Waiting!.reset();
		}
	}
}
