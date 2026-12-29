using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace Videogame.GameObjects.Component;

public interface IInputComponent
{
    public Vector2 InputDirection { get; set; }
    public Vector2 FacingDirection { get; set; }

    void Input();
}
