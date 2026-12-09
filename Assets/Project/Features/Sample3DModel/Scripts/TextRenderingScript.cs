using System;
using UnityEngine;

//Shows the written text as 3D block letters in a pixel font, as big as the hologram's space allows.
public class TextRenderingScript : MonoBehaviour
{
    private const string STARTING_TEXT = "WRITE SOMETHING";

    private const float DEFAULT_SHAPE_RADIUS = 0.71f;
    private const float DEFAULT_SHAPE_HALF_HEIGHT = 0.5f;

    private static readonly char[] WORD_SEPARATORS = { ' ', '\t', '\n', '\r' };

    private const string VOXEL_SHADER_NAME = "Hologram/VoxelText";
    private const string VOXEL_OBJECT_NAME = "Block Letters";

    [Tooltip("Share of the hologram's space the text may use. 1 fills it completely.")]
    [Range(0.5f, 1f)]
    public float fillShare = 1f;

    [Header("Block Letters")]
    [Tooltip("Shader of the cubes. Each face's brightness is baked into vertex colors, so the letters show their depth without any light in the scene.")]
    public Shader voxelShader;

    [Tooltip("Thickness of the letters, counted in cubes.")]
    [Range(1, 8)]
    public int depthInCubes = 3;

    [Tooltip("Brightness of the left and right faces of the cubes, compared to the front.")]
    [Range(0f, 1f)]
    public float sideBrightness = 0.55f;

    [Tooltip("Brightness of the top and bottom faces of the cubes, compared to the front.")]
    [Range(0f, 1f)]
    public float capBrightness = 0.75f;

    private string _shownText;
    private bool _isShownWordPerLine;

    private float _width;
    private float _height;

    private VoxelMeshBuilder _meshBuilder;
    private Mesh _voxelMesh;
    private Material _voxelMaterial;

    void Start()
    {
        Prepare();
        Show(STARTING_TEXT, false);
    }

    void OnDestroy()
    {
        if (_voxelMesh != null)
        {
            Destroy(_voxelMesh);
        }
        if (_voxelMaterial != null)
        {
            Destroy(_voxelMaterial);
        }
    }

    public void UpdateText(string newText, bool isWordPerLine)
    {
        Prepare();

        string text = newText ?? "";
        if (text == _shownText && isWordPerLine == _isShownWordPerLine)
        {
            return;
        }
        _shownText = text;
        _isShownWordPerLine = isWordPerLine;

        Show(isWordPerLine ? OneWordPerLine(text) : text, isWordPerLine);
        Debug.Log($"Update Text has been called new value: {text}, one word per line: {isWordPerLine}");
    }

    private void Show(string text, bool isWordPerLine)
    {
        PixelTextFit fit = PixelTextLayout.Fit(text, !isWordPerLine, _width, _height, depthInCubes);
        VoxelGrid grid = fit.Grid;

        Vector2 origin = new Vector2(-grid.Columns * fit.CellSize / 2f, -grid.Rows * fit.CellSize / 2f);
        _meshBuilder.Build(_voxelMesh, grid, origin, fit.CellSize, depthInCubes * fit.CellSize,
            Color.white, Gray(sideBrightness), Gray(capBrightness));
    }

    private void Prepare()
    {
        if (_meshBuilder != null)
        {
            return;
        }
        FitIntoHologram();
        CreateBlockLetters();
    }

    private void FitIntoHologram()
    {
        Hologram hologram = FindAnyObjectByType<Hologram>();
        float radius = hologram != null ? hologram.shapeRadius : DEFAULT_SHAPE_RADIUS;
        float halfHeight = hologram != null ? hologram.shapeHalfHeight : DEFAULT_SHAPE_HALF_HEIGHT;

        Vector3 scale = transform.lossyScale;
        _width = 2f * radius * fillShare / Mathf.Abs(scale.x);
        _height = 2f * halfHeight * fillShare / Mathf.Abs(scale.y);
    }

    private void CreateBlockLetters()
    {
        _meshBuilder = new VoxelMeshBuilder();
        _voxelMesh = new Mesh { name = VOXEL_OBJECT_NAME };
        _voxelMaterial = new Material(voxelShader != null ? voxelShader : Shader.Find(VOXEL_SHADER_NAME));

        GameObject blockLetters = new GameObject(VOXEL_OBJECT_NAME);
        blockLetters.transform.SetParent(transform, false);
        blockLetters.AddComponent<MeshFilter>().sharedMesh = _voxelMesh;
        blockLetters.AddComponent<MeshRenderer>().sharedMaterial = _voxelMaterial;
    }

    private static Color Gray(float brightness)
    {
        return new Color(brightness, brightness, brightness, 1f);
    }

    private static string OneWordPerLine(string text)
    {
        return string.Join("\n", text.Split(WORD_SEPARATORS, StringSplitOptions.RemoveEmptyEntries));
    }
}
