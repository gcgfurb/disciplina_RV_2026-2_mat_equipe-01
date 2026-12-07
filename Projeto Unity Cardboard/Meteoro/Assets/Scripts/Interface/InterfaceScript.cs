using UnityEngine;
using UnityEngine.SceneManagement;

public class InterfaceScript : MonoBehaviour
{
    [Header("Painéis do Menu")]
    public GameObject menuPanel;
    public GameObject configPanel;
    public GameObject sobrePanel;
    public GameObject multiplayerPanel;

    private bool clickedStart = false;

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
        ConnectionManager.Instance.SceneManager.LoadScene(name, LoadSceneMode.Single);
    }

    public void StartSinglePlayer()
    {
        if (clickedStart) return;
        ConnectionManager.Instance.StartSinglePlayer();
        clickedStart = true;
    }

    public void StartServer()
    {
        if (clickedStart) return;
        ConnectionManager.Instance.InitializeServer();
        clickedStart = true;
    }

    public void StartHost()
    {
        if (clickedStart) return;
        ConnectionManager.Instance.StartHosting();
        clickedStart = true;
    }

    public void StartClient()
    {
        if (clickedStart) return;
        ConnectionManager.Instance.ConnectAsClient();
        clickedStart = true;
    }
}
