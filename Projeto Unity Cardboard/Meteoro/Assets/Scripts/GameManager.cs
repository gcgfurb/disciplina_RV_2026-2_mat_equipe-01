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

    public void RepositionPlayer(bool isHost)
    {
        var player = GameObject.Find("Player");
        var shipWeapon = GameObject.Find("ShipWeapon");
        if(isHost)
        {
            player.transform.position = new Vector3(player.transform.position.x + 4, player.transform.position.y, player.transform.position.z);
            shipWeapon.transform.position = new Vector3(shipWeapon.transform.position.x + 4, shipWeapon.transform.position.y, shipWeapon.transform.position.z);
        }
        else
        {
            player.transform.position = new Vector3(player.transform.position.x - 4, player.transform.position.y, player.transform.position.z);
            shipWeapon.transform.position = new Vector3(shipWeapon.transform.position.x - 4, shipWeapon.transform.position.y, shipWeapon.transform.position.z);
        }
    }
    public void RepositionClone(bool isHost)
    {
        var clone = GameObject.FindGameObjectsWithTag("Clone").Last();
        if(isHost)
        {
            clone.transform.position = new Vector3(clone.transform.position.x + 4, 1f, clone.transform.position.z);
        }
        else
        {
            clone.transform.position = new Vector3(clone.gameObject.transform.position.x - 2, 1f, clone.gameObject.transform.position.z);
        }
    }

    private void Update()
    {
        gameTime += Time.deltaTime;
    }
}
