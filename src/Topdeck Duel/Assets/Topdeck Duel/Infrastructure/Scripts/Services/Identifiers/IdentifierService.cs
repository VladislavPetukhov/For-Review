namespace Project.Infrastructure.Services
{
  public class IdentifierService : IIdentifierService
  {
    private int _lastId = 1;

    public int Next()
    {
      unchecked
      {
        _lastId++;
      }

      return _lastId;
    }

    public void SetSeed(int seed)
    {
      _lastId = seed;
    }
    
    public void Reset()
    {
      _lastId = 1;
    }
  }
}