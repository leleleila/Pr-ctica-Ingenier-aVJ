using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace Videogame.GameObjects.Component;

public interface IShootComponent
{
    public Vector2 ShootDirection { get; set; }

    void Shoot();
}
