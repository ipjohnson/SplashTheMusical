namespace SplashTheMusical.Layout.DeathRattleDazzle;

/// <summary>The way a level's ranks run, and the sides of a box, as whole numbers.</summary>
internal static class DreadDirection
{
	public const int None = -1;

	/// <summary>Top to bottom.</summary>
	public const int Down = 0;

	/// <summary>Bottom to top.</summary>
	public const int Up = 1;

	/// <summary>Left to right.</summary>
	public const int Right = 2;

	/// <summary>Right to left.</summary>
	public const int Left = 3;

	public const int SideTop = 0;

	public const int SideRight = 1;

	public const int SideBottom = 2;

	public const int SideLeft = 3;

	/// <summary>Whether the ranks of <paramref name="direction"/> run down or up.</summary>
	public static bool Vertical(int direction) => direction == Down || direction == Up;

	/// <summary>The side of a box the ranks of <paramref name="direction"/> start at.</summary>
	public static int StartSide(int direction) => direction == Down ? SideTop : direction == Up ? SideBottom : direction == Right ? SideLeft : SideRight;

	public static int Opposite(int side) => (side + 2) & 3;
}
