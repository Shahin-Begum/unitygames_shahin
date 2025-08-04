using UnityEngine;

public class Ball : MonoBehaviour
{
    public int colorIndex;

    void OnMouseDown()
    {
        GameManager.Instance.HandleBallTap(colorIndex);
        Destroy(gameObject);
    }
}