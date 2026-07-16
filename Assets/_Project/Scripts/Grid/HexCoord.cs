using System;

[Serializable]
public struct HexCoord : IEquatable<HexCoord>
{
    public int Q;
    public int R;

    public int S => -Q - R;

    public HexCoord(int q, int r)
    {
        Q = q;
        R = r;
    }

    public static HexCoord operator +(HexCoord left, HexCoord right)
        => new HexCoord(left.Q + right.Q, left.R + right.R);

    public bool Equals(HexCoord other)
        => Q == other.Q && R == other.R;

    public override bool Equals(object obj)
        => obj is HexCoord other && Equals(other);

    public override int GetHashCode()
        => HashCode.Combine(Q, R);

    public override string ToString()
        => $"({Q},{R})";
}