using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Google.XR.Cardboard;

public class InterfaceScript : MonoBehaviour
{
    [Header("Configurações da UI")]
    [Tooltip("Arraste o GraphicRaycaster do seu Canvas (se deixado em branco, ele procura automático)")]
    public GraphicRaycaster raycaster;

    [Tooltip("Arraste a Main Camera (se deixado em branco, usa a Camera.main)")]
    public Camera vrCamera;

    [Header("Painéis do Menu (preenchidos automaticamente se deixados em branco)")]
    public GameObject menuPanel;
    public GameObject configPanel;
    public GameObject sobrePanel;
    public GameObject controllerPanel;
    public GameObject multiplayerPanel;

    private EventSystem eventSystem;
    private GameObject[] allPanels;

    void Start()
    {
        if (raycaster == null)
        {
            raycaster = Object.FindAnyObjectByType<GraphicRaycaster>();
        }

        if (vrCamera == null)
        {
            vrCamera = Camera.main;
        }

        eventSystem = EventSystem.current;

        BuscarPaineisAutomaticamente();
        ConfigurarBotoesAutomaticamente();

        BackToMainMenu();
    }

    private void BuscarPaineisAutomaticamente()
    {
        Transform canvasTransform = raycaster != null ? raycaster.transform : null;

        if (canvasTransform != null)
        {
            if (menuPanel == null)
                menuPanel = BuscarFilho(canvasTransform, "MenuPanel");

            if (configPanel == null)
                configPanel = BuscarFilho(canvasTransform, "ConfigPanel");

            if (sobrePanel == null)
                sobrePanel = BuscarFilho(canvasTransform, "SobrePanel", "Sobre");

            if (controllerPanel == null)
                controllerPanel = BuscarFilho(canvasTransform, "ControllerPanel");

            if (multiplayerPanel == null)
                multiplayerPanel = BuscarFilho(canvasTransform, "MultiplayerPanel");
        }

        List<GameObject> encontrados = new List<GameObject>();
        AdicionarSeExistir(encontrados, menuPanel);
        AdicionarSeExistir(encontrados, configPanel);
        AdicionarSeExistir(encontrados, sobrePanel);
        AdicionarSeExistir(encontrados, controllerPanel);
        AdicionarSeExistir(encontrados, multiplayerPanel);

        allPanels = encontrados.ToArray();
    }

    private GameObject BuscarFilho(Transform pai, params string[] nomesPossiveis)
    {
        foreach (string nome in nomesPossiveis)
        {
            Transform encontrado = pai.Find(nome);
            if (encontrado != null)
            {
                return encontrado.gameObject;
            }
        }
        return null;
    }

    private void AdicionarSeExistir(List<GameObject> lista, GameObject painel)
    {
        if (painel != null && !lista.Contains(painel))
        {
            lista.Add(painel);
        }
    }

    private void ConfigurarBotoesAutomaticamente()
    {
        // Liga botões do MenuPanel pelo nome caso ainda não tenham evento no OnClick
        if (menuPanel != null)
        {
            LigarBotaoSeVazio(menuPanel.transform, "ConfigButton", configPanel);
            LigarBotaoSeVazio(menuPanel.transform, "SobreButton", sobrePanel);
            LigarBotaoSeVazio(menuPanel.transform, "ControllerButton", controllerPanel);
            LigarBotaoSeVazio(menuPanel.transform, "ControleButton", controllerPanel);
            LigarBotaoSeVazio(menuPanel.transform, "MultiplayerButton", multiplayerPanel);
        }

        // Liga botões de voltar nos painéis secundários
        GameObject[] secundarios = { configPanel, sobrePanel, controllerPanel, multiplayerPanel };
        foreach (GameObject painel in secundarios)
        {
            if (painel == null) continue;

            Button[] botoes = painel.GetComponentsInChildren<Button>(true);
            foreach (Button btn in botoes)
            {
                if (btn.name.ToLower().Contains("back") || btn.name.ToLower().Contains("voltar"))
                {
                    if (btn.onClick.GetPersistentEventCount() == 0)
                    {
                        btn.onClick.AddListener(BackToMainMenu);
                    }
                }
            }
        }
    }

    private void LigarBotaoSeVazio(Transform raiz, string nomeBotao, GameObject painelAlvo)
    {
        if (painelAlvo == null) return;

        Transform alvo = raiz.Find(nomeBotao);
        if (alvo == null) return;

        Button btn = alvo.GetComponent<Button>();
        if (btn != null && btn.onClick.GetPersistentEventCount() == 0)
        {
            btn.onClick.AddListener(() => OpenPanel(painelAlvo));
        }
    }

    void Update()
    {
        VerificarInteracaoVR();
    }

    private void VerificarInteracaoVR()
    {
        if (raycaster == null || eventSystem == null) return;

        PointerEventData pointerData = new PointerEventData(eventSystem)
        {
            position = new Vector2(Screen.width / 2f, Screen.height / 2f)
        };

        List<RaycastResult> results = new List<RaycastResult>();
        raycaster.Raycast(pointerData, results);

        if (results.Count > 0)
        {
            foreach (RaycastResult result in results)
            {
                Button btn = result.gameObject.GetComponent<Button>();
                if (btn != null)
                {
                    eventSystem.SetSelectedGameObject(result.gameObject);

                    if (Api.IsTriggerPressed || (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began))
                    {
                        btn.onClick.Invoke();
                    }
                    break;
                }
            }
        }
        else
        {
            if (eventSystem.currentSelectedGameObject != null)
            {
                eventSystem.SetSelectedGameObject(null);
            }
        }
    }

    public void OpenPanel(GameObject targetPanel)
    {
        if (targetPanel == null || allPanels == null) return;

        for (int i = 0; i < allPanels.Length; i++)
        {
            GameObject panel = allPanels[i];
            if (panel != null)
            {
                panel.SetActive(panel == targetPanel);
            }
        }

        if (eventSystem != null)
        {
            eventSystem.SetSelectedGameObject(null);
        }
    }

    public void BackToMainMenu()
    {
        if (menuPanel != null)
        {
            OpenPanel(menuPanel);
        }
    }

    public void ChangeSceneByIndex(int index)
    {
        SceneManager.LoadScene(index);
    }
}