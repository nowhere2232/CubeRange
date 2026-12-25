using UnityEngine;

public class Target : MonoBehaviour
{
    private bool isHit = false;

    public void Hit()
    {
        if (isHit) return;
        isHit = true;
        GameManager.Instance.AddScore();
        Destroy(gameObject);
    }
}
