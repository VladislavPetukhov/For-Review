using Newtonsoft.Json;

namespace Project.Infrastructure.Services.Json
{
  public class NewtonsoftJsonSerializer : IJsonSerializer
  {
    public string Serialize(object data) =>
      JsonConvert.SerializeObject(data, Formatting.Indented);

    public T Deserialize<T>(string json) =>
      JsonConvert.DeserializeObject<T>(json);
  }
}