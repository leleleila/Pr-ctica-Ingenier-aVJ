using Raylib_cs;
using Videogame.src.Menus.MenusStates;

namespace Videogame.src.Menus;

public class MenuManager
{
    private AMenuState _currentState;

    public MenuManager()
    {
        _currentState = new MainMenuState(this);
    }

    public void SetState(AMenuState nextState)
    {
        _currentState?.Exit();
        _currentState = nextState;
        _currentState?.Enter();
    }

    public void Init()
    {
        Raylib.InitWindow(
            1000,
            800,
            "Gameloop"
        );

        SetState(_currentState);
    }

}