using UnityEngine;

public class HexGrid
{
    readonly Transform board;

    readonly float radius;

    readonly float sqrt3 = Mathf.Sqrt(3f);

    public HexGrid(Transform boardTransform, float hexRadius)
    {
        board = boardTransform;
        radius = hexRadius;
    }

    /// <summary>
    /// Координаты клетки -> мировая позиция
    /// </summary>
    public Vector3 HexToWorld(HexCoord coord)
    {
        float x = radius * 1.5f * coord.Q;

        float z = radius * sqrt3 * (coord.R + coord.Q * 0.5f);

        return board.TransformPoint(new Vector3(x, 0, z));
    }

    /// <summary>
    /// Мировая позиция -> координаты клетки
    /// </summary>
    public HexCoord WorldToHex(Vector3 world)
    {
        Vector3 local = board.InverseTransformPoint(world);

        float q = (2f / 3f * local.x) / radius;

        float r = (-1f / 3f * local.x + sqrt3 / 3f * local.z) / radius;

        return CubeRound(q, r);
    }

    HexCoord CubeRound(float q, float r)
    {
        float x = q;
        float z = r;
        float y = -x - z;

        int rx = Mathf.RoundToInt(x);
        int ry = Mathf.RoundToInt(y);
        int rz = Mathf.RoundToInt(z);

        float dx = Mathf.Abs(rx - x);
        float dy = Mathf.Abs(ry - y);
        float dz = Mathf.Abs(rz - z);

        if (dx > dy && dx > dz)
            rx = -ry - rz;
        else if (dy > dz)
            ry = -rx - rz;
        else
            rz = -rx - ry;

        return new HexCoord(rx, rz);
    }
}
