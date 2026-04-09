using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using System.Collections.Generic;

namespace PlatformerGame;

public class Player
{
    public Rectangle Bounds { get; private set; }
    public bool TouchedGoal { get; private set; }

    private Vector2 _velocity;
    private bool _isGrounded;
    private KeyboardState _prevKeyboard;

    private const float Gravity    = 900f;
    private const float MoveSpeed  = 220f;
    private const float JumpForce  = -460f;
    private const float MaxFallSpeed = 600f;

    private static readonly Vector2 SpawnPoint = new(100, 480);

    public Player()
    {
        Bounds = new Rectangle((int)SpawnPoint.X, (int)SpawnPoint.Y, 28, 40);
    }

    public void Update(float dt, List<Platform> platforms, int screenW, int screenH)
    {
        var kb = Keyboard.GetState();

        // Horizontal input
        float dx = 0;
        if (kb.IsKeyDown(Keys.Left)  || kb.IsKeyDown(Keys.A)) dx -= 1;
        if (kb.IsKeyDown(Keys.Right) || kb.IsKeyDown(Keys.D)) dx += 1;
        _velocity.X = dx * MoveSpeed;

        // Jump (press, not hold)
        bool jumpPressed = (kb.IsKeyDown(Keys.Space) || kb.IsKeyDown(Keys.Up) || kb.IsKeyDown(Keys.W))
                        && (!_prevKeyboard.IsKeyDown(Keys.Space) && !_prevKeyboard.IsKeyDown(Keys.Up) && !_prevKeyboard.IsKeyDown(Keys.W));
        if (_isGrounded && jumpPressed)
        {
            _velocity.Y = JumpForce;
            _isGrounded = false;
        }

        // Gravity
        _velocity.Y = MathHelper.Min(_velocity.Y + Gravity * dt, MaxFallSpeed);

        var pos = new Vector2(Bounds.X, Bounds.Y);

        // --- Resolve X ---
        pos.X += _velocity.X * dt;
        Bounds = new Rectangle((int)pos.X, (int)pos.Y, Bounds.Width, Bounds.Height);
        foreach (var p in platforms)
        {
            if (!Bounds.Intersects(p.Bounds)) continue;
            if (_velocity.X > 0)
                pos.X = p.Bounds.Left - Bounds.Width;
            else if (_velocity.X < 0)
                pos.X = p.Bounds.Right;
            _velocity.X = 0;
            Bounds = new Rectangle((int)pos.X, (int)pos.Y, Bounds.Width, Bounds.Height);
        }
        pos.X = MathHelper.Clamp(pos.X, 0, screenW - Bounds.Width);

        // --- Resolve Y ---
        _isGrounded = false;
        pos.Y += _velocity.Y * dt;
        Bounds = new Rectangle((int)pos.X, (int)pos.Y, Bounds.Width, Bounds.Height);
        foreach (var p in platforms)
        {
            if (!Bounds.Intersects(p.Bounds)) continue;
            if (_velocity.Y >= 0) // falling
            {
                pos.Y = p.Bounds.Top - Bounds.Height;
                _isGrounded = true;
                if (p.IsGoal) TouchedGoal = true;
            }
            else // rising
            {
                pos.Y = p.Bounds.Bottom;
            }
            _velocity.Y = 0;
            Bounds = new Rectangle((int)pos.X, (int)pos.Y, Bounds.Width, Bounds.Height);
        }

        // Fell off bottom — respawn
        if (pos.Y > screenH)
        {
            pos = SpawnPoint;
            _velocity = Vector2.Zero;
            TouchedGoal = false;
        }

        Bounds = new Rectangle((int)pos.X, (int)pos.Y, Bounds.Width, Bounds.Height);
        _prevKeyboard = kb;
    }
}
