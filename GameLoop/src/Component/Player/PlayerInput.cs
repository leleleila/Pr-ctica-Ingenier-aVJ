using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using Raylib_cs;
using Videogame.GameObjects.Component;

namespace Videogame.src.Component.Player;

public class PlayerInput : IInputComponent
{
    public ACharacterObject Player;

    public PlayerInput(Vector2 direction, ACharacterObject player)
    {
        Player = player;
        InputDirection = direction;
        FacingDirection = direction;
    }

    public Vector2 InputDirection { get; set; }
    public Vector2 FacingDirection { get; set; }

    public void Input()
    {
        InputDirection = Vector2.Zero;

        if (Raylib.IsKeyDown(KeyboardKey.W)) InputDirection -= new Vector2(0,1);
        if (Raylib.IsKeyDown(KeyboardKey.S)) InputDirection += new Vector2(0, 1);
        if (Raylib.IsKeyDown(KeyboardKey.A)) InputDirection -= new Vector2(1, 0);
        if (Raylib.IsKeyDown(KeyboardKey.D)) InputDirection += new Vector2(1, 0);
        
        if (Raylib.IsKeyPressed(KeyboardKey.P)) Player.Parent.paused = !Player.Parent.paused;

        if (Raylib.IsKeyPressed(KeyboardKey.X))
        {
            Player.Shoot();
        }



        if (InputDirection != Vector2.Zero)
        {
            InputDirection = Vector2.Normalize(InputDirection);
            FacingDirection = Vector2.Normalize(InputDirection);
        }
    }
}
