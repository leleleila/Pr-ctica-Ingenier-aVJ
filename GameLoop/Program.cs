namespace GameLoop;

using Videogame.src.Menus;
using GameLoopImp = FixedGameLoop;

class Program
{
    static void Main(string[] args)
    {
        MenuManager menuManager = new MenuManager();
        menuManager.Run();

    }
}
