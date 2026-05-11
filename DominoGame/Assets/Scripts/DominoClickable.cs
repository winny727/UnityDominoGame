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
        domino.Push();

        if (domino.indexInPath == 0)
        {
            Debug.Log("成功：找到了正确起点");
        }
        else
        {
            Debug.Log("失败：这不是能推倒全部骨牌的起点");
        }
    }
}
