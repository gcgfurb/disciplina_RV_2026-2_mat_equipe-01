using UnityEngine;

public class WeaponTrace : MonoBehaviour
{
    public LineRenderer trace;

    public float life = 1.0f;

    private void Update()
    {
        life -= Time.deltaTime;
        if (life <= 0.0f) Destroy(gameObject);
    }
}
