using UnityEngine;

public class DominoClickable : MonoBehaviour
{
    private Domino domino;

    void Awake()
    {
        domino = GetComponentInParent<Domino>();
    }

    void OnMouseDown()
    {
        if (GameManager.Instance.IsClick || GameManager.Instance.LeftTime <= 0f) return;

        domino.Push();

        GameManager.Instance.IsClick = true;
        if (domino.indexInPath == 0)
        {
            Debug.Log("成功：找到了正确起点");
        }
        else
        {
            GameManager.Instance.MaxTime = Mathf.Max(GameManager.Instance.MaxTime - domino.indexInPath, 0);
            Debug.Log("失败：这不是能推倒全部骨牌的起点");
        }
    }
}
