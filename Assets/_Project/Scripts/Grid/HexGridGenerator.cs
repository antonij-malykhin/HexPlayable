using System.Collections.Generic;
using UnityEngine;

public static class HexGridGenerator
{
    public static List<HexCoord> Generate(HexGridConfig config)
    {
        List<HexCoord> result = new List<HexCoord>();

        for (int q = -config.MaxQ; q <= config.MaxQ; q++)
        {
            for (int r = -config.MaxR; r <= config.MaxR; r++)
            {
                if (config.UseHexShape)
                {
                    int s = -q - r;

                    if (Mathf.Max(
                            Mathf.Abs(q),
                            Mathf.Abs(r),
                            Mathf.Abs(s))
                        > config.HexShapeRadius)
                        continue;
                }

                result.Add(new HexCoord(q, r));
            }
        }

        return result;
    }
}
