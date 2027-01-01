using System.Numerics;

namespace Videogame.src.Bullets;

public class Bullet : IPooleableObject
{
    private bool Active = false;

    private Vector3 Position;
    private Vector3 _direction;
    private float _speed;


    public void Initialize(Vector3 position, Vector3 direction)
    {
        Position = position;
        _direction = direction;
        _speed = 100;
    }

    public void Update(float deltaTime)
    {
        //Vector2 velocity = _direction * _speed;
        //Vector2 newPosition = Position + velocity * deltaTime;

        //if (Maze.IsWalkable(Maze.GetTile(newPosition).Item1, Maze.GetTile(newPosition).Item2))
        //{
        //    Position = newPosition;
        //}
        //else
        //{
        //    setActive(false);
        //}

    }

    public void Render()
    {
        //Vector2 screenCenter = Maze.ToScreen(Position);

        //Raylib.DrawCircleV(
        //    screenCenter,
        //    (float)((8 * 0.5 - 2) * Maze.RenderScale),
        //    Color.Red
        //);
    }

    public void FixedUpdate(float fixedDeltaTime)
    {
    }

    public void Destroy()
    {
    }



    public bool isActive()
    {
        return Active;
    }

    public void reset()
    {
        throw new NotImplementedException();
    }

    public void setActive(bool active)
    {
        Active = active;
    }
}