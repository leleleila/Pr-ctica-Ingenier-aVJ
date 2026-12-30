using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Videogame.src.Menus.MenusStates;

public class CreditsState : AMenuState, IContext<AMenuState>
{
    private AMenuState _currentState;
    private CreditsMenu creditsMenu = new CreditsMenu();

    public CreditsState(MenuManager menu) : base(menu)
    {
    }

    public override void Enter()
    {
        if (creditsMenu.Run())
        {
            Menu.SetState(new MainMenuState(Menu));
        }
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
}
