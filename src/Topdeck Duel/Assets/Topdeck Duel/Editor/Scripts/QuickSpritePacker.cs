using System.IO;
using UnityEditor;
using UnityEngine;

namespace Editor
{
  public class QuickSpritePacker : EditorWindow
  {
    [MenuItem("Tools/Pack Selected Icons to Atlas")]
    public static void Pack()
    {
      var textures = Selection.GetFiltered<Texture2D>(SelectionMode.DeepAssets);

      if (textures.Length == 0)
      {
        Debug.LogError("No textures selected");
        return;
      }

      string path = "Assets/IconsAtlas.png";

      if (File.Exists(path))
      {
        AssetDatabase.DeleteAsset(path);
        AssetDatabase.Refresh();
      }

      int atlasSize = 2048;
      Texture2D atlas = new Texture2D(atlasSize, atlasSize);
      Rect[] uvs = atlas.PackTextures(textures, 2, atlasSize);
      byte[] bytes = atlas.EncodeToPNG();
      File.WriteAllBytes(path, bytes);

      DestroyImmediate(atlas);

      AssetDatabase.Refresh();

      TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
      if (importer == null)
      {
        Debug.LogError("Could not load importer");
        return;
      }

      importer.textureType = TextureImporterType.Sprite;
      importer.spriteImportMode = SpriteImportMode.Multiple;
      importer.mipmapEnabled = false;
      importer.filterMode = FilterMode.Bilinear;
      importer.textureCompression = TextureImporterCompression.Uncompressed;

      SerializedObject so = new SerializedObject(importer);
      SerializedProperty spriteSheetProp = so.FindProperty("m_SpriteSheet.m_Sprites");

      spriteSheetProp.ClearArray();

      for (int i = 0; i < uvs.Length; i++)
      {
        spriteSheetProp.InsertArrayElementAtIndex(i);
        SerializedProperty element = spriteSheetProp.GetArrayElementAtIndex(i);

        float x = uvs[i].x * atlasSize;
        float y = uvs[i].y * atlasSize;
        float w = uvs[i].width * atlasSize;
        float h = uvs[i].height * atlasSize;

        element.FindPropertyRelative("m_Name").stringValue = textures[i].name;

        SerializedProperty rectProp = element.FindPropertyRelative("m_Rect");
        rectProp.FindPropertyRelative("x").floatValue = x;
        rectProp.FindPropertyRelative("y").floatValue = y;
        rectProp.FindPropertyRelative("width").floatValue = w;
        rectProp.FindPropertyRelative("height").floatValue = h;

        element.FindPropertyRelative("m_Alignment").intValue = (int)SpriteAlignment.Center;
        element.FindPropertyRelative("m_Pivot").vector2Value = new Vector2(0.5f, 0.5f);

        element.FindPropertyRelative("m_SpriteID").stringValue = GUID.Generate().ToString();
      }

      so.ApplyModifiedProperties();

      importer.SaveAndReimport();

      Debug.Log($"Done. Created Atlas with {uvs.Length} icons at {path}");
    }
  }
}