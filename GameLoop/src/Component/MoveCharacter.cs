using System.Numerics;

namespace Videogame.src.Component;

public class MoveCharacter : IMoveComponent
{
    public Vector3 Position { get; set; }
    public float Speed { get; set; }
    public Vector3 Direction { get; set; }
    public ACharacterObject Character;

    public MoveCharacter(Vector3 position, float speed, ACharacterObject character)
    {
        Character = character;
        Position = position;
        Speed = speed;
    }

    public void Move(float deltaTime)
    {
        Direction = Character.InputComponent.InputDirection;

        Vector3 _newPosition = Position + Direction * Speed * deltaTime;
        
        //if (Maze.IsWalkable(Maze.GetTile(_newPosition).Item1, Maze.GetTile(_newPosition).Item2))
        //{
        //    Position = _newPosition;
        //}
    }
}
