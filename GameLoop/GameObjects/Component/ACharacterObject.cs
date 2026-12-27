using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GameLoop;
using Videogame.GameObjects.Bullets;

namespace Videogame.GameObjects.Component;

public abstract class ACharacterObject
{
    public IInputComponent? InputComponent { get; set; }
    public IMoveComponent? MoveComponent { get; set; }
    public IRenderComponent? RenderComponent { get; set; }
    public IShootComponent? ShootComponent { get; set; }
    public ObjectPool Bullets { get; set; }
    public FixedGameLoop Parent { get; private set; }

    public ACharacterObject(FixedGameLoop parent)
    {
        Parent = parent;
    }

    public void Update(float deltaTime)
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
