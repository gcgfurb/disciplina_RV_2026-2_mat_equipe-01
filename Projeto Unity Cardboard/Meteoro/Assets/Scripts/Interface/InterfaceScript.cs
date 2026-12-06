using UnityEngine;
using UnityEngine.SceneManagement;

public class InterfaceScript : MonoBehaviour
{
    [Header("Painéis do Menu")]
    public GameObject menuPanel;
    public GameObject configPanel;
    public GameObject sobrePanel;
    public GameObject multiplayerPanel;

    void Start()
    {
        BackToMainMenu();
    }

    public void OpenPanel(GameObject targetPanel)
    {
        if (targetPanel == null) return;

        // Desativa todos os painéis
        menuPanel.SetActive(false);
        configPanel.SetActive(false);
        sobrePanel.SetActive(false);
        multiplayerPanel.SetActive(false);

        // Ativa somente o painel selecionado
        targetPanel.SetActive(true);
    }

    public void BackToMainMenu()
    {
        OpenPanel(menuPanel);
    }

    public void ChangeSceneByName(string name)
    {
        if(ConnectionManager.instance.IsServer)
            ConnectionManager.instance.SceneManager.LoadScene(name, LoadSceneMode.Single);
    }

    public void StartSinglePlayer()
    {
        ConnectionManager.instance.StartSinglePlayer();
    }

    public void StartServer()
    {
        ConnectionManager.instance.InitializeServer();
    }

    public void StartClient()
    {
        ConnectionManager.instance.ConnectAsClient();
    }
}
