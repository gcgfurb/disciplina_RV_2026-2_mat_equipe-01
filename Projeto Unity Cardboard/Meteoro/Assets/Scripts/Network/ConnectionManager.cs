using Unity.Netcode;
using Unity.Netcode.Transports.SinglePlayer;
using Unity.Netcode.Transports.UTP;

public class ConnectionManager : NetworkManager
{
    private NetworkTransport m_DefaultTransport;
    public bool isSinglePlayer = false;
    public static ConnectionManager Instance;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        m_DefaultTransport = NetworkConfig.NetworkTransport;

        DontDestroyOnLoad(gameObject);
    }

    private void OnApplicationQuit()
    {
        ShutdownConnection();
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            ShutdownConnection();
            Instance = null;
        }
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

    public void ShutdownConnection()
    {
        if (IsListening)
        {
            Shutdown();
        }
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
