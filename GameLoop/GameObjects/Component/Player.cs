using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using GameLoop;

namespace Videogame.GameObjects.Component;

public class Player : ACharacterObject
{
    public Player(Vector2 position, Vector2 direction, float speed, FixedGameLoop parent) : base(parent)
    {
        InputComponent = new PlayerInput(direction, this);
        MoveComponent = new MoveComponent(position, speed, this);
        RenderComponent = new RenderPlayer(this);
    }
}
