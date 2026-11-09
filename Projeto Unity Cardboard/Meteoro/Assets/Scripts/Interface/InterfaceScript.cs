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

    private EventSystem eventSystem;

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
    }

    void Update()
    {
        VerificarInteracaoVR();
    } // <-- Faltava fechar esta chave aqui!

    private void VerificarInteracaoVR()
    {
        if (raycaster == null || eventSystem == null) return;

        // Aponta a mira para o centro exato do ecrã do telemóvel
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
                    // Destaca visualmente o botão quando a câmara olha para ele
                    eventSystem.SetSelectedGameObject(result.gameObject);

                    // Corrigido: IsTriggerPressed é usado como propriedade (sem parênteses)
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
            // Limpa a seleção visual se não estiver a olhar para nenhum botão
            if (eventSystem.currentSelectedGameObject != null)
            {
                eventSystem.SetSelectedGameObject(null);
            }
        }
    }

    public void ChangeSceneByIndex(int index)
    {
        SceneManager.LoadScene(index);
    }
}