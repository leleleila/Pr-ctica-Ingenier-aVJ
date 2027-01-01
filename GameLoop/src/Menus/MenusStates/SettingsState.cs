namespace Videogame.src.Menus.MenusStates;

public class SettingsState(MenuManager menu) : AMenuState(menu)
{
    private readonly SettingsMenu settingsMenu = new();

    public override void Enter()
    {
        if (settingsMenu.Show())
            Menu.SetState(new MainMenuState(Menu));
    }

    public override void Exit()
    {
    }

    public override void Update(float deltaTime)
    {
    }
}
