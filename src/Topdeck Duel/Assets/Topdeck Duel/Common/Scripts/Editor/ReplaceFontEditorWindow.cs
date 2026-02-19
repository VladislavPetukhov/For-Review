using System.Collections.Generic;
using Project.Common.Extensions;
using TMPro;
using UnityEditor;
using UnityEngine;

namespace Project.Common.Editor
{
  public class ReplaceFontEditorWindow : EditorWindow
  {
    [SerializeField] private List<UnityEngine.UI.Text> specifiedLegacyTextObjects = new();
    [SerializeField] private List<TextMeshProUGUI> specifiedTMPObjects = new();
    
    private static float _sizeX = 350;
    private static float _sizeY = 95;
    private static EditorWindow _window;

    private Font _newFont;
    private TMP_FontAsset _newTmpFont;
   
    private WindowType _windowType;
    private FontType _fontType;
    private Vector2 _scrollPosition = Vector2.zero;

    public static void ShowWindow()
    {
      _window = GetWindow(typeof(ReplaceFontEditorWindow));
      _window.titleContent = new("Replace font Tool");

      _sizeY = 95;
      _sizeX = 350;
      _window.maxSize = new(_sizeX, _sizeY);
      _window.minSize = new(_sizeX, _sizeY);
    }

    private void OnGUI()
    {
      _scrollPosition = GUILayout.BeginScrollView(_scrollPosition, false, _sizeY == 500, GUILayout.Width(_window.maxSize.x),
        GUILayout.Height(_window.maxSize.y));

      GUILayout.Space(10);

      ScriptableObject target = this;
      SerializedObject so = new(target);
      SerializedProperty specifiedLegacyTextObjectsProperty = so.FindProperty(nameof(specifiedLegacyTextObjects));
      SerializedProperty specifiedTMPObjectsProperty = so.FindProperty(nameof(specifiedTMPObjects));

      if (_fontType == FontType.LegacyText)
        _newFont = EditorGUILayout.ObjectField("New font", _newFont, typeof(Font), false) as Font;
      else _newTmpFont = EditorGUILayout.ObjectField("New font", _newTmpFont, typeof(TMP_FontAsset), false) as TMP_FontAsset;

      if (_windowType == WindowType.Specified)
      {
        EditorGUILayout
          .PropertyField(_fontType == FontType.LegacyText ? specifiedLegacyTextObjectsProperty : specifiedTMPObjectsProperty, true);
        _sizeY = 95 +
                EditorGUI.GetPropertyHeight(_fontType == FontType.LegacyText ? specifiedLegacyTextObjectsProperty : specifiedTMPObjectsProperty, true)
                + (_fontType == FontType.LegacyText
                  ? (specifiedLegacyTextObjects.Count != 0 ? 20 : 0)
                  : (specifiedTMPObjects.Count != 0 ? 20 : 0));
        _sizeY = Mathf.Clamp(_sizeY, 90, 500);
      }
      else _sizeY = 95;

      _windowType = (WindowType)EditorGUILayout.EnumPopup("Find place:", _windowType);

      _fontType = (FontType)EditorGUILayout.EnumPopup("Type:", _fontType);

      if (GUILayout.Button("Replace"))
      {
        switch (_windowType)
        {
          case WindowType.CurrentScene:
            if (_fontType == FontType.LegacyText) ReplaceFont.ReplaceFontInScene(_newFont);
            else ReplaceFont.ReplaceFontInScene(_newTmpFont);
            break;

          case WindowType.Prefabs:
            if (_fontType == FontType.LegacyText) ReplaceFont.ReplaceFontPrefab(_newFont);
            else ReplaceFont.ReplaceFontPrefab(_newTmpFont);
            break;

          case WindowType.InProject:
            if (_fontType == FontType.LegacyText) ReplaceFont.ReplaceFontInProject(_newFont);
            else ReplaceFont.ReplaceFontInProject(_newTmpFont);
            break;

          case WindowType.Specified:
            if (_fontType == FontType.LegacyText) ReplaceFont.ReplaceFontSpecified(_newFont, specifiedLegacyTextObjects);
            else ReplaceFont.ReplaceFontSpecified(_newTmpFont, specifiedTMPObjects);
            break;
        }
      }

      if (_windowType == WindowType.Specified)
      {
        bool listIsNotEmpty = _fontType == FontType.LegacyText ? specifiedLegacyTextObjects.Count != 0 : specifiedTMPObjects.Count != 0;
        if (listIsNotEmpty)
          if (GUILayout.Button("Clear"))
          {
            if (_fontType == FontType.LegacyText) specifiedLegacyTextObjects.Clear();
            else specifiedTMPObjects.Clear();
          }
      }

      GUILayout.EndScrollView();
      so.ApplyModifiedProperties();

      if (_window != null)
      {
        if (_sizeY.Approximately(500)) 
          _sizeX = 350 + 13;
        else 
          _sizeX = 350;

        _window.maxSize = new(_sizeX, _sizeY);
        _window.minSize = new(_sizeX, _sizeY);
      }
    }
  }

  public enum WindowType
  {
    [InspectorName("Current scene")] 
    CurrentScene = 0,
    Prefabs = 1,
    Specified = 2,

    [InspectorName("All files in project")]
    InProject = 3
  }

  public enum FontType
  {
    LegacyText = 0,
    TextMeshPro = 1
  }
}