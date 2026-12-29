using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Videogame.src.Menus.MenusStates;

public interface IContext<T> where T : IState
{
    public void SetState(T nextState);
}
