namespace Videogame.src.Menus.MenusStates;

public class PauseState(MenuManager menu) : AMenuState(menu)
{
    private readonly PauseMenu pauseMenu = new();

    public override void Enter()
    {
        if (pauseMenu.Show())
        {
            Menu.SetState(new MainMenuState(Menu));
        }
    }

    public override void Exit()
    {
    }

    public override void Update(float deltaTime)
    {
    }
}