using UnityEngine;

public class SpawnLocationManager : MonoBehaviour
{
    public static SpawnLocationManager instance;
    private readonly float cloneYOffset = 0.6f;
    private readonly float playerYOffset = 1.6f;
    private void Awake()
    {
        instance = this;
    }

    public void RealocatePlayer(Transform player, Transform weapon, ulong clientId, bool isClone, bool isClient)
    {
        if(isClient)
        {
            foreach (Transform location in gameObject.transform)
            {
                if (location.GetComponent<SpawnLocation>().isTaken.Value && location.GetComponent<SpawnLocation>().clientId.Value == clientId)
                {
                    MovePlayer(location.gameObject, player, weapon, isClone);
                    break;
                }
            }
        }
        else
        {
            foreach (Transform location in gameObject.transform)
            {
                if (!location.GetComponent<SpawnLocation>().isTaken.Value)
                {
                    MovePlayer(location.gameObject, player, weapon, isClone);
                    location.GetComponent<SpawnLocation>().clientId.Value = clientId;
                    location.GetComponent<SpawnLocation>().isTaken.Value = true;
                    break;
                }
            }
        }
    }

    private void MovePlayer(GameObject location, Transform player, Transform weapon, bool isClone)
    {
        float yOffset;
        if (isClone)
            yOffset = cloneYOffset;
        else
            yOffset = playerYOffset;
        player.transform.position = new Vector3(
            location.transform.position.x,
            location.transform.position.y + yOffset,
            location.transform.position.z
            );
        if (weapon)
        {
            weapon.transform.position = new Vector3(
                location.transform.position.x,
                weapon.transform.position.y,
                weapon.transform.position.z
                );
        }
    }
}
