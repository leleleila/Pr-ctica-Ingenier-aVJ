using System.Numerics;
using Videogame.src.Bullets;

namespace Videogame.src.Component;

public class ShootComponent : IShootComponent
{
    public Vector3 ShootDirection { get; set; }
    public Vector3 Position { get; set; }
    public float Speed { get; set; }

    
    public ACharacterObject Player;

    public ShootComponent(Vector3 direction, Vector3 position, float speed, ACharacterObject player)
    {
        ShootDirection = direction;
        Position = position;
        Speed = speed;
        Player = player;
    }

    public void Shoot()
    {
        if (Player.Bullets.Get() is not Bullet bullet) return;

        
        Vector3 pos = Player.MoveComponent.Position;
        Vector3 dir = Player.InputComponent.FacingDirection;


        bullet.Initialize(pos, dir);
    }
    
}