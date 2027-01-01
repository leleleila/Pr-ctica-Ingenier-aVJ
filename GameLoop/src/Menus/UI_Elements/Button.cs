using Raylib_cs;
using System.Numerics;

namespace Videogame.src.Menus.UI_Elements;

public class Button
{
    public readonly int optionNumber;
    private bool isPressed = false;

    public Button(float width, float height, Vector2 pos, float proportion, string text, int optionNumber = -1, int labelFontSize = 28)
    {
        this.optionNumber = optionNumber;

        int screenWidth = Raylib.GetScreenWidth();
        int screenHeight = Raylib.GetScreenHeight();

        float buttonWidth = screenWidth / width;
        float buttonHeight = screenHeight / height;

        Rectangle rect = new(
            (screenWidth - buttonWidth) / pos.X,
            screenHeight * pos.Y / proportion,
            buttonWidth,
            buttonHeight
        );

        Vector2 mousePos = Raylib.GetMousePosition();
        bool isHovered = Raylib.CheckCollisionPointRec(mousePos, rect);
        bool isClicked = isHovered && Raylib.IsMouseButtonReleased(MouseButton.Left);
        bool isSubmittedByKey = Raylib.IsKeyPressed(KeyboardKey.Enter) || Raylib.IsKeyPressed(KeyboardKey.Space);

        isPressed = isClicked || isSubmittedByKey;

        // Dibuja el rectángulo
        Color buttonColor = isHovered ? new Color(65, 105, 225, 255) : new Color(40, 44, 52, 255);
        Color borderColor = isHovered ? Color.Yellow : Color.RayWhite;
        Raylib.DrawRectangleRec(rect, buttonColor);
        Raylib.DrawRectangleLinesEx(rect, 2f, borderColor);

        // Dibuja el texto
        int labelWidth = Raylib.MeasureText(text, labelFontSize);
        int labelX = (int)(rect.X + (rect.Width - labelWidth) / 2f);
        int labelY = (int)(rect.Y + (rect.Height - labelFontSize) / 2f);
        Raylib.DrawText(text, labelX, labelY, labelFontSize, Color.RayWhite);
    }

    public bool IsPressed()
    {
        return isPressed;
    }
}