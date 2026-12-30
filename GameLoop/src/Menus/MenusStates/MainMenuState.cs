using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Videogame.src.Menus.MenusStates;

public class MainMenuState : AMenuState, IContext<AMenuState>
{
    private AMenuState _currentState;
    private MainMenu mainMenu = new MainMenu();

    public MainMenuState(MenuManager menu) : base(menu)
    {
    }

    public override void Enter()
    {
        switch(mainMenu.Run())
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
