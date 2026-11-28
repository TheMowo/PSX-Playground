using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(TMP3DText))]
public class TMP3DTextEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        GUILayout.Space(10);

        if (GUILayout.Button("Generate 3D Mesh"))
        {
            TMP3DMeshBuilder.Generate((TMP3DText)target);
        }
    }
}