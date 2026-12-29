using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using Raylib_cs;

namespace Videogame.src.Menus;

public class MainMenu
{
    public bool Run()
    {
        while(!Raylib.WindowShouldClose())
        {
            string title = "Videogame";


            int screenWidth = Raylib.GetScreenWidth();
            int screenHeight = Raylib.GetScreenHeight();

            int titleWidth = Raylib.MeasureText(title, 56);
            int titleX = (screenWidth - titleWidth) / 2;
            int titleY = screenHeight / 4;
            
            Raylib.BeginDrawing();
            
            Raylib.ClearBackground(Color.Black);

            Raylib.DrawText(title, titleX, titleY, 56, Color.Yellow);
            
            const float buttonWidth = 240f;
            const float buttonHeight = 64f;
            Rectangle startButton = new(
                (screenWidth - buttonWidth) / 2f,
                screenHeight / 2f,
                buttonWidth,
                buttonHeight
            );

            Vector2 mousePos = Raylib.GetMousePosition();
            bool isHovered = Raylib.CheckCollisionPointRec(mousePos, startButton);
            bool isClicked = isHovered && Raylib.IsMouseButtonReleased(MouseButton.Left);
            bool isSubmittedByKey = Raylib.IsKeyPressed(KeyboardKey.Enter) || Raylib.IsKeyPressed(KeyboardKey.Space);

            if (isClicked || isSubmittedByKey)
            {
                return true;
            }

            

            Color buttonColor = isHovered ? new Color(65, 105, 225, 255) : new Color(40, 44, 52, 255);
            Color borderColor = isHovered ? Color.Yellow : Color.RayWhite;

            Raylib.DrawRectangleRec(startButton, buttonColor);
            Raylib.DrawRectangleLinesEx(startButton, 2f, borderColor);

            const int labelFontSize = 28;
            int labelWidth = Raylib.MeasureText("Start", labelFontSize);
            int labelX = (int)(startButton.X + (startButton.Width - labelWidth) / 2f);
            int labelY = (int)(startButton.Y + (startButton.Height - labelFontSize) / 2f);
            Raylib.DrawText("Start", labelX, labelY, labelFontSize, Color.RayWhite);

            Raylib.EndDrawing();
        }

        return false;
    }
}
