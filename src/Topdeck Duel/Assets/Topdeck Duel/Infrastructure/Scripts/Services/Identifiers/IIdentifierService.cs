namespace Project.Infrastructure.Services
{
  public interface IIdentifierService
  {
    int Next();
    void SetSeed(int seed);
    void Reset();
  }
}