using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Videogame.GameObjects.Bullets;

public interface IObjectPool
{
    public IPooleableObject get();
    public void release(IPooleableObject pooleableObject);
}
