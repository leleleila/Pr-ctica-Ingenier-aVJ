using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using GameLoop;
using Videogame.GameObjects.Bullets;
using Videogame.GameObjects.Component;

namespace Videogame.src.Component.Player;

public class Player : ACharacterObject
{
    
    public Player(Vector2 position, Vector2 direction, float speed, FixedGameLoop parent, ObjectPool bullets) : base(parent)
    {
        InputComponent = new PlayerInput(direction, this);
        MoveComponent = new MoveCharacter(position, speed, this);
        RenderComponent = new RenderPlayer(this);
        ShootComponent = new ShootComponent(direction,position, speed*2, this);
        Bullets = bullets;
    }
}
