// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class ResourceLimits {
	int maxInputLength = 524288;
	int maxLines = 10000;
	int maxLineLength = 8000;
	int maxElements = 5000;
	int maxNodesAfterLayout = 20000;
	int maxRecursionDepth = 64;
	int maxOutputLength = 8388608;
	int maxAnimationTracks = 1000;
	int maxAnimationKeyframes = 10000;
	TimeSpan maxAnimationDuration = TimeSpan.fromHoursInt(1);
	TimeSpan? renderDeadline = TimeSpan.fromSecondsLong(5);
	TimeProvider timeProvider = TimeProvider.system;
	static final ResourceLimits default_ = ResourceLimits();
	static final ResourceLimits unlimited = ResourceLimits.buildUnlimited();

	ResourceLimits();

	ResourceLimits._copy(ResourceLimits other) {
		this.maxInputLength = other.maxInputLength;
		this.maxLines = other.maxLines;
		this.maxLineLength = other.maxLineLength;
		this.maxElements = other.maxElements;
		this.maxNodesAfterLayout = other.maxNodesAfterLayout;
		this.maxRecursionDepth = other.maxRecursionDepth;
		this.maxOutputLength = other.maxOutputLength;
		this.maxAnimationTracks = other.maxAnimationTracks;
		this.maxAnimationKeyframes = other.maxAnimationKeyframes;
		this.maxAnimationDuration = other.maxAnimationDuration;
		this.renderDeadline = other.renderDeadline;
		this.timeProvider = other.timeProvider;
	}

	ResourceLimits copy() {
		return ResourceLimits._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is ResourceLimits && this.maxInputLength == other.maxInputLength && this.maxLines == other.maxLines && this.maxLineLength == other.maxLineLength && this.maxElements == other.maxElements && this.maxNodesAfterLayout == other.maxNodesAfterLayout && this.maxRecursionDepth == other.maxRecursionDepth && this.maxOutputLength == other.maxOutputLength && this.maxAnimationTracks == other.maxAnimationTracks && this.maxAnimationKeyframes == other.maxAnimationKeyframes && this.maxAnimationDuration == other.maxAnimationDuration && this.renderDeadline == other.renderDeadline && this.timeProvider == other.timeProvider;
	}

	@override
	int get hashCode => Object.hash(this.maxInputLength, this.maxLines, this.maxLineLength, this.maxElements, this.maxNodesAfterLayout, this.maxRecursionDepth, this.maxOutputLength, this.maxAnimationTracks, this.maxAnimationKeyframes, this.maxAnimationDuration, this.renderDeadline, this.timeProvider);

	static ResourceLimits buildUnlimited() {
		ResourceLimits t21608_new = ResourceLimits();
		t21608_new.maxInputLength = 2147483647;
		t21608_new.maxLines = 2147483647;
		t21608_new.maxLineLength = 2147483647;
		t21608_new.maxElements = 2147483647;
		t21608_new.maxNodesAfterLayout = 2147483647;
		t21608_new.maxRecursionDepth = 2147483647;
		t21608_new.maxOutputLength = 2147483647;
		t21608_new.maxAnimationTracks = 2147483647;
		t21608_new.maxAnimationKeyframes = 2147483647;
		t21608_new.maxAnimationDuration = TimeSpan.maxValue;
		t21608_new.renderDeadline = null;
		return t21608_new;
	}
}
