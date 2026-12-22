// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class WardleyRendererDrawing {
	late SvgWriter svg;
	late String svgId;
	AnimationStylesheet? animation = null;
	StateDrawing? states = null;
	MessageDrawing? messages = null;
	Set<String>? scaled = null;

	WardleyRendererDrawing(SvgWriter svg, String svgId, AnimationStylesheet? animation, StateDrawing? states, MessageDrawing? messages, Set<String>? scaled) {
		this.svg = svg;
		this.svgId = svgId;
		this.animation = animation;
		this.states = states;
		this.messages = messages;
		this.scaled = scaled;
	}

	void write(IWardleyShape shape) {
		WardleyGroup? group = null;
		if ((group = shape is WardleyGroup ? shape as WardleyGroup : null) == null) {
			WardleyRenderer.write(this.svg, shape, this.svgId, false);
			return;
		}
		this.svg.startElementString("g");
		WardleyRenderer.class_(this.svg, group!.class_);
		int at = 0;
		while (at < group!.children.length) {
			String? owner = group!.children[at].owner;
			int end = at + 1;
			while (((owner != null) && (end < group!.children.length)) && (group!.children[end].owner == owner!)) {
				end++;
			}
			if (owner == null) {
				this.write(group!.children[at]);
			} else {
				this.writeRun(group!.children, at, end, owner!);
			}
			at = end;
		}
		this.svg.endElement();
	}

	void writeRun(List<IWardleyShape> shapes, int start, int end, String owner) {
		this.svg.beginLayer(owner);
		bool classed = AnimationStylesheet.startGroup(this.svg, (this.animation == null) ? null : this.animation!.classOf(owner, 0));
		WardleyLine? edge = null;
		for (int i = start; i < end; i++) {
			WardleyLine? line = null;
			String? t17662_p;
			IWardleyShape t17661_p;
			if (((line = ((t17661_p = shapes[i]) is WardleyLine) ? (t17661_p as WardleyLine?) : null) != null) && ((((t17662_p = line!.class_) == "wardley-trend") || (t17662_p == "wardley-link")) || (t17662_p == "wardley-link wardley-link--dashed"))) {
				edge = line!;
				WardleyRenderer.write(this.svg, line!, this.svgId, classed);
				if (classed) {
					this.animation!.writeTravels(this.svg, owner);
				}
			} else {
				this.write(shapes[i]);
			}
			WardleyGroup? scaledGroup = null;
			IWardleyShape t17663_p;
			if (((((scaledGroup = ((t17663_p = shapes[i]) is WardleyGroup) ? (t17663_p as WardleyGroup?) : null) != null) && (scaledGroup!.extent != null)) && (this.scaled != null)) && this.scaled!.contains(owner)) {
				AnimationStylesheet.writeExtent(this.svg, scaledGroup!.extent!);
			}
		}
		AnimationStylesheet.endGroup(this.svg, classed);
		this.svg.endLayer();
		String? path = null;
		if ((edge != null) && ((path = WardleyAnimation.pathData(edge!)) != null)) {
			if (this.states != null) {
				this.states!.writeLink(this.svg, owner, path!, edge!.strokeWidth, edge!.dashArray);
			}
			if (this.messages != null) {
				this.messages!.writeLink(this.svg, owner);
			}
		}
	}

	void writeAfter(WardleyGroup map) {
		List<WardleyGroup> nodes = <WardleyGroup>[];
		List<String> edges = <String>[];
		Set<String> seen = <String>{};
		List<IWardleyShape> t17665_l = WardleyAnimation.shapes(map);
		int t17666_n = t17665_l.length;
		for (int t17667_i = 0; t17667_i < t17666_n; t17667_i++) {
			IWardleyShape shape = t17665_l[t17667_i];
			{
				WardleyGroup? node = null;
				if ((((node = shape is WardleyGroup ? shape as WardleyGroup : null) != null) && (node!.nodeId != null)) && (node!.mark != null)) {
					nodes.add(node!);
				} else {
					WardleyLine? ownedLine = null;
					String? owner = null;
					if ((((ownedLine = shape is WardleyLine ? shape as WardleyLine : null) != null) && ((owner = ownedLine!.owner) != null)) && seen.add(owner!)) {
						edges.add(owner!);
					}
				}
			}
		}
		if ((this.states != null) && nodes.any((WardleyGroup n) => this.states!.drawsString(n.nodeId!))) {
			this.svg.startElementSvgName(SvgName.G);
			this.svg.writeAttributeSvgNameString(SvgName.Class, "stm-states");
			List<WardleyGroup> t17671_l = nodes;
			int t17672_n = t17671_l.length;
			for (int t17673_i = 0; t17673_i < t17672_n; t17673_i++) {
				WardleyGroup node = t17671_l[t17673_i];
				{
					ShapeBounds box = node.mark!;
					this.states!.writeOn(this.svg, node.nodeId!, (box.minX + box.maxX) / 2.0, (box.minY + box.maxY) / 2.0, box.width, box.height);
				}
			}
			this.svg.endElement();
		}
		if ((this.messages != null) && edges.any(this.messages!.drawsTokens)) {
			this.svg.startElementSvgName(SvgName.G);
			this.svg.writeAttributeSvgNameString(SvgName.Class, "stm-tokens");
			List<String> t17674_l = edges;
			int t17675_n = t17674_l.length;
			for (int t17676_i = 0; t17676_i < t17675_n; t17676_i++) {
				String edge = t17674_l[t17676_i];
				{
					this.messages!.writeTokens(this.svg, edge);
				}
			}
			this.svg.endElement();
		}
	}
}
