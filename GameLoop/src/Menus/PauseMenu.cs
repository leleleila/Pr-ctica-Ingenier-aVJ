using Raylib_cs;

namespace Videogame.src.Menus;

public class PauseMenu
{
    public bool Show()
    {
        while (!Raylib.WindowShouldClose())
        {
        }

        return false;
    }
}
