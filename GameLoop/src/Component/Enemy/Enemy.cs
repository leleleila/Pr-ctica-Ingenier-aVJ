using System.Numerics;
using GameLoop;
using Videogame.src.Bullets;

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
