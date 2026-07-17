using System;

[Serializable]
public struct HexCoord : IEquatable<HexCoord>
{
    public int Q;
    public int R;

    public HexCoord(int q, int r)
    {
        Q = q;
        R = r;
    }

    public static HexCoord operator +(HexCoord left, HexCoord right)
        => new HexCoord(left.Q + right.Q, left.R + right.R);

    public bool Equals(HexCoord other)
        => Q == other.Q && R == other.R;
}