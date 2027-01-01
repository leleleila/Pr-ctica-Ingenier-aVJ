using System.Numerics;
using Raylib_cs;

namespace Videogame.src.Component.Player;

public class PlayerInput : IInputComponent
{
    public ACharacterObject Player;

    public PlayerInput(Vector3 direction, ACharacterObject player)
    {
        Player = player;
        InputDirection = direction;
        FacingDirection = direction;
    }

    public Vector3 InputDirection { get; set; }
    public Vector3 FacingDirection { get; set; }

    public void Input()
    {
        InputDirection = Vector3.Zero;

        
        if (Raylib.IsKeyPressed(KeyboardKey.P)) Player.Parent.Paused = !Player.Parent.Paused;

        if (Raylib.IsKeyPressed(KeyboardKey.X))
        {
            Player.Shoot();
        }



        if (InputDirection != Vector3.Zero)
        {
            InputDirection = Vector3.Normalize(InputDirection);
            FacingDirection = Vector3.Normalize(InputDirection);
        }
    }
}