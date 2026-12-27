using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using Videogame.GameObjects.Bullets;

namespace Videogame.GameObjects.Component;

public class ShootComponent : IShootComponent
{
    public Vector2 ShootDirection { get; set; }
    public Vector2 Position { get; set; }
    public float Speed { get; set; }

    
    public ACharacterObject Player;

    public ShootComponent(Vector2 direction, Vector2 position, float speed, ACharacterObject player)
    {
        ShootDirection = direction;
        Position = position;
        Speed = speed;
        Player = player;
    }

    public void Shoot()
    {
        if (Player.Bullets.get() is not Bullet bullet) return;

        
        Vector2 pos = Player.MoveComponent.Position;
        Vector2 dir = Player.InputComponent.FacingDirection;


        bullet.Initialize(pos, dir);
    }
    
}
