using Raylib_cs;
using System.Numerics;

namespace GameLoop.GameObjects;

public static class Maze
{
    private static readonly string mapImagePath = Path.Combine(AppContext.BaseDirectory, "Assets", "map.png");
    private static readonly string mapTexturePath = Path.Combine(AppContext.BaseDirectory, "Assets", "cubicmap_atlas.png");
    private static readonly Vector3 mapPosition = new(0.0f, 0.0f, 0.0f);

    private static Model mapModel;
    private static Texture2D textureCubicMap;
    private static Texture2D textureAtlas;

    public static void Init()
    {
        Image mapImage = Raylib.LoadImage(mapImagePath); // Cargamos la imagen del mapa 
        textureCubicMap = Raylib.LoadTextureFromImage(mapImage); // Se convierte la imagen a textura para display
        Mesh mapMesh = Raylib.GenMeshCubicmap(mapImage, Vector3.One); // Generamos el mapa a partir de la imagen
        Raylib.UnloadImage(mapImage); // Limpiamos
        mapModel = Raylib.LoadModelFromMesh(mapMesh);

        textureAtlas = Raylib.LoadTexture(mapTexturePath); // Cargamos la textura del mapa
        Raylib.SetMaterialTexture(ref mapModel, 0, MaterialMapIndex.Diffuse, ref textureAtlas); // Definimos la textura difusa
    }

    public static void DrawMap(Camera3D cam)
    {
        Raylib.BeginMode3D(cam);
        Raylib.DrawModel(mapModel, mapPosition, 1.0f, Color.White); //Se dibuja el mapa
        Raylib.EndMode3D();
    }

    public static void Unload()
    {
        if (textureAtlas.Id != 0) Raylib.UnloadTexture(textureAtlas);
        if (textureCubicMap.Id != 0) Raylib.UnloadTexture(textureCubicMap);
        Raylib.UnloadModel(mapModel);
    }
}