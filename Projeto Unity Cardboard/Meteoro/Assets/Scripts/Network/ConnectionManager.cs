using Unity.Netcode;
using Unity.Netcode.Transports.SinglePlayer;
using Unity.Netcode.Transports.UTP;

public class ConnectionManager : NetworkManager
{
    private NetworkTransport m_DefaultTransport;
    public bool isSinglePlayer = false;
    public static ConnectionManager instance;

    private void Start()
    {
        instance = this;
        m_DefaultTransport = NetworkConfig.NetworkTransport;
    }

    public void StartHosting()
    {
        var multiplayerTransport = GetComponent<UnityTransport>();
        Singleton.NetworkConfig.NetworkTransport = multiplayerTransport;

        OnServerStopped += OnServerStoppedConnection;
        NetworkManager.Singleton.StartHost();
    }

    public void ConnectClient()
    {
        NetworkManager.Singleton.StartClient();
    }

    public void StartSinglePlayer()
    {
        var singlePlayerTransport = GetComponent<SinglePlayerTransport>();
        Singleton.NetworkConfig.NetworkTransport = singlePlayerTransport;

        OnServerStopped += OnServerStoppedSinglePlayer;
        isSinglePlayer = true;
        NetworkManager.Singleton.StartHost();
    }

    private void OnServerStoppedConnection(bool obj)
    {
        OnServerStopped -= OnServerStoppedConnection;
        NetworkConfig.NetworkTransport = m_DefaultTransport;
    }

    private void OnServerStoppedSinglePlayer(bool obj)
    {
        OnServerStopped -= OnServerStoppedSinglePlayer;
        NetworkConfig.NetworkTransport = m_DefaultTransport;
        isSinglePlayer = false;
    }
}
