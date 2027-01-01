using System.Numerics;

namespace Videogame.src.Component;

public interface IShootComponent
{
    public Vector3 ShootDirection { get; set; }

    void Shoot();
}
