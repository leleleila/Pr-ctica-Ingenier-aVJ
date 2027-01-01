namespace Videogame.src.Menus.MenusStates;

public class MainMenuState(MenuManager menu) : AMenuState(menu)
{
    private readonly MainMenu mainMenu = new();

    public override void Enter()
    {
        switch (mainMenu.Show())
        {
            case 1:
                Menu.SetState(new GameState(Menu));
                break;
            case 2:
                Menu.SetState(new CreditsState(Menu));
                break;
            case 3:
                Menu.SetState(new SettingsState(Menu));
                break;
            default:
                break;
        }
    }

    public override void Exit()
    {
    }

    public override void Update(float deltaTime)
    {
    }
}
