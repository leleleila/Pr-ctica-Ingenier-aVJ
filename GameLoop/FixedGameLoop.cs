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
        
        Raylib.InitWindow(
            _mazeScreenWidth - 1, 
            _mazeScreenHeight + 48, 
            "Gameloop");
        
        Raylib.SetTargetFPS(FPS);
        
        objectPool = new ObjectPool();
        player = new Player(Maze.GetTileCenter(5, 9), new Vector2(1, 0), 60, this, objectPool);
        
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
        // Render
        Raylib.BeginDrawing();
            
        // Rener: clean background
        Raylib.ClearBackground(Color.Black);
            
        // Render: draw maze
        Maze.DrawVirtualWalls(); 
        Maze.DrawMazeTiles();
            
        // Render: draw player
        player.Render();
        objectPool.Render();

        // Render: Title and FPS
        Raylib.DrawText("Hello NoGameloop!", 16, _mazeScreenHeight + 12, 20, Color.Yellow);
        RenderFpsCounter();
            
        Raylib.EndDrawing();
    }
    
    private void RenderFpsCounter()
    {
        const int fpsFontSize = 20;
        const int fpsMargin = 10;

        string fpsText = $"FPS: {Raylib.GetFPS()}";
        int textWidth = Raylib.MeasureText(fpsText, fpsFontSize);
        
        int x = Raylib.GetScreenWidth() - textWidth - fpsMargin;
        int y = _mazeScreenHeight + 12;
        Raylib.DrawText(fpsText, x, y, fpsFontSize, Color.Green);
    }
}