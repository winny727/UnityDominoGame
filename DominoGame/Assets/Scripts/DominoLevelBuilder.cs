using System.Collections.Generic;
using UnityEngine;

public class DominoLevelBuilder : MonoBehaviour
{
    public GameObject dominoPrefab;
    public GameObject dominoPrefab2;
    public GameObject dominoPrefabEnd;

    private List<Domino> dominos = new List<Domino>();

    public void BuildLevel(Camera camera, int levelIndex)
    {
        if (dominoPrefab == null)
        {
            Debug.LogError("Domino Prefab初始化失败");
            return;
        }

        HexPathGenerator generator = new HexPathGenerator();
        List<HexCoord> path = generator.GeneratePath(levelIndex + 10, Mathf.Clamp(levelIndex / 5, 1, 5));

        if (path == null)
        {
            Debug.LogError("路径生成失败");
            return;
        }

        if (dominos.Count > 0)
        {
            ClearLevel();
        }

        for (int i = 0; i < path.Count; i++)
        {
            Vector3 pos = HexMetrics.HexToWorld(path[i]);
            Quaternion rot = Quaternion.identity;

            if (i < path.Count - 1)
            {
                Vector3 nextPos = HexMetrics.HexToWorld(path[i + 1]);
                rot = Quaternion.LookRotation((nextPos - pos).normalized, Vector3.up);
            }
            else if (i > 0)
            {
                // 最后一个骨牌：和上一个保持同方向
                Vector3 prevPos = HexMetrics.HexToWorld(path[i - 1]);
                rot = Quaternion.LookRotation((pos - prevPos).normalized, Vector3.up);
            }

            GameObject prefabToUse = GetDominoPrefab(path, i, Mathf.Clamp(levelIndex / 50f, 0f, 0.8f));

            GameObject obj = Instantiate(prefabToUse, pos, rot);
            Domino domino = obj.GetComponent<Domino>();
            domino.indexInPath = i;
            dominos.Add(domino);
        }

        for (int i = 0; i < dominos.Count - 1; i++)
        {
            dominos[i].nextDomino = dominos[i + 1];
        }

        CameraUtility.FitTopDownOrthographicCamera(camera, dominos.ConvertAll(d => d.transform.position), 2f);
    }

    public void ClearLevel()
    {
        foreach (var domino in dominos)
        {
            if (domino != null)
            {
                Destroy(domino.gameObject);
            }
        }
        dominos.Clear();
    }

    private bool IsTurnPoint(List<HexCoord> path, int index)
    {
        if (index <= 0 || index >= path.Count - 1)
            return false;

        HexCoord dirPrev = new HexCoord(
            path[index].q - path[index - 1].q,
            path[index].r - path[index - 1].r
        );

        HexCoord dirNext = new HexCoord(
            path[index + 1].q - path[index].q,
            path[index + 1].r - path[index].r
        );

        return dirPrev.q != dirNext.q || dirPrev.r != dirNext.r;
    }

    private GameObject GetDominoPrefab(List<HexCoord> path, int index, float dominoPrefab2Chance)
    {
        // 最后一个固定终点 prefab
        if (index == path.Count - 1)
            return dominoPrefabEnd != null ? dominoPrefabEnd : dominoPrefab;

        if (index == 0)
            return dominoPrefab;

        bool isTurnPoint = IsTurnPoint(path, index);

        // 只有非拐点才有概率用 dominoPrefab2
        if (!isTurnPoint && dominoPrefab2 != null && Random.value < dominoPrefab2Chance)
            return dominoPrefab2;

        return dominoPrefab;
    }
}
