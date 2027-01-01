using System.Numerics;

namespace Videogame.src.Component;

public interface IInputComponent
{
    public Vector3 InputDirection { get; set; }
    public Vector3 FacingDirection { get; set; }

    void Input();
}
