namespace Videogame;

using Videogame.src.Menus;

class Program
{
    static void Main(string[] _)
    {
        MenuManager menuManager = new();
        menuManager.Init();
    }
}
