using Unity.Netcode;
using Unity.Netcode.Transports.SinglePlayer;
using Unity.Netcode.Transports.UTP;
using UnityEngine.SceneManagement;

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

    [Rpc(SendTo.Server)]
    public void ChangeSceneByNameRpc(string name)
    {
        ConnectionManager.instance.SceneManager.LoadScene(name, LoadSceneMode.Single);
    }

    public void StartHosting()
    {
        if(IsClient)
            ConnectionManager.Singleton.Shutdown();
        var multiplayerTransport = GetComponent<UnityTransport>();
        Singleton.NetworkConfig.NetworkTransport = multiplayerTransport;

        OnServerStopped += OnServerStoppedConnection;
        ConnectionManager.Singleton.StartHost();
    }

    public void InitializeServer()
    {
        if(IsClient || IsHost)
            ConnectionManager.Singleton.Shutdown();
        var multiplayerTransport = GetComponent<UnityTransport>();
        Singleton.NetworkConfig.NetworkTransport = multiplayerTransport;

        OnServerStopped += OnServerStoppedConnection;
        ConnectionManager.Singleton.StartServer();
    }

    public void ConnectAsClient()
    {
        if(IsHost || IsServer)
            ConnectionManager.Singleton.Shutdown();
        var multiplayerTransport = GetComponent<UnityTransport>();
        Singleton.NetworkConfig.NetworkTransport = multiplayerTransport;

        OnClientStopped += OnClientStoppedConnection;
        ConnectionManager.Singleton.StartClient();
    }

    public void StartSinglePlayer()
    {
        if(IsClient || IsHost)
            ConnectionManager.Singleton.Shutdown();
        var singlePlayerTransport = GetComponent<SinglePlayerTransport>();
        Singleton.NetworkConfig.NetworkTransport = singlePlayerTransport;

        OnServerStopped += OnServerStoppedSinglePlayer;
        isSinglePlayer = true;
        ConnectionManager.Singleton.StartHost();
    }

    private void OnClientStoppedConnection(bool obj)
    {
        OnClientStopped -= OnClientStoppedConnection;
        NetworkConfig.NetworkTransport = m_DefaultTransport;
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
