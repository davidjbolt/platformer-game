# 2D Platformer

A simple 2D platformer game built with C# and [MonoGame](https://monogame.net/).

## Gameplay

Navigate a staircase of platforms to reach the **gold goal platform** at the top. Fall off the bottom and you respawn at the start.

![Platformer screenshot placeholder](docs/screenshot.png)

## Controls

| Key | Action |
|-----|--------|
| `A` / `←` | Move left |
| `D` / `→` | Move right |
| `Space` / `W` / `↑` | Jump |
| `R` | Restart (after winning) |
| `ESC` | Quit |

## Requirements

- [.NET 8 SDK](https://dotnet.microsoft.com/download)
- MonoGame content builder (one-time install):

```bash
dotnet tool install -g dotnet-mgcb
```

## Running

```bash
git clone https://github.com/davidjbolt/platformer-game.git
cd platformer-game
dotnet run
```

## Project Structure

```
PlatformerGame/
├── Game1.cs          # Main game loop, rendering, HUD
├── Player.cs         # Physics, movement, collision resolution
├── Platform.cs       # Platform data and goal flag
├── Program.cs        # Entry point
└── Content/
    ├── Content.mgcb  # MonoGame content pipeline config
    └── font.spritefont
```

## Features

- AABB collision detection with separate X/Y resolution axes
- Gravity and vertical velocity clamping
- Jump buffered to press (not hold) — no accidental multi-jumps
- Goal platform triggers win state
- Respawn on fall
