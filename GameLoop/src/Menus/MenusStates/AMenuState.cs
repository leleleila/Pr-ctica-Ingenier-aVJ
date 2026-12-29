using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Videogame.src.Menus.MenusStates;

public abstract class AMenuState : IState
{
    protected MenuManager Menu { get; }

    protected AMenuState(MenuManager menu)
    {
        Menu = menu;
    }

    public abstract void Enter();
    public abstract void Exit();
    public abstract void Update(float deltaTime);
}
