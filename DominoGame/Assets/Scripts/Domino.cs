using UnityEngine;

public class Domino : MonoBehaviour
{
    public int indexInPath;
    public Domino nextDomino;
    public bool isFallen = false;

    public void Push()
    {
        if (isFallen) return;
        isFallen = true;
        StartCoroutine(FallAndTrigger());
    }

    private System.Collections.IEnumerator FallAndTrigger()
    {
        Quaternion startRot = transform.rotation;
        Quaternion endRot = startRot * Quaternion.Euler(80f, 0f, 0f);

        float duration = 0.2f;
        float t = 0f;
        while (t < duration)
        {
            t += Time.deltaTime;
            transform.rotation = Quaternion.Slerp(startRot, endRot, t / duration);
            yield return null;
        }

        if (nextDomino != null)
        {
            yield return new WaitForSeconds(0.05f);
            nextDomino.Push();
        }
        else
        {
            if (GameManager.Instance.LeftTime > 0f && GameManager.Instance.MaxTime > 0)
            {
                GameManager.Instance.NextLevel();
            }
        }
    }
}
