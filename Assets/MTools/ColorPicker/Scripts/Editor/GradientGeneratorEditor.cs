using System;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace MTools.ColorPicker
{
    [CustomEditor(typeof(GradientGenerator))]
    public class GradientGeneratorEditor: Editor
    {
        private GradientGenerator generator;
        private Rect rectPreview;
        private Texture2D texture;
        private string fileName;
        private void OnEnable()
        {
            rectPreview = new Rect(100f, 200f, 100f, 100f);
        }
        public override void OnInspectorGUI()
        {
            base.OnInspectorGUI();
            generator = target as GradientGenerator;

            if (GUILayout.Button("Create"))
                OnClick_Create();
            if (GUILayout.Button("Clear"))
                OnClick_Clear();

            if (texture != null)
            {
                DrawFileName();
                if(GUILayout.Button("Save"))
                    OnClick_Save();
            }

            DrawPreview();
        }
        private void OnClick_Create()
        {
            texture = generator.Create();
        }
        private void OnClick_Clear()
        {
            texture = null;
        }
        private void OnClick_Save()
        {
            if (texture == null) return;
            string path = EditorUtility.OpenFolderPanel("Choose a folder", $"{Application.dataPath}/MTools/ColorPicker/Textures", string.Empty);

            if (string.IsNullOrEmpty(path))
                return;

            try
            {
                if(string.IsNullOrEmpty(fileName))
                    fileName = $"Gradient_{UnityEngine.Random.Range(100, 999)}";

                if (!fileName.Contains(".png"))
                    fileName += ".png";

                byte[] data = texture.EncodeToPNG();
                File.WriteAllBytes(path + "/" + fileName, data);
                Debug.Log("Save successful!");
                AssetDatabase.Refresh();
            }
            catch (Exception e)
            {
                Debug.LogException(e);
            }
        }
        private void DrawFileName()
        {
            GUILayout.BeginHorizontal();
            GUILayout.Label("File name");
            fileName = EditorGUILayout.TextField(fileName);
            GUILayout.EndHorizontal();
        }
        private void DrawPreview()
        {
            EditorGUILayout.LabelField("Preview");
            if (texture != null) 
                EditorGUI.DrawPreviewTexture(rectPreview, texture);
        }
    }
}
