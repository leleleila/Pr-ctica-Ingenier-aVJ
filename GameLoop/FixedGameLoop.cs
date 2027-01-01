using System.Numerics;
using GameLoop.GameObjects;
using Raylib_cs;
using Videogame.src.Bullets;
using Videogame.src.Component.Player;
using Videogame.src.Menus.UI_Elements;

namespace GameLoop;

public class FixedGameLoop
{
    private const int FPS = 60;

    public Player player;
    private ObjectPool objectPool;

    public Camera3D Camera { get; set; }

    public bool Paused { get; set; }
    public event Action? Exit;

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

            Update(deltaTime);

            while (lag >= fixedUpdateInterval)
            {
                FixedUpdate((float)fixedUpdateInterval);
                lag -= fixedUpdateInterval;
            }

            Render();
        }

        Maze.Unload();
        Raylib.CloseWindow();
    }

    private void Init()
    {
        Raylib.SetTargetFPS(FPS);
        Raylib.DisableCursor();

        Camera = new Camera3D
        {
            Position = new Vector3(10.0f, 0.4f, 0.2f),
            Target = new Vector3(0.16f, 0.0f, 8.0f),
            Up = new Vector3(0.0f, 1.0f, 0.0f),
            FovY = 45f,
            Projection = CameraProjection.Perspective
        };

        Maze.Init();
        objectPool = new ObjectPool();
        player = new Player(Camera.Position, new Vector3(1f, 0f, 0f), 60, this, objectPool, Camera);

        Paused = false;
    }


    private void Update(float deltaTime)
    {
        if (Paused) return;
        player.Update(deltaTime);
        objectPool.Update(deltaTime);
    }

    private void FixedUpdate(float fixedDeltaTime)
    {
        if (Paused) return;
        player.FixedUpdate(fixedDeltaTime);
    }

    private void Render()
    {
        Raylib.BeginDrawing();
        Raylib.ClearBackground(Color.DarkGray);

        Maze.DrawMap(Camera);

        if (Paused)
        {
            Color pauseMenuColor = new(0, 0, 0, 150);

            float screenWidth = Raylib.GetScreenWidth();
            float screenHeight = Raylib.GetScreenHeight();

            Raylib.DrawRectangle(0, 0, 1000, 1000, pauseMenuColor);

            Button backBtn = new(3f, 10f, new(2f, 2f), 4f, "Back");
            if (backBtn.IsPressed())
                Paused = false;

            Button quitBtn = new(3f, 10f, new(2f, 3f), 4f, "Back");
            if (quitBtn.IsPressed())
                Exit?.Invoke();
        }

        Raylib.EndDrawing();
    }
}