using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

//Turns a VoxelGrid into one mesh of cubes. Faces between two neighbouring cubes are left out,
//so the letters become solid blocks and the whole text stays a single small mesh.
public class VoxelMeshBuilder
{
    private const int MAX_16_BIT_VERTICES = 65535;

    private readonly List<Vector3> _vertices = new List<Vector3>();
    private readonly List<Color> _colors = new List<Color>();
    private readonly List<int> _triangles = new List<int>();

    public void Build(Mesh mesh, VoxelGrid grid, Vector2 origin, float cellSize, float depth, Color front, Color side, Color cap)
    {
        _vertices.Clear();
        _colors.Clear();
        _triangles.Clear();

        float z0 = -depth / 2f;
        float z1 = depth / 2f;

        for (int row = 0; row < grid.Rows; row++)
        {
            for (int column = 0; column < grid.Columns; column++)
            {
                if (!grid.IsFilled(column, row))
                {
                    continue;
                }

                float x0 = origin.x + column * cellSize;
                float x1 = x0 + cellSize;
                float y0 = origin.y + row * cellSize;
                float y1 = y0 + cellSize;

                AddQuad(new Vector3(x0, y0, z0), new Vector3(x0, y1, z0), new Vector3(x1, y1, z0), new Vector3(x1, y0, z0), front);
                AddQuad(new Vector3(x1, y0, z1), new Vector3(x1, y1, z1), new Vector3(x0, y1, z1), new Vector3(x0, y0, z1), front);

                if (!grid.IsFilled(column + 1, row))
                {
                    AddQuad(new Vector3(x1, y0, z0), new Vector3(x1, y1, z0), new Vector3(x1, y1, z1), new Vector3(x1, y0, z1), side);
                }
                if (!grid.IsFilled(column - 1, row))
                {
                    AddQuad(new Vector3(x0, y0, z1), new Vector3(x0, y1, z1), new Vector3(x0, y1, z0), new Vector3(x0, y0, z0), side);
                }
                if (!grid.IsFilled(column, row + 1))
                {
                    AddQuad(new Vector3(x0, y1, z0), new Vector3(x0, y1, z1), new Vector3(x1, y1, z1), new Vector3(x1, y1, z0), cap);
                }
                if (!grid.IsFilled(column, row - 1))
                {
                    AddQuad(new Vector3(x1, y0, z0), new Vector3(x1, y0, z1), new Vector3(x0, y0, z1), new Vector3(x0, y0, z0), cap);
                }
            }
        }

        mesh.Clear();
        mesh.indexFormat = _vertices.Count > MAX_16_BIT_VERTICES ? IndexFormat.UInt32 : IndexFormat.UInt16;
        mesh.SetVertices(_vertices);
        mesh.SetColors(_colors);
        mesh.SetTriangles(_triangles, 0);
        mesh.RecalculateBounds();
    }

    private void AddQuad(Vector3 bottomLeft, Vector3 topLeft, Vector3 topRight, Vector3 bottomRight, Color color)
    {
        int start = _vertices.Count;

        _vertices.Add(bottomLeft);
        _vertices.Add(topLeft);
        _vertices.Add(topRight);
        _vertices.Add(bottomRight);

        for (int i = 0; i < 4; i++)
        {
            _colors.Add(color);
        }

        _triangles.Add(start);
        _triangles.Add(start + 1);
        _triangles.Add(start + 2);
        _triangles.Add(start);
        _triangles.Add(start + 2);
        _triangles.Add(start + 3);
    }
}
