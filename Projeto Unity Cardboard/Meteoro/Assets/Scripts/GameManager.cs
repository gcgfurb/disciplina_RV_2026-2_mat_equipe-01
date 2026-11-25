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

    public void RepositionPlayer()
    {
        var player = GameObject.Find("Player");
        var shipWeapon = GameObject.Find("ShipWeapon");
        SpawnLocationManager.instance.RealocatePlayer(player.transform, shipWeapon.transform, false);
    }
    public void RepositionClone()
    {
        var clone = GameObject.FindGameObjectsWithTag("Clone").Last();
        SpawnLocationManager.instance.RealocatePlayer(clone.transform, null, true);
    }

    private void Update()
    {
        gameTime += Time.deltaTime;
    }
}
