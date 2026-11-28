using TMPro;
using UnityEngine;

[ExecuteAlways]
public class TMP3DText : MonoBehaviour
{
    [SerializeField] private TMP_Text sourceText;

    [Header("Extrusion")]
    [Min(0.001f)]
    public float depth = 0.1f;

    [Header("Output")]
    public MeshFilter targetMeshFilter;
    public MeshRenderer targetMeshRenderer;

    public TMP_Text SourceText => sourceText;
}
