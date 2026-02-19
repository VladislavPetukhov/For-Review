using System;

namespace Project.Infrastructure.Services.Json
{
  public class NullJsonSerializer : IJsonSerializer
  {
    public string Serialize(object data) => 
      data is string result ? result : throw new NotImplementedException();

    public T Deserialize<T>(string json) => 
      json is T result ? result : throw new NotImplementedException();
  }
}