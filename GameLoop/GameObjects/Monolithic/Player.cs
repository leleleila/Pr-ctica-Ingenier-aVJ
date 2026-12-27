using System.Numerics;
using GameLoop.GameObjects;
using Raylib_cs;

namespace Videogame.GameObjects.Monolithic;

public class Player
{
    private const int SpriteSize = 8;
    public Vector2 Position { get; set; }
    public Vector2 Direction { get; set; }
    public float Speed { get; set; } = 60;

    private Vector2 _inputDirection = Vector2.Zero;

    public Player(Vector2 position, Vector2 direction)
    {
        Position = Maze.GetTileCenter(position);

        Direction = direction;
        _inputDirection = direction;
    }

    public void ReadInput()
    {
        _inputDirection = Vector2.Zero;

        if (Raylib.IsKeyDown(KeyboardKey.W)) _inputDirection.Y -= 1;
        if (Raylib.IsKeyDown(KeyboardKey.S)) _inputDirection.Y += 1;
        if (Raylib.IsKeyDown(KeyboardKey.A)) _inputDirection.X -= 1;
        if (Raylib.IsKeyDown(KeyboardKey.D)) _inputDirection.X += 1;

        if (_inputDirection != Vector2.Zero)
        {
            _inputDirection = Vector2.Normalize(_inputDirection);
        }
    }

    private double time = Raylib.GetTime();

    public void Update(float deltaTime)
    {
        ReadInput();
        
        Direction = _inputDirection;
        
        Vector2 _newPosition = Position + Direction * Speed * deltaTime;

        if (Maze.IsWalkable(Maze.GetTile(_newPosition).Item1,Maze.GetTile(_newPosition).Item2)){
            Position = _newPosition;
        }
    }
    
    
    public void Render()
    {
        Vector2 screenCenter = Maze.ToScreen(Position);
        
        Raylib.DrawCircleV(
            screenCenter,
            (float)((SpriteSize * 0.5 - 2) * Maze.RenderScale),
            Color.Yellow
        );
    }
}
