using GameLoop;

namespace Videogame.src.Menus.MenusStates;

public class GameState : AMenuState
{
    private FixedGameLoop game = new();

    public GameState(MenuManager menu) : base(menu)
    {
        game.Exit += BackMenu;
    }

    public override void Enter()
    {
        game.Run();
    }

    public override void Exit()
    {
    }


    public override void Update(float deltaTime)
    {
    }

    public void BackMenu()
    {
        Menu.SetState(new MainMenuState(Menu));
    }
}
