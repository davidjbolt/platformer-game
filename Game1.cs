using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System.Collections.Generic;

namespace PlatformerGame;

public class Game1 : Game
{
    // ── Screen ──────────────────────────────────────────────────────────────
    private const int ScreenW = 800;
    private const int ScreenH = 600;

    // ── Graphics ────────────────────────────────────────────────────────────
    private readonly GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch = null!;
    private SpriteFont  _font        = null!;
    private Texture2D   _pixel       = null!;

    // ── Game objects ────────────────────────────────────────────────────────
    private Player          _player    = null!;
    private List<Platform>  _platforms = null!;

    // ── Colors ──────────────────────────────────────────────────────────────
    private static readonly Color BgColor       = new(30,  30,  46);
    private static readonly Color PlayerColor   = new(100, 150, 220);
    private static readonly Color PlatformColor = new(80,  160, 80);
    private static readonly Color GoalColor     = new(255, 215, 0);   // gold

    public Game1()
    {
        _graphics = new GraphicsDeviceManager(this)
        {
            PreferredBackBufferWidth  = ScreenW,
            PreferredBackBufferHeight = ScreenH
        };
        Content.RootDirectory = "Content";
        IsMouseVisible = true;
        Window.Title = "2D Platformer";
    }

    protected override void Initialize()
    {
        _player = new Player();

        _platforms = new List<Platform>
        {
            // Ground
            new(0,    ScreenH - 24, ScreenW, 24),

            // Level platforms (bottom → top)
            new(60,   490, 140, 16),
            new(280,  440, 140, 16),
            new(500,  390, 120, 16),
            new(150,  340, 130, 16),
            new(380,  290, 130, 16),
            new(60,   240, 120, 16),
            new(280,  190, 130, 16),
            new(500,  150, 120, 16),

            // Goal platform (gold)
            new(300,  80,  200, 20, isGoal: true),
        };

        base.Initialize();
    }

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);

        // 1×1 white texture — tinted to draw any solid rectangle
        _pixel = new Texture2D(GraphicsDevice, 1, 1);
        _pixel.SetData(new[] { Color.White });

        _font = Content.Load<SpriteFont>("font");
    }

    protected override void Update(GameTime gameTime)
    {
        if (Keyboard.GetState().IsKeyDown(Keys.Escape)) Exit();

        if (!_player.TouchedGoal)
            _player.Update((float)gameTime.ElapsedGameTime.TotalSeconds, _platforms, ScreenW, ScreenH);

        // Restart after win
        if (_player.TouchedGoal && Keyboard.GetState().IsKeyDown(Keys.R))
        {
            _player    = new Player();
            _platforms[^1] = new(_platforms[^1].Bounds.X, _platforms[^1].Bounds.Y,
                                  _platforms[^1].Bounds.Width, _platforms[^1].Bounds.Height, true);
        }

        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(BgColor);

        _spriteBatch.Begin(samplerState: SamplerState.PointClamp);

        // Platforms
        foreach (var p in _platforms)
        {
            var color = p.IsGoal ? GoalColor : PlatformColor;
            _spriteBatch.Draw(_pixel, p.Bounds, color);

            // Goal label
            if (p.IsGoal)
                DrawText("GOAL", new Vector2(p.Bounds.Center.X - 16, p.Bounds.Top - 22), Color.Gold);
        }

        // Player
        _spriteBatch.Draw(_pixel, _player.Bounds, PlayerColor);

        // HUD
        DrawText("Arrow/WASD: move   Space/W/Up: jump   ESC: quit", new Vector2(10, 8), Color.Gray);

        if (_player.TouchedGoal)
        {
            DrawText("You reached the goal!", new Vector2(ScreenW / 2f - 90, ScreenH / 2f - 20), Color.Yellow);
            DrawText("Press R to play again",  new Vector2(ScreenW / 2f - 85, ScreenH / 2f + 5),  Color.LightGray);
        }

        _spriteBatch.End();

        base.Draw(gameTime);
    }

    private void DrawText(string text, Vector2 pos, Color color)
        => _spriteBatch.DrawString(_font, text, pos, color);
}
