using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Videogame.GameObjects.Bullets;

public interface IPooleableObject
{
    public void setActive(bool active);
    public bool isActive();
    public void reset();
}
