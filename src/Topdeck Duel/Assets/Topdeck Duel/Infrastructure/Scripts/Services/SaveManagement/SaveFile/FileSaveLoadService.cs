using System;
using System.IO;
using System.Text;
using Project.Infrastructure.Services.Json;
using UnityEngine;

namespace Project.Infrastructure.Services
{
  public class FileSaveLoadService : IFileSaveLoadService
  {
    private readonly IJsonSerializer _jsonSerializer;

    public FileSaveLoadService(IJsonSerializer jsonSerializer) =>
      _jsonSerializer = jsonSerializer;

    private string GetTmpPath(string path) => path + ".tmp";

    private string GetBakPath(string path) => path + ".bak";

    public void Save<T>(string path, T data)
    {
      if (string.IsNullOrEmpty(path))
        throw new ArgumentNullException(nameof(path));

      if (data == null)
        throw new ArgumentNullException(nameof(data));

      string directoryName = Path.GetDirectoryName(path);

      if (directoryName == null)
        throw new InvalidOperationException("Can not save file to this directory");

      if (!string.IsNullOrEmpty(directoryName))
        Directory.CreateDirectory(directoryName);

      string tmpPath = GetTmpPath(path);
      string bakPath = GetBakPath(path);

      try
      {
        string json = _jsonSerializer.Serialize(data);

        using (FileStream fileStream = new(tmpPath, FileMode.Create, FileAccess.Write, FileShare.None))
        using (StreamWriter streamWriter = new(fileStream, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false)))
        {
          streamWriter.Write(json);
          streamWriter.Flush();
          fileStream.Flush(true);
        }

        if (File.Exists(bakPath))
          File.Delete(bakPath);

        if (File.Exists(path))
          File.Move(path, bakPath);

        File.Move(tmpPath, path);

        if (File.Exists(bakPath))
          File.Delete(bakPath);

#if UNITY_EDITOR
        Debug.Log($"Saved to: {path}");
#endif
      }
      catch
      {
        try
        {
          if (!File.Exists(path) && File.Exists(bakPath))
            File.Move(bakPath, path);
        }
        catch
        {
          Debug.LogError("Failed to restore backup file after save failure.");
        }

        try
        {
          if (File.Exists(tmpPath))
            File.Delete(tmpPath);
        }
        catch
        {
          Debug.LogError("Failed to delete temporary file after save failure.");
        }

        throw;
      }
    }

    public bool TryLoad<T>(string path, out T data)
    {
      if (string.IsNullOrEmpty(path))
        throw new ArgumentNullException(nameof(path));

      string tmpPath = GetTmpPath(path);
      string bakPath = GetBakPath(path);

      try
      {
        if (!File.Exists(path))
        {
          if (File.Exists(bakPath))
            File.Move(bakPath, path);
          else if (File.Exists(tmpPath))
            File.Move(tmpPath, path);
        }
      }
      catch
      {
        Debug.LogError("Failed to restore save file from backup or temporary file.");
      }

      if (!File.Exists(path))
      {
        data = default;
        return false;
      }

      try
      {
        using StreamReader streamReader = new(path);
        data = _jsonSerializer.Deserialize<T>(streamReader.ReadToEnd());
        return true;
      }
      catch
      {
        Debug.LogError($"Failed to load or deserialize save file at path: {path}");
        data = default;
        return false;
      }
    }

    public void RemoveSave(string path)
    {
      if (string.IsNullOrEmpty(path))
        throw new ArgumentNullException(nameof(path));

      string tmpPath = GetTmpPath(path);
      string bakPath = GetBakPath(path);

      if (File.Exists(path))
        File.Delete(path);

      if (File.Exists(tmpPath))
        File.Delete(tmpPath);

      if (File.Exists(bakPath))
        File.Delete(bakPath);
    }
  }
}