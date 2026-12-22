// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../viewer.dart';

final class Camera {
	double scale = 0.0;
	double offsetX = 0.0;
	double offsetY = 0.0;

	Camera(double Scale, double OffsetX, double OffsetY) {
		this.scale = Scale;
		this.offsetX = OffsetX;
		this.offsetY = OffsetY;
	}

	Camera._copy(Camera other) {
		this.scale = other.scale;
		this.offsetX = other.offsetX;
		this.offsetY = other.offsetY;
	}

	Camera copy() {
		return Camera._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is Camera && (this.scale == other.scale || (this.scale.isNaN && other.scale.isNaN)) && (this.offsetX == other.offsetX || (this.offsetX.isNaN && other.offsetX.isNaN)) && (this.offsetY == other.offsetY || (this.offsetY.isNaN && other.offsetY.isNaN));
	}

	@override
	int get hashCode => Object.hash(this.scale, this.offsetX, this.offsetY);

	static Camera get identity {
		return Camera(1.0, 0.0, 0.0);
	}

	ViewerPoint toScreen(double x, double y) {
		return ViewerPoint((x * this.scale) + this.offsetX, (y * this.scale) + this.offsetY);
	}

	ViewerPoint toDiagram(double x, double y) {
		return ViewerPoint((x - this.offsetX) / this.scale, (y - this.offsetY) / this.scale);
	}

	ViewerRect visible(ViewerSize viewport) {
		ViewerPoint corner = this.toDiagram(0.0, 0.0);
		return ViewerRect(corner.x, corner.y, viewport.width / this.scale, viewport.height / this.scale);
	}

	Camera pan(double dx, double dy) {
		return Camera(this.scale, this.offsetX + dx, this.offsetY + dy);
	}

	Camera zoomAbout(double factor, double x, double y, CameraLimits limits) {
		if ((!(factor > 0.0)) || factor.isInfinite) {
			return this;
		}
		double scale = this.scale * factor;
		scale = (factor > 1.0) ? math.min(scale, math.max(limits.maxScale, this.scale)) : math.max(scale, math.min(limits.minScale, this.scale));
		return this.about(scale, x, y);
	}

	Camera scaleAbout(double scale, double x, double y, CameraLimits limits) {
		if ((!(scale > 0.0)) || scale.isInfinite) {
			return this;
		}
		return this.about(math.min(math.max(scale, limits.minScale), limits.maxScale), x, y);
	}

	static Camera fit(ViewerRect bounds, ViewerSize viewport, double padding, CameraLimits limits) {
		double width = math.max(viewport.width - (2.0 * padding), 0.0);
		double height = math.max(viewport.height - (2.0 * padding), 0.0);
		double boundsWidth = math.max(bounds.width, 0.0);
		double boundsHeight = math.max(bounds.height, 0.0);
		double scale;
		if ((boundsWidth > 0.0) && (boundsHeight > 0.0)) {
			scale = math.min(width / boundsWidth, height / boundsHeight);
		} else if (boundsWidth > 0.0) {
			scale = width / boundsWidth;
		} else if (boundsHeight > 0.0) {
			scale = height / boundsHeight;
		} else {
			scale = 1.0;
		}
		scale = math.min(scale, limits.maxScale);
		if (!(scale > 0.0)) {
			scale = limits.minScale;
		}
		double centreX = bounds.x + (boundsWidth / 2.0);
		double centreY = bounds.y + (boundsHeight / 2.0);
		return Camera(scale, (viewport.width / 2.0) - (centreX * scale), (viewport.height / 2.0) - (centreY * scale));
	}

	Camera holding(ViewerPoint from, ViewerPoint to) {
		return Camera(this.scale, this.offsetX + ((from.x - to.x) * this.scale), this.offsetY + ((from.y - to.y) * this.scale));
	}

	Camera reveal(ViewerRect box, ViewerSize viewport, double padding, CameraLimits limits) {
		double width = math.max(box.width, 0.0) * this.scale;
		double height = math.max(box.height, 0.0) * this.scale;
		if (((width + (2.0 * padding)) > viewport.width) || ((height + (2.0 * padding)) > viewport.height)) {
			return Camera.fit(box, viewport, padding, limits);
		}
		double dx = Camera.revealAxis((box.x * this.scale) + this.offsetX, width, viewport.width, padding);
		double dy = Camera.revealAxis((box.y * this.scale) + this.offsetY, height, viewport.height, padding);
		return ((dx == 0.0) && (dy == 0.0)) ? this : (Camera(this.scale, this.offsetX + dx, this.offsetY + dy));
	}

	static double revealAxis(double start, double length, double viewport, double padding) {
		if (start < padding) {
			return padding - start;
		}
		double over = (start + length) - (viewport - padding);
		return (over > 0.0) ? (-over) : 0.0;
	}

	Camera clamp(ViewerRect diagram, ViewerSize viewport, CameraLimits limits) {
		double least = math.min(limits.minScale, Camera.fit(diagram, viewport, 0.0, limits).scale);
		double scale = math.min(math.max(this.scale, least), math.max(limits.maxScale, least));
		Camera camera = (scale == this.scale) ? this : this.about(scale, viewport.width / 2.0, viewport.height / 2.0);
		return Camera(scale, Camera.clampAxis(camera.offsetX, diagram.x, diagram.width, scale, viewport.width, limits.margin), Camera.clampAxis(camera.offsetY, diagram.y, diagram.height, scale, viewport.height, limits.margin));
	}

	static Camera lerp(Camera from, Camera to, double progress) {
		if (progress >= 1.0) {
			return to;
		}
		if (!(progress > 0.0)) {
			return from;
		}
		return Camera(from.scale + ((to.scale - from.scale) * progress), from.offsetX + ((to.offsetX - from.offsetX) * progress), from.offsetY + ((to.offsetY - from.offsetY) * progress));
	}

	Camera about(double scale, double x, double y) {
		if (scale == this.scale) {
			return this;
		}
		double diagramX = (x - this.offsetX) / this.scale;
		double diagramY = (y - this.offsetY) / this.scale;
		return Camera(scale, x - (diagramX * scale), y - (diagramY * scale));
	}

	static double clampAxis(double offset, double start, double length, double scale, double view, double margin) {
		double edge = (start * scale) + offset;
		double free = (view - margin) - (math.max(length, 0.0) * scale);
		double low = math.min(margin, free);
		double high = math.max(margin, free);
		if (edge < low) {
			return low - (start * scale);
		}
		return (edge > high) ? (high - (start * scale)) : offset;
	}
}
