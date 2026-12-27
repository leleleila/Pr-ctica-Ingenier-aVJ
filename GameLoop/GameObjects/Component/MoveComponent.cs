using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using GameLoop.GameObjects;

namespace Videogame.GameObjects.Component;

public class MoveComponent : IMoveComponent
{
    public Vector2 Position { get; set; }
    public float Speed { get; set; }
    public Vector2 Direction { get; set; }
    public ACharacterObject Player;

    public MoveComponent(Vector2 position, float speed, ACharacterObject player)
    {
        Player = player;
        Position = position;
        Speed = speed;
    }

    public void Move(float deltaTime)
    {
        Direction = Player.InputComponent.InputDirection;

        

        Vector2 _newPosition = Position + Direction * Speed * deltaTime;
        
        if (Maze.IsWalkable(Maze.GetTile(_newPosition).Item1, Maze.GetTile(_newPosition).Item2))
        {
            Position = _newPosition;
        }
    }
}
