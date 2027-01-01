using Raylib_cs;
using Videogame.src.Menus.UI_Elements;

namespace Videogame.src.Menus;

public class MainMenu
{
    public int Show()
    {
        while (!Raylib.WindowShouldClose())
        {
            Raylib.BeginDrawing();

                Raylib.ClearBackground(Color.Black);

                Title.Create("Videogame", 2, 5, 56, Color.Yellow);

                // Start
                Button startBtn = new(3f, 10f, new(2f, 2f), 6f, "Start", 1);
                if (startBtn.IsPressed())
                    return startBtn.optionNumber;

                // Credits
                Button creditsBtn = new(3f, 10f, new(2f, 3f), 6f, "Credits", 2);
                if (creditsBtn.IsPressed())
                    return creditsBtn.optionNumber;

                // Settings
                Button settingsBtn = new(3f, 10f, new(2f, 4f), 6f, "Settings", 3);
                if (settingsBtn.IsPressed())
                    return settingsBtn.optionNumber;
            
            Raylib.EndDrawing();
        }

        return 0;
    }
}
