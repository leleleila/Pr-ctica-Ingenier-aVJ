using System.Numerics;
using GameLoop.GameObjects;
using Raylib_cs;
using Videogame.GameObjects.Component;
using Videogame.GameObjects.Monolithic;

using Player = Videogame.GameObjects.Component.Player;
using ObjectPool = Videogame.GameObjects.Bullets.ObjectPool;

namespace GameLoop;


public class FixedGameLoop
{
    private const int FPS = 30;
    
    private int _mazeScreenWidth;
    private int _mazeScreenHeight;
    
    private Player player;
    private ObjectPool objectPool;

    private Camera2D camera;
    
    public void Run()
    {
        Init();
        
        double fixedUpdateInterval = 1 / 60d;
        double lastTime = Raylib.GetTime();
        double lag = 0;
        
        while (!Raylib.WindowShouldClose())
        {
            double currentTime = Raylib.GetTime();
            float deltaTime = (float)(currentTime - lastTime);
            lastTime = currentTime;
            lag += deltaTime;
            
            ReadInput();
            Update(deltaTime);

            while (lag >= fixedUpdateInterval)
            {
                FixedUpdate((float)fixedUpdateInterval);    
                lag -= fixedUpdateInterval;
            }
            
            Render();
        }

        Raylib.CloseWindow();
    }

    private void Init()
    {
        Maze.Load(Path.Combine(AppContext.BaseDirectory, "Assets", "debug_maze.txt"));
        
        _mazeScreenWidth = (int)(Maze.Columns * Maze.TileSize * Maze.RenderScale);
        _mazeScreenHeight = (int)(Maze.Rows * Maze.TileSize * Maze.RenderScale);
        
        Raylib.SetTargetFPS(FPS);
        
        objectPool = new ObjectPool();
        player = new Player(Maze.GetTileCenter(5, 9), new Vector2(1, 0), 60, this, objectPool);

        camera = new Camera2D
        {
            Target = player.MoveComponent.Position,
            Offset = new Vector2(Raylib.GetScreenWidth() / 2f, Raylib.GetScreenHeight() / 2f),
            Rotation = 0,
            Zoom = 1
        };
        
    }

    private void ReadInput()
    {
        // Read input
        player.Input();
    }

    private void Update(float deltaTime)
    {
        player.Update(deltaTime);
        objectPool.Update(deltaTime);
    }

    private void FixedUpdate(float fixedDeltaTime)
    {
        player.FixedUpdate(fixedDeltaTime);

    }

    private void Render()
    {
        Vector2 playerScreenPos = Maze.ToScreen(player.MoveComponent.Position);

        camera.Target = playerScreenPos;
        camera.Offset = new Vector2(Raylib.GetScreenWidth() / 2, Raylib.GetScreenHeight() / 2);

        // Render
        Raylib.BeginDrawing();
            
        // Rener: clean background
        Raylib.ClearBackground(Color.Black);

        // Render: draw maze
        Raylib.BeginMode2D(camera);

        Maze.DrawVirtualWalls(); 
        Maze.DrawMazeTiles();
        player.Render();
        objectPool.Render();

        Raylib.EndMode2D();

       
            
        Raylib.EndDrawing();
    }
    
    
}