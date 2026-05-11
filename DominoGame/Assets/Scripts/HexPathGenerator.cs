using System.Collections.Generic;
using UnityEngine;

public class HexPathGenerator
{
    public static readonly HexCoord[] Directions = new HexCoord[]
    {
        new HexCoord(1, 0),
        new HexCoord(1, -1),
        new HexCoord(0, -1),
        new HexCoord(-1, 0),
        new HexCoord(-1, 1),
        new HexCoord(0, 1)
    };

    // 数值越高，越倾向于拐弯和贴近已有路径
    private float bendDensityBias = 2f;

    public List<HexCoord> GeneratePath(int targetLength, float bendDensityBias = 2f, int maxAttempts = 1000)
    {
        this.bendDensityBias = bendDensityBias;

        for (int attempt = 0; attempt < maxAttempts; attempt++)
        {
            var path = new List<HexCoord>();
            var visited = new HashSet<Vector2Int>();

            HexCoord start = new HexCoord(0, 0);
            path.Add(start);
            visited.Add(new Vector2Int(start.q, start.r));

            if (DFS(path, visited, targetLength))
                return path;
        }

        return null;
    }

    private bool DFS(List<HexCoord> path, HashSet<Vector2Int> visited, int targetLength, int lastDirIndex = -1)
    {
        if (path.Count >= targetLength)
            return true;

        HexCoord current = path[path.Count - 1];
        List<(HexCoord coord, int dirIndex, float score)> neighbors = new List<(HexCoord, int, float)>();

        for (int dirIndex = 0; dirIndex < Directions.Length; dirIndex++)
        {
            // 如果不是第一步，则只允许同方向或相邻方向
            if (lastDirIndex != -1 && !IsAllowedDirection(lastDirIndex, dirIndex))
                continue;

            HexCoord next = current + Directions[dirIndex];
            Vector2Int key = new Vector2Int(next.q, next.r);

            if (!visited.Contains(key))
            {
                float score = EvaluateCandidate(next, dirIndex, lastDirIndex, visited);
                neighbors.Add((next, dirIndex, score));
            }
        }

        SortCandidates(neighbors);

        foreach (var neighbor in neighbors)
        {
            path.Add(neighbor.coord);
            visited.Add(new Vector2Int(neighbor.coord.q, neighbor.coord.r));

            if (DFS(path, visited, targetLength, neighbor.dirIndex))
                return true;

            path.RemoveAt(path.Count - 1);
            visited.Remove(new Vector2Int(neighbor.coord.q, neighbor.coord.r));
        }

        return false;
    }

    private float EvaluateCandidate(HexCoord next, int dirIndex, int lastDirIndex, HashSet<Vector2Int> visited)
    {
        float score = Random.value * 0.1f; // 少量随机扰动，避免完全固定

        // 1. 拐弯偏好：转弯比直行更高分
        if (lastDirIndex != -1)
        {
            bool isTurn = dirIndex != lastDirIndex;
            if (isTurn)
            {
                score += 1.0f * bendDensityBias;
            }
        }

        // 2. 密集偏好：候选格周围已访问邻居越多，越倾向选择
        int adjacentVisitedCount = CountVisitedNeighbors(next, visited);

        // 这里减1是因为当前格子本身通常就是一个已访问邻居
        int extraAdjacency = Mathf.Max(0, adjacentVisitedCount - 1);

        score += 1.0f * extraAdjacency * bendDensityBias;

        return score;
    }

    private int CountVisitedNeighbors(HexCoord coord, HashSet<Vector2Int> visited)
    {
        int count = 0;

        foreach (var dir in Directions)
        {
            HexCoord neighbor = coord + dir;
            if (visited.Contains(new Vector2Int(neighbor.q, neighbor.r)))
            {
                count++;
            }
        }

        return count;
    }

    private void SortCandidates(List<(HexCoord coord, int dirIndex, float score)> candidates)
    {
        // 分数高的优先；分数接近时随机
        candidates.Sort((a, b) =>
        {
            int compare = b.score.CompareTo(a.score);
            if (compare != 0)
                return compare;

            return Random.Range(-1, 2);
        });
    }

    private bool IsAllowedDirection(int lastDir, int newDir)
    {
        if (lastDir == newDir)
            return true;

        int left = (lastDir + 5) % 6;
        int right = (lastDir + 1) % 6;

        return newDir == left || newDir == right;
    }
}
