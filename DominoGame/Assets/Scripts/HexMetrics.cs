using UnityEngine;

public static class HexMetrics
{
    public static float hexSize = 1f;

    public static Vector3 HexToWorld(HexCoord hex)
    {
        float x = hexSize * Mathf.Sqrt(3f) * (hex.q + hex.r * 0.5f);
        float z = hexSize * 1.5f * hex.r;
        return new Vector3(x, 0f, z);
    }
}
