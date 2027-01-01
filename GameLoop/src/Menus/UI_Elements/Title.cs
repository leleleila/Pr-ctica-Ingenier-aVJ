using Raylib_cs;
using System.Numerics;

namespace Videogame.src.Menus.UI_Elements;

public class Title
{
    public static void Create(string text, int posX, int posY, int fontSize, Color color)
    {
        int screenWidth = Raylib.GetScreenWidth();
        int screenHeight = Raylib.GetScreenHeight();

        int titleWidth = Raylib.MeasureText(text, 56);

        int titleX = (screenWidth - titleWidth) / posX;
        int titleY = screenHeight / posY;

        Raylib.DrawText(text, titleX, titleY, fontSize, color);
    }
}