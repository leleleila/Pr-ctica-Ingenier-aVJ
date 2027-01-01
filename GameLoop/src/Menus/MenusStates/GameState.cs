using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GameLoop;

namespace Videogame.src.Menus.MenusStates;

public class GameState : AMenuState, IContext<AMenuState>
{
    private AMenuState _currentState;
    private FixedGameLoop game = new FixedGameLoop();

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
        _currentState?.Exit();
        _currentState = null;
    }

    public void SetState(AMenuState nextState)
    {
        _currentState?.Exit();
        _currentState = nextState;
        _currentState.Enter();
    }

    public override void Update(float deltaTime)
    {
    }

    public void BackMenu()
    {
        SetState(new MainMenuState(Menu));
    }
}
