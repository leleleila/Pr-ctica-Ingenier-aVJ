namespace Videogame.src.Menus.MenusStates;

public class CreditsState(MenuManager menu) : AMenuState(menu)
{
    private CreditsMenu creditsMenu = new();

    public override void Enter()
    {
        if (creditsMenu.Run())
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