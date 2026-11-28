using System.Collections.Generic;
using TMPro;
using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
#endif

public static class TMP3DMeshBuilder
{
    public static void Generate(TMP3DText component)
    {
        if (component == null)
            return;

        TMP_Text tmp = component.SourceText;

        if (tmp == null)
        {
            Debug.LogError("TMP reference missing.");
            return;
        }

        tmp.ForceMeshUpdate();

        TMP_TextInfo info = tmp.textInfo;

        List<Vector3> verts = new();
        List<int> tris = new();

        float depth = component.depth;

        for (int c = 0; c < info.characterCount; c++)
        {
            TMP_CharacterInfo character = info.characterInfo[c];

            if (!character.isVisible)
                continue;

            int materialIndex = character.materialReferenceIndex;
            int vertexIndex = character.vertexIndex;

            Vector3[] sourceVerts =
                info.meshInfo[materialIndex].vertices;

            Vector3 bl = sourceVerts[vertexIndex + 0];
            Vector3 tl = sourceVerts[vertexIndex + 1];
            Vector3 tr = sourceVerts[vertexIndex + 2];
            Vector3 br = sourceVerts[vertexIndex + 3];

            AddExtrudedQuad(verts, tris, bl, tl, tr, br, depth);
        }

        Mesh mesh = new();
        mesh.name = tmp.text + "_3D";

        mesh.SetVertices(verts);
        mesh.SetTriangles(tris, 0);

        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
        mesh.RecalculateTangents();

        component.targetMeshFilter.sharedMesh = mesh;

#if UNITY_EDITOR
        string path ="Assets/Generated/" +mesh.name +".asset";

        System.IO.Directory.CreateDirectory("Assets/Generated");

        AssetDatabase.CreateAsset(Object.Instantiate(mesh),AssetDatabase.GenerateUniqueAssetPath(path));

        AssetDatabase.SaveAssets();
#endif
    }

    private static void AddExtrudedQuad(List<Vector3> verts,List<int> tris,Vector3 bl,Vector3 tl, Vector3 tr,Vector3 br,float depth
    )
    {
        Vector3 backOffset = Vector3.back * depth;

        int start = verts.Count;

        Vector3 bbl = bl + backOffset;
        Vector3 btl = tl + backOffset;
        Vector3 btr = tr + backOffset;
        Vector3 bbr = br + backOffset;

        verts.Add(bl);
        verts.Add(tl);
        verts.Add(tr);
        verts.Add(br);

        verts.Add(bbl);
        verts.Add(btl);
        verts.Add(btr);
        verts.Add(bbr);

        tris.Add(start + 0);
        tris.Add(start + 1);
        tris.Add(start + 2);

        tris.Add(start + 0);
        tris.Add(start + 2);
        tris.Add(start + 3);

        tris.Add(start + 6);
        tris.Add(start + 5);
        tris.Add(start + 4);

        tris.Add(start + 7);
        tris.Add(start + 6);
        tris.Add(start + 4);

        AddSide(tris, start + 0, start + 1, start + 5, start + 4);
        AddSide(tris, start + 1, start + 2, start + 6, start + 5);
        AddSide(tris, start + 2, start + 3, start + 7, start + 6);
        AddSide(tris, start + 3, start + 0, start + 4, start + 7);
    }

    private static void AddSide(
        List<int> tris,int a,int b,int c,int d)
    {
        tris.Add(a);
        tris.Add(b);
        tris.Add(c);

        tris.Add(a);
        tris.Add(c);
        tris.Add(d);
    }
}