using System.Linq;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    public float gameTime = 0.0f;

    [Header("References")]
    public Camera mainCamera;

    [Header("Scriptable Objects")]
    public int startingWeaponIndex = 0;
    public Weapon[] weapons;

    public Asteroid[] asteroids;

    private void Awake()
    {
        instance = this;
    }

    public static bool IsInteractable(GameObject gameObject)
    {
        if (gameObject == null) return false;
        return (1 << gameObject.layer & CustomCardboardReticlePointer.instance.InteractableLayer) != 0;
    }

    private void Update()
    {
        gameTime += Time.deltaTime;
    }
}
