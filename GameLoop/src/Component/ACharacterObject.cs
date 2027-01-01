using GameLoop;
using Videogame.src.Bullets;

namespace Videogame.src.Component;

public abstract class ACharacterObject(FixedGameLoop parent)
{
    public IInputComponent? InputComponent { get; set; }
    public IMoveComponent? MoveComponent { get; set; }
    public IRenderComponent? RenderComponent { get; set; }
    public IShootComponent? ShootComponent { get; set; }
    public ObjectPool Bullets { get; set; }
    public FixedGameLoop Parent { get; private set; } = parent;

    public virtual void Update(float deltaTime)
    {
    }

    public void Input()
    {
        InputComponent?.Input();
    }

    public void FixedUpdate(float fixedDeltaTime)
    {
        MoveComponent?.Move(fixedDeltaTime);
    }

    public void Render()
    {
        RenderComponent?.Render();
    }

    public void Shoot()
    {
        ShootComponent?.Shoot();
    }
}