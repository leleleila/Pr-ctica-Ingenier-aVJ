using System.Numerics;
using GameLoop.GameObjects;
using Raylib_cs;
using Videogame.GameObjects.Monolithic;

using Player = Videogame.src.Component.Player.Player;
using ObjectPool = Videogame.GameObjects.Bullets.ObjectPool;
using System.Diagnostics;

namespace GameLoop;


public class FixedGameLoop
{
    private const int FPS = 30;
    
    private int _mazeScreenWidth;
    private int _mazeScreenHeight;
    
    public Player player;
    private ObjectPool objectPool;

    private Camera2D camera;

    public bool paused { get; set; }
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

        paused = false;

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
        if(paused) return;
        player.Update(deltaTime);
        objectPool.Update(deltaTime);
    }

    private void FixedUpdate(float fixedDeltaTime)
    {
        if (paused) return;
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

        Color pauseMenuColor = new Color(0,0,0,150);

        if (paused)
        {
            float screenWidth = Raylib.GetScreenWidth();
            float screenHeight = Raylib.GetScreenHeight();
            
            Raylib.DrawRectangle(0, 0, 1000, 1000, pauseMenuColor);


            //Back boton
            float buttonWidth = screenWidth / 3f;
            float buttonHeight = screenHeight / 10f;
            Rectangle startButton = new(
                (screenWidth - buttonWidth) / 2f,
                screenHeight * 2 / 4f,
                buttonWidth,
                buttonHeight
            );

            Vector2 mousePos = Raylib.GetMousePosition();
            bool isHovered = Raylib.CheckCollisionPointRec(mousePos, startButton);
            bool isClicked = isHovered && Raylib.IsMouseButtonReleased(MouseButton.Left);
            bool isSubmittedByKey = Raylib.IsKeyPressed(KeyboardKey.Enter) || Raylib.IsKeyPressed(KeyboardKey.Space);

            if (isClicked || isSubmittedByKey)
            {
                paused = false;
            }

            Color buttonColor = isHovered ? new Color(65, 105, 225, 255) : new Color(40, 44, 52, 255);
            Color borderColor = isHovered ? Color.Yellow : Color.RayWhite;

            Raylib.DrawRectangleRec(startButton, buttonColor);
            Raylib.DrawRectangleLinesEx(startButton, 2f, borderColor);

            const int labelFontSize = 28;
            int labelWidth = Raylib.MeasureText("Back", labelFontSize);
            int labelX = (int)(startButton.X + (startButton.Width - labelWidth) / 2f);
            int labelY = (int)(startButton.Y + (startButton.Height - labelFontSize) / 2f);
            Raylib.DrawText("Back", labelX, labelY, labelFontSize, Color.RayWhite);
            
            //Quit boton
            Rectangle quitButton = new(
                (screenWidth - buttonWidth) / 2f,
                screenHeight * 3 / 4f,
                buttonWidth,
                buttonHeight
            );

            isHovered = Raylib.CheckCollisionPointRec(mousePos, quitButton);
            isClicked = isHovered && Raylib.IsMouseButtonReleased(MouseButton.Left);
            isSubmittedByKey = Raylib.IsKeyPressed(KeyboardKey.Enter) || Raylib.IsKeyPressed(KeyboardKey.Space);

            if (isClicked || isSubmittedByKey)
            {
                Exit?.Invoke();
            }

            buttonColor = isHovered ? new Color(65, 105, 225, 255) : new Color(40, 44, 52, 255);
            borderColor = isHovered ? Color.Yellow : Color.RayWhite;

            Raylib.DrawRectangleRec(quitButton, buttonColor);
            Raylib.DrawRectangleLinesEx(quitButton, 2f, borderColor);

            labelWidth = Raylib.MeasureText("Quit", labelFontSize);
            labelX = (int)(quitButton.X + (quitButton.Width - labelWidth) / 2f);
            labelY = (int)(quitButton.Y + (quitButton.Height - labelFontSize) / 2f);
            Raylib.DrawText("Quit", labelX, labelY, labelFontSize, Color.RayWhite);

        }

        Raylib.EndDrawing();
    }
    
    
}