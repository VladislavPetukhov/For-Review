namespace Project.Infrastructure.Services.Json
{
  public interface IJsonSerializer
  {
    string Serialize(object data);
    T Deserialize<T>(string json);
  }
}