using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using GameLoop.GameObjects;
using Videogame.GameObjects.Component;

namespace Videogame.src.Component.Enemy;

public class EnemyInput : IInputComponent
{
    public Vector2 InputDirection { get; set; }
    public Vector2 FacingDirection { get; set; }

    public ACharacterObject Enemy;

    public EnemyInput(Vector2 direction, ACharacterObject enemy)
    {
        Enemy = enemy;
        InputDirection = direction;
        FacingDirection = direction;
    }

    public void Input()
    {
        (int x, int y) playerTile = Maze.GetTile(Enemy.Parent.player.MoveComponent.Position);
        (int x, int y) enemyTile = Maze.GetTile(Enemy.MoveComponent.Position);

        if (playerTile.x > enemyTile.x)
        {

        }
    }
}
