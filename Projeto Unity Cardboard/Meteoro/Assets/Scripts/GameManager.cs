using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    [Header("References")]
    public Camera mainCamera;

    [Header("Configuration")]
    public LayerMask InteractableLayer;

    [Header("Scriptable Objects")]
    public Weapon[] weapons;

    public Asteroid[] asteroids;

    private void Awake()
    {
        instance = this;
    }

    public static bool IsInteractable(GameObject gameObject)
    {
        if (gameObject == null) return false;
        return (1 << gameObject.layer & instance.InteractableLayer) != 0;
    }
}
