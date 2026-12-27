using System.Numerics;
using Raylib_cs;

namespace GameLoop.GameObjects;

public static class Maze
{
    public const int TileSize = 8;
    public static float RenderScale => 4.0f;

    private static string[] _tiles = Array.Empty<string>();

    public static int Columns => _tiles.Length == 0 ? 0 : _tiles[0].Length;
    public static int Rows => _tiles.Length;

    public static void Load(string path)
    {
        string[] tiles = File.ReadAllLines(path);

        if (tiles.Length == 0 || tiles[0].Length == 0 ||
            tiles.Any(row => row.Length != tiles[0].Length ||
                             row.Any(tile => tile != '#' && tile != ' ')))
        {
            throw new InvalidDataException("The maze must be rectangular and contain only '#' and spaces.");
        }
        
        _tiles = tiles;
    }

    public static (int, int) GetTile(Vector2 position)
    {
        return (
            (int)(position.X / TileSize),
            (int)(position.Y / TileSize)
        );
    }

    public static bool IsWalkable(int x, int y)
    {
        return x >= 0 && x < Columns && y >= 0 && y < Rows && _tiles[y][x] == ' ';
    }

    public static bool IsWall(int x, int y)
    {
        return x >= 0 && x < Columns && y >= 0 && y < Rows && _tiles[y][x] == '#';
    }

    public static Vector2 GetTileCenter(int x, int y)
    {
        return new Vector2(
            x * TileSize + TileSize * 0.5f - 1, 
            y * TileSize + TileSize * 0.5f - 1
        );
    }

    public static Vector2 GetTileCenter(Vector2 position)
    {
        (int x, int y) = GetTile(position);
        return GetTileCenter(x, y);
    }

    public static Vector2 ToScreen(Vector2 position)
    {
        return position * RenderScale;    
    }

    public static void DrawMazeTiles()
    {
        for (int x = 0; x <= Columns; x++)
        {
            int sx = (int)(x * TileSize * RenderScale);
            int height = (int)(Rows * TileSize * RenderScale);
            Raylib.DrawLine(sx, 0, sx, height, Color.DarkGray);
        }

        for (int y = 0; y <= Rows; y++)
        {
            int sy = (int)(y * TileSize * RenderScale);
            int width = (int)(Columns * TileSize * RenderScale);
            Raylib.DrawLine(0, sy, width, sy, Color.DarkGray);
        }
    }

    public static void DrawSingleTile(Vector2 position, Color color)
    {   
        (int x, int y) = GetTile(position); 

        Raylib.DrawRectangle(
            (int)(x * TileSize * RenderScale),  
            (int)(y * TileSize * RenderScale), 
            (int)(TileSize * RenderScale), 
            (int)(TileSize * RenderScale), 
            color);
    }

    public static void DrawVirtualWalls()
    {
        for (int y = 0; y < Rows; y++)
        {
            for (int x = 0; x < Columns; x++)
            {
                if (!IsWall(x, y))
                {
                    continue;
                }

                Vector2 center = GetTileCenter(x, y);
                bool rightWall = IsWall(x + 1, y);
                bool bottomWall = IsWall(x, y + 1);

                // Fill between four wall centers, leaving half-tile margins beside paths.
                if (rightWall && bottomWall && IsWall(x + 1, y + 1))
                {
                    Raylib.DrawRectangle(
                        (int)(center.X * RenderScale), 
                        (int)(center.Y * RenderScale), 
                        (int)(TileSize * RenderScale), 
                        (int)(TileSize * RenderScale), 
                        Color.Blue);
                }

                // Connections also draw the map's single-tile-thick outer boundary.
                if (rightWall)
                {
                    Raylib.DrawLineV(
                        center * RenderScale, 
                        GetTileCenter(x + 1, y) * RenderScale, 
                        Color.Blue);
                }

                if (bottomWall)
                {
                    Raylib.DrawLineV(
                        center * RenderScale, 
                        GetTileCenter(x, y + 1) * RenderScale, 
                        Color.Blue);
                }
            }
        }
    }
}
