using System.Numerics;

namespace Videogame.src.Component.Enemy;

public class EnemyInput : IInputComponent
{
    public Vector3 InputDirection { get; set; }
    public Vector3 FacingDirection { get; set; }

    public ACharacterObject Enemy;

    public EnemyInput(Vector3 direction, ACharacterObject enemy)
    {
        Enemy = enemy;
        InputDirection = direction;
        FacingDirection = direction;
    }

    public void Input()
    {
        //(int x, int y) playerTile = Maze.GetTile(Enemy.Parent.player.MoveComponent.Position);
        //(int x, int y) enemyTile = Maze.GetTile(Enemy.MoveComponent.Position);

        //if (playerTile.x > enemyTile.x)
        //{

        //}
    }
}