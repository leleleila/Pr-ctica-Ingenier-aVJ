using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using Raylib_cs;
using Videogame.src.Menus.UI_Elements;

namespace Videogame.src.Menus;

public class CreditsMenu
{
    public bool Run()
    {
        while (!Raylib.WindowShouldClose())
        {
            Raylib.BeginDrawing();

                Raylib.ClearBackground(Color.Black);

                Title.Create("Credits", 2, 5, 56, Color.Yellow);

                Button backBtn = new(8f, 15f, new(2f, 5f), 6f, "Back");
                if (backBtn.IsPressed())
                    return true;

            Raylib.EndDrawing();
        }

        return false;
    }
}
