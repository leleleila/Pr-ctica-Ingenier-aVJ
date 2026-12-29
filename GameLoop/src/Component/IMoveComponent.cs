using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace Videogame.GameObjects.Component;

public interface IMoveComponent
{
    public Vector2 Position { get; set; }
    public float Speed { get; set; }

    public void Move(float deltaTime);
}