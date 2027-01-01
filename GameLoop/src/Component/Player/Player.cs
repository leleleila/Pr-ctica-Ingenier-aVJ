using System.Numerics;
using GameLoop;
using Raylib_cs;
using Videogame.src.Bullets;

namespace Videogame.src.Component.Player;

public class Player : ACharacterObject
{
    private Camera3D cam;

    public Player(Vector3 position, Vector3 direction, float speed, FixedGameLoop parent, ObjectPool bullets, Camera3D cam) : base(parent)
    {
        InputComponent = new PlayerInput(direction, this);
        MoveComponent = new MoveCharacter(position, speed, this);
        RenderComponent = new RenderPlayer(this);
        ShootComponent = new ShootComponent(direction, position, speed * 2, this);
        Bullets = bullets;
        this.cam = cam;
    }

    public override void Update(float deltaTime)
    {
        Raylib.UpdateCamera(ref cam, CameraMode.FirstPerson);
        Parent.Camera = cam;

        if (MoveComponent != null)
            MoveComponent.Position = cam.Position;
    }
}