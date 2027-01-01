namespace Videogame.src.Menus.MenusStates;

public abstract class AMenuState(MenuManager menu) : IState
{
    protected MenuManager Menu { get; } = menu;

    public abstract void Enter();
    public abstract void Exit();
    public abstract void Update(float deltaTime);
}
