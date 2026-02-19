using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;

namespace Editor
{
  public class CodeMergerWindow : EditorWindow
  {
    private string _sourcePath = "Assets";
    private bool _removeUsings = true;
    private bool _removeNamespaces = true;
    private bool _addFileHeader = true; // Добавлять ли имя файла перед кодом

    [MenuItem("Tools/Code Merger")]
    public static void ShowWindow()
    {
      GetWindow<CodeMergerWindow>("Code Merger");
    }

    private void OnGUI()
    {
      GUILayout.Label("Настройки объединения скриптов", EditorStyles.boldLabel);
      EditorGUILayout.Space();

      GUILayout.Label("Папка с исходным кодом:", EditorStyles.label);
      EditorGUILayout.BeginHorizontal();
      _sourcePath = EditorGUILayout.TextField(_sourcePath);

      if (GUILayout.Button("Выбрать...", GUILayout.Width(80)))
      {
        string path = EditorUtility.OpenFolderPanel("Выберите папку с кодом", "Assets", "");

        if (!string.IsNullOrEmpty(path))
        {
          if (path.StartsWith(Application.dataPath))
            _sourcePath = "Assets" + path.Substring(Application.dataPath.Length);
          else
            _sourcePath = path;
        }
      }

      EditorGUILayout.EndHorizontal();
      EditorGUILayout.Space();

      _removeUsings = EditorGUILayout.Toggle("Удалять 'using'", _removeUsings);
      _removeNamespaces = EditorGUILayout.Toggle("Удалять 'namespace'", _removeNamespaces);
      _addFileHeader = EditorGUILayout.Toggle("Добавлять имя файла", _addFileHeader);

      EditorGUILayout.Space();
      EditorGUILayout.HelpBox("Скрипт найдет все .cs файлы в папке (и подпапках) и объединит их в один файл.", MessageType.Info);

      EditorGUILayout.Space();

      if (GUILayout.Button("Собрать и Сохранить", GUILayout.Height(40)))
        MergeScripts();
    }

    private void MergeScripts()
    {
      string fullPath = _sourcePath;

      if (_sourcePath.StartsWith("Assets"))
        fullPath = Path.Combine(Directory.GetParent(Application.dataPath).FullName, _sourcePath);

      if (!Directory.Exists(fullPath))
      {
        EditorUtility.DisplayDialog("Ошибка", "Указанная папка не существует!", "OK");
        return;
      }

      string[] files = Directory.GetFiles(fullPath, "*.cs", SearchOption.AllDirectories);
      StringBuilder finalContent = new StringBuilder();

      float progress = 0;

      foreach (string filePath in files)
      {
        EditorUtility.DisplayProgressBar("Обработка файлов", Path.GetFileName(filePath), progress / files.Length);

        string code = File.ReadAllText(filePath);

        if (_removeUsings)
          code = Regex.Replace(code, @"^\s*using\s+[^;]+;\r?\n?", "", RegexOptions.Multiline);

        if (_removeNamespaces)
          code = Regex.Replace(code, @"^\s*namespace\s+[\w\.]+(\s*\{)?\r?\n?", "", RegexOptions.Multiline);

        if (_addFileHeader)
        {
          finalContent.AppendLine("// ==================================================");
          finalContent.AppendLine($"// FILE: {Path.GetFileName(filePath)}");
          finalContent.AppendLine("// ==================================================");
        }

        finalContent.AppendLine(code.Trim());
        finalContent.AppendLine("\n");

        progress++;
      }

      EditorUtility.ClearProgressBar();

      string savePath = EditorUtility.SaveFilePanel("Сохранить результат", "", "MergedCode", "txt");

      if (!string.IsNullOrEmpty(savePath))
      {
        File.WriteAllText(savePath, finalContent.ToString());
        Debug.Log($"Готово! Объединено {files.Length} файлов. Сохранено в: {savePath}");
        Application.OpenURL(savePath); // Открывает файл сразу после создания
      }
    }
  }
}