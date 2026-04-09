using Microsoft.Xna.Framework;

namespace PlatformerGame;

public class Platform
{
    public Rectangle Bounds { get; }
    public bool IsGoal { get; }

    public Platform(int x, int y, int width, int height, bool isGoal = false)
    {
        Bounds = new Rectangle(x, y, width, height);
        IsGoal = isGoal;
    }
}
