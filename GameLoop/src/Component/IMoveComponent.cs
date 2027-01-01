using System.Numerics;

namespace Videogame.src.Component;

public interface IMoveComponent
{
    public Vector3 Position { get; set; }
    public float Speed { get; set; }

    public void Move(float deltaTime);
}