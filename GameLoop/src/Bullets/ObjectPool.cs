using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace Videogame.GameObjects.Bullets;

public class ObjectPool : IObjectPool
{
    private readonly List<Bullet> _bullets;
    
    public ObjectPool()
    {
        _bullets = new List<Bullet>();

        for (int i = 0; i < 32; i++) 
        {
            _bullets.Add(new Bullet());
        }

        
        

    }


    public IPooleableObject get()
    {
        Console.WriteLine(_bullets.Count);

        foreach(Bullet bullet in _bullets)
        {
            if (!bullet.isActive())
            {
                bullet.setActive(true);
                return bullet;
            }
        }

        //Evitar errar si no quedan, probablemente haya una mejor implementación si se os ocurre ponerla
        var extraBullet = new Bullet();
        extraBullet.setActive(true);
        _bullets.Add(extraBullet);
        return extraBullet;
    }

    public void release(IPooleableObject pooleableObject)
    {
        throw new NotImplementedException();
    }

    public void Update(float deltaTime)
    {
        foreach (Bullet bullet in _bullets)
        {
            if(bullet.isActive())
                bullet.Update(deltaTime);
        }
    }

    public void Render()
    {
        foreach(Bullet bullet in _bullets)
        {
            if (bullet.isActive())
                bullet.Render();
        }
    }
}
