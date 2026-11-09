using UnityEngine;
using Unity.Netcode;

public class OfflineManager : MonoBehaviour
{
    void Start()
    {
        NetworkManager.Singleton.StartServer();
    }
}
