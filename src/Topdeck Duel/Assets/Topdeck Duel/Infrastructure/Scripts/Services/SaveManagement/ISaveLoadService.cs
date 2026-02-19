namespace Project.Infrastructure.Services
{
  public interface ISaveLoadService
  {
    void Save<T>(string path, T data);
    bool TryLoad<T>(string path, out T data);
    void RemoveSave(string playerData);
  }
}