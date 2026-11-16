using System.Linq;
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

    public void RepositionPlayer(bool isHost)
    {
        var player = GameObject.Find("Player");
        var shipWeapon = GameObject.Find("ShipWeapon");
        if(isHost)
        {
            player.transform.position = new Vector3(player.gameObject.transform.position.x + 2, player.gameObject.transform.position.y, player.gameObject.transform.position.z);
            shipWeapon.transform.position = new Vector3(shipWeapon.gameObject.transform.position.x + 2, shipWeapon.gameObject.transform.position.y, shipWeapon.gameObject.transform.position.z);
        }
        else
        {
            player.transform.position = new Vector3(player.gameObject.transform.position.x - 2, player.gameObject.transform.position.y, player.gameObject.transform.position.z);
            shipWeapon.transform.position = new Vector3(shipWeapon.gameObject.transform.position.x - 2, shipWeapon.gameObject.transform.position.y, shipWeapon.gameObject.transform.position.z);
        }
    }
    public void RepositionClone(bool isHost)
    {
        var clone = GameObject.FindGameObjectsWithTag("Clone").Last();
        if(isHost)
        {
            clone.transform.position = new Vector3(clone.gameObject.transform.position.x + 2, 1f, clone.gameObject.transform.position.z);
        }
        else
        {
            clone.transform.position = new Vector3(clone.gameObject.transform.position.x - 2, 1f, clone.gameObject.transform.position.z);
        }
    }
}
