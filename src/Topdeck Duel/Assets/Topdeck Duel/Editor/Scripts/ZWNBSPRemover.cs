using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;

namespace Editor
{
  public class ZWNBSPRemover : UnityEditor.Editor
  {
    [MenuItem("Assets/Tools/Remove ZWNBSP (Fix Scripts)")]
    private static void RemoveZWNBSP()
    {
      string selectedPath = AssetDatabase.GetAssetPath(Selection.activeObject);

      if (string.IsNullOrEmpty(selectedPath))
      {
        Debug.LogWarning("Ничего не выбрано.");
        return;
      }

      string fullPath = Path.GetFullPath(selectedPath);

      if (!Directory.Exists(fullPath))
      {
        if (File.Exists(fullPath) && fullPath.EndsWith(".cs"))
        {
          FixFile(fullPath);
          AssetDatabase.Refresh();
        }
        else
        {
          Debug.LogWarning("Пожалуйста, выберите папку или .cs файл.");
        }

        return;
      }

      string[] files = Directory.GetFiles(fullPath, "*.cs", SearchOption.AllDirectories);

      if (files.Length == 0)
      {
        Debug.Log("В выбранной папке нет .cs файлов.");
        return;
      }

      int fixedCount = 0;

      for (int i = 0; i < files.Length; i++)
      {
        string file = files[i];
        float progress = (float)i / files.Length;

        if (EditorUtility.DisplayCancelableProgressBar("Cleaning Scripts", $"Processing {Path.GetFileName(file)}...", progress))
        {
          break;
        }

        if (FixFile(file))
        {
          fixedCount++;
        }
      }

      EditorUtility.ClearProgressBar();
      AssetDatabase.Refresh();

      if (fixedCount > 0)
        Debug.Log($"<color=green>Успешно очищено файлов: {fixedCount}</color>");
      else
        Debug.Log("Файлов с ошибкой ZWNBSP не найдено.");
    }

    private static bool FixFile(string filePath)
    {
      try
      {
        string content = File.ReadAllText(filePath);
        
        if (content.Contains("\uFEFF"))
        {
          string cleanContent = content.Replace("\uFEFF", "");
          File.WriteAllText(filePath, cleanContent, new UTF8Encoding(true));

          return true;
        }
      }
      catch (System.Exception e)
      {
        Debug.LogError($"Ошибка при обработке файла {filePath}: {e.Message}");
      }

      return false;
    }

    [MenuItem("Assets/Tools/Remove ZWNBSP (Fix Scripts)", true)]
    private static bool RemoveZWNBSPValidation()
    {
      return Selection.activeObject != null;
    }
  }
}