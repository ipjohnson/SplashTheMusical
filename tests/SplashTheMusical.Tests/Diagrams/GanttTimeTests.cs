using System.Globalization;
using SplashTheMusical.Diagrams.Gantt;

namespace SplashTheMusical.Tests.Diagrams;

/// <summary>
/// <see cref="GanttTimeInterval"/>, <see cref="GanttTimeScale"/> and <see cref="GanttTimeFormat"/> against d3-time
/// 3.1.1, d3-scale 4.0.3 and d3-time-format 4.1.1 run with <c>TZ=UTC</c>. The expected lines are d3's own output.
/// </summary>
public class GanttTimeTests
{
	[VerifyTest]
	public void FormatsEachDirectiveAsD3Does()
	{
		var date = JsDate.Utc(2014, 0, 5, 14, 7, 9, 45);
		string[][] expected =
		[
			["%Y-%m-%d", "2014-01-05"],
			["%a %A %b %B", "Sun Sunday Jan January"],
			["%c", "1/5/2014, 2:07:09 PM"],
			["%d %e %-d %_m %0e", "05  5 5  1 05"],
			["%f %L", "045000 045"],
			["%g %G %V", "14 2014 01"],
			["%H %I %p", "14 02 PM"],
			["%j", "005"],
			["%q %Q %s", "1 1388930829045 1388930829"],
			["%u %w %U %W", "7 0 01 00"],
			["%x %X", "1/5/2014 2:07:09 PM"],
			["%y %Z %% %k", "14 +0000 % k"],
			["%Hh%M", "14h07"],
			["end%", "end"],
		];
		SequenceAssert.Equal(
			expected.Select(e => GanttTimeFormat.Format(e[0], date)),
			[.. expected.Select(e => e[1])]);
	}

	[VerifyTest]
	public void PicksTheTickIntervalD3Picks()
	{
		var scale = new GanttTimeScale(JsDate.Utc(2014, 0, 1), JsDate.Utc(2014, 1, 20), 0, 634);
		SequenceAssert.Equal(
			scale.Ticks(null).Select(t => Iso(t) + " " + JsNumber.ToString(scale[t])),
			"2014-01-05 51", "2014-01-12 139", "2014-01-19 228", "2014-01-26 317", "2014-02-02 406", "2014-02-09 495", "2014-02-16 583");
		SequenceAssert.Equal(
			new GanttTimeScale(JsDate.Utc(2000, 0, 1, 12), JsDate.Utc(2000, 0, 1, 15, 13), 0, 634).Ticks(null).Select(t => GanttTimeFormat.Format("%H:%M", t)),
			"12:00", "12:15", "12:30", "12:45", "13:00", "13:15", "13:30", "13:45", "14:00", "14:15", "14:30", "14:45", "15:00");

		var years = new GanttTimeScale(JsDate.Utc(1900, 0, 1), JsDate.Utc(1935, 0, 1), 0, 250);
		SequenceAssert.Equal(years.Ticks(null).Select(Iso), "1900-01-01", "1905-01-01", "1910-01-01", "1915-01-01", "1920-01-01", "1925-01-01", "1930-01-01", "1935-01-01");
		years[JsDate.Utc(1913, 0, 1)].Should().Be(93);

		SequenceAssert.Equal(new GanttTimeScale(1000, 1040, 0, 634).Ticks(null).Select(JsNumber.ToString), "1000", "1005", "1010", "1015", "1020", "1025", "1030", "1035", "1040");
	}

	[VerifyTest]
	public void EveryFiltersByFieldOrByCount()
	{
		var scale = new GanttTimeScale(JsDate.Utc(2014, 0, 1), JsDate.Utc(2014, 1, 20), 0, 634);
		SequenceAssert.Equal(scale.Ticks(GanttTimeInterval.WeekStartingOn(1).Every(2)).Select(Iso), "2014-01-13", "2014-01-27", "2014-02-10");
		SequenceAssert.Equal(
			scale.Ticks(GanttTimeInterval.DayInterval.Every(10)).Select(Iso),
			"2014-01-01", "2014-01-11", "2014-01-21", "2014-01-31", "2014-02-01", "2014-02-11");
		GanttTimeInterval.DayInterval.Every(0).Should().BeNull();
	}

	[VerifyTest]
	public void ADomainOfOneDateMapsToTheMiddle()
	{
		var scale = new GanttTimeScale(5, 5, 0, 634);
		scale[5].Should().Be(317);
		scale[1e9].Should().Be(317);
		double.IsNaN(scale[double.NaN]).Should().BeTrue();
	}

	private static string Iso(double time) =>
		DateTimeOffset.FromUnixTimeMilliseconds((long)time).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
}
