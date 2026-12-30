using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GameLoop;
using Raylib_cs;
using Videogame.src.Menus.MenusStates;

namespace Videogame.src.Menus;

public class MenuManager : IContext<AMenuState>
{
    private AMenuState _currentState;

    private FixedGameLoop _gameLoop = new FixedGameLoop();
    private MainMenu mainMenu = new MainMenu();


    public void SetState(AMenuState nextState)
    {
        _currentState?.Exit();
        _currentState = nextState;
        _currentState.Enter();
    }

    public void Run()
    {
        Init();

        

    }

    public void Init()
    {
        Raylib.InitWindow(
            1000,
            800,
            "Gameloop");

        SetState(new MainMenuState(this));
    }
}
