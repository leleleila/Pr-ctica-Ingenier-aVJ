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
    public int Run()
    {
        while(!Raylib.WindowShouldClose())
        {
            string title = "Videogame";


            int screenWidth = Raylib.GetScreenWidth();
            int screenHeight = Raylib.GetScreenHeight();

            int titleWidth = Raylib.MeasureText(title, 56);
            int titleX = (screenWidth - titleWidth) / 2;
            int titleY = screenHeight / 5;
            
            Raylib.BeginDrawing();
            
            Raylib.ClearBackground(Color.Black);

            Raylib.DrawText(title, titleX, titleY, 56, Color.Yellow);
            
            //He intentado hacer un bucle pero se me seguía rompiendo, si alguna de vosotras quiere probar puede pero no es prioritario

            //Start
            float buttonWidth = screenWidth / 3f;
            float buttonHeight = screenHeight/ 10f;
            Rectangle startButton = new(
                (screenWidth - buttonWidth) / 2f,
                screenHeight *2 / 6f,
                buttonWidth,
                buttonHeight
            );

            Vector2 mousePos = Raylib.GetMousePosition();
            bool isHovered = Raylib.CheckCollisionPointRec(mousePos, startButton);
            bool isClicked = isHovered && Raylib.IsMouseButtonReleased(MouseButton.Left);
            bool isSubmittedByKey = Raylib.IsKeyPressed(KeyboardKey.Enter) || Raylib.IsKeyPressed(KeyboardKey.Space);

            if (isClicked || isSubmittedByKey)
            {
                return 1;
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


            //Credits
            buttonWidth = screenWidth / 3f;
            buttonHeight = screenHeight / 10f;
            Rectangle creditsButton = new(
                (screenWidth - buttonWidth) / 2f,
                screenHeight *3/ 6f,
                buttonWidth,
                buttonHeight
            );

            
            isHovered = Raylib.CheckCollisionPointRec(mousePos, creditsButton);
            isClicked = isHovered && Raylib.IsMouseButtonReleased(MouseButton.Left);
            isSubmittedByKey = Raylib.IsKeyPressed(KeyboardKey.Enter) || Raylib.IsKeyPressed(KeyboardKey.Space);

            if (isClicked || isSubmittedByKey)
            {
                return 2;
            }

            buttonColor = isHovered ? new Color(65, 105, 225, 255) : new Color(40, 44, 52, 255);
            borderColor = isHovered ? Color.Yellow : Color.RayWhite;

            Raylib.DrawRectangleRec(creditsButton, buttonColor);
            Raylib.DrawRectangleLinesEx(creditsButton, 2f, borderColor);

            
            labelWidth = Raylib.MeasureText("Credits", labelFontSize);
            labelX = (int)(creditsButton.X + (creditsButton.Width - labelWidth) / 2f);
            labelY = (int)(creditsButton.Y + (creditsButton.Height - labelFontSize) / 2f);
            Raylib.DrawText("Credits", labelX, labelY, labelFontSize, Color.RayWhite);

            //Settings
            buttonWidth = screenWidth / 3f;
            buttonHeight = screenHeight / 10f;
            Rectangle settingButton = new(
                (screenWidth - buttonWidth) / 2f,
                screenHeight * 4 / 6f,
                buttonWidth,
                buttonHeight
            );


            isHovered = Raylib.CheckCollisionPointRec(mousePos, settingButton);
            isClicked = isHovered && Raylib.IsMouseButtonReleased(MouseButton.Left);
            isSubmittedByKey = Raylib.IsKeyPressed(KeyboardKey.Enter) || Raylib.IsKeyPressed(KeyboardKey.Space);

            if (isClicked || isSubmittedByKey)
            {
                return 3;
            }

            buttonColor = isHovered ? new Color(65, 105, 225, 255) : new Color(40, 44, 52, 255);
            borderColor = isHovered ? Color.Yellow : Color.RayWhite;

            Raylib.DrawRectangleRec(settingButton, buttonColor);
            Raylib.DrawRectangleLinesEx(settingButton, 2f, borderColor);


            labelWidth = Raylib.MeasureText("Options", labelFontSize);
            labelX = (int)(settingButton.X + (settingButton.Width - labelWidth) / 2f);
            labelY = (int)(settingButton.Y + (settingButton.Height - labelFontSize) / 2f);
            Raylib.DrawText("Options", labelX, labelY, labelFontSize, Color.RayWhite);

            Raylib.EndDrawing();
        }

        return 0;
    }
}
