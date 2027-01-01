using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using GameLoop;
using Videogame.GameObjects.Bullets;
using Videogame.GameObjects.Component;
using Videogame.src.Component.Player;

namespace Videogame.src.Component.Enemy;

public class Enemy : ACharacterObject
{

    public Enemy(Vector2 position, Vector2 direction, float speed, FixedGameLoop parent, ObjectPool bullets) : base(parent)
    {
        /*
        InputComponent = new EnemyInput(direction, this);
        MoveComponent = new MoveCharacter(position, speed, this);
        RenderComponent = new RenderEnemy(this);
        ShootComponent = new ShootComponent(direction, position, speed * 2, this);
        Bullets = bullets;
        */
    }
}
