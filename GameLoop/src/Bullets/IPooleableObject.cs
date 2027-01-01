namespace Videogame.src.Bullets;

public interface IPooleableObject
{
    public void setActive(bool active);
    public bool isActive();
    public void reset();
}
