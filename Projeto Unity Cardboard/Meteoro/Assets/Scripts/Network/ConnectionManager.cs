using System.Collections.Generic;
using System.Net;
using Unity.Netcode;
using Unity.Netcode.Transports.SinglePlayer;
using Unity.Netcode.Transports.UTP;
#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.Events;
#endif
using UnityEngine;

public class ConnectionManager : NetworkManager
{
    private CustomNetworkDiscovery m_Discovery;
    Dictionary<IPAddress, DiscoveryResponseData> discoveredServers = new Dictionary<IPAddress, DiscoveryResponseData>();
    private NetworkTransport m_DefaultTransport;
    public bool isSinglePlayer = false;
    public static ConnectionManager instance;

#if UNITY_EDITOR
    void OnValidate()
    {
        if (m_Discovery == null) // This will only happen once because m_Discovery is a serialize field
        {
            m_Discovery = GetComponent<CustomNetworkDiscovery>();
            UnityEventTools.AddPersistentListener(m_Discovery.OnServerFound, OnServerFound);
            Undo.RecordObjects(new Object[] { this, m_Discovery}, "Set NetworkDiscovery");
        }
    }
#endif

    void OnServerFound(IPEndPoint sender, DiscoveryResponseData response)
    {
        discoveredServers[sender.Address] = response;
    }

    private void Start()
    {
        instance = this;
        m_Discovery = GetComponent<CustomNetworkDiscovery>();
        m_DefaultTransport = NetworkConfig.NetworkTransport;
        StartStandbyClient();
    }

    public void LogServerFinding(IPEndPoint ip, DiscoveryResponseData response)
    {
        Debug.Log(ip.Address + ":" + ip.Port + "; Response: " + response.ServerName);
    }

    public void DiscoverServers()
    {
        if (ConnectionManager.Singleton.IsClient &&
            ConnectionManager.Singleton.IsConnectedClient)
        {
            var multiplayerTransport = GetComponent<UnityTransport>();
            Singleton.NetworkConfig.NetworkTransport = multiplayerTransport;
            m_Discovery.ClientBroadcast(new DiscoveryBroadcastData());
        }
    }

    public void StartStandbyClient()
    {
        OnClientStopped += OnClientStoppedConnection;
        ConnectionManager.Singleton.StartClient();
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
        OnServerStopped -= OnClientStoppedConnection;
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
