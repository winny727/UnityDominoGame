using System.Collections.Generic;
using UnityEngine;

public static class CameraUtility
{
    public static void FitTopDownOrthographicCamera(Camera cam, List<Vector3> positions, float padding = 1f)
    {
        if (cam == null || positions == null || positions.Count == 0)
            return;

        float minX = float.MaxValue;
        float maxX = float.MinValue;
        float minZ = float.MaxValue;
        float maxZ = float.MinValue;

        foreach (var pos in positions)
        {
            if (pos.x < minX) minX = pos.x;
            if (pos.x > maxX) maxX = pos.x;
            if (pos.z < minZ) minZ = pos.z;
            if (pos.z > maxZ) maxZ = pos.z;
        }

        // 中心点
        float centerX = (minX + maxX) * 0.5f;
        float centerZ = (minZ + maxZ) * 0.5f;

        cam.orthographic = true;
        cam.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
        cam.transform.position = new Vector3(centerX, cam.transform.position.y, centerZ);

        // 包围范围 + 边距
        float width = (maxX - minX) + padding * 2f;
        float height = (maxZ - minZ) + padding * 2f;

        float requiredSizeByHeight = height * 0.5f;
        float requiredSizeByWidth = width * 0.5f / cam.aspect;

        cam.orthographicSize = Mathf.Max(requiredSizeByHeight, requiredSizeByWidth);
    }
}
