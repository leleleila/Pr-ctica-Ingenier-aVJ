namespace Videogame.src.Component.Player;

public class RenderPlayer : IRenderComponent
{
    private const int SpriteSize = 8;

    public ACharacterObject Player;

    public RenderPlayer(ACharacterObject player)
    {
        Player = player;
    }

    public void Render()
    {
        //Vector2 screenCenter = Maze.ToScreen(Player.MoveComponent.Position);

        //Raylib.DrawCircleV(
        //    screenCenter,
        //    (float)((SpriteSize * 0.5 - 2) * Maze.RenderScale),
        //    Color.Yellow
        //);
    }
}