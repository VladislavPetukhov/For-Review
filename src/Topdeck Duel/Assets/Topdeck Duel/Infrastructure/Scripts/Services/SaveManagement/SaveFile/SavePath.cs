using System.IO;
using UnityEngine;

namespace Project.Infrastructure.Services
{
  public class SavePath
  {
    public static readonly string Save = Path.Combine(Application.persistentDataPath, $"{nameof(Save)}.json");
  }
}