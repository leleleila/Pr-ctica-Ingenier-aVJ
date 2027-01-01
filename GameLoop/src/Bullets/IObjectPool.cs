namespace Videogame.src.Bullets;

public interface IObjectPool
{
    public IPooleableObject Get();
    public void Release(IPooleableObject pooleableObject);
}
