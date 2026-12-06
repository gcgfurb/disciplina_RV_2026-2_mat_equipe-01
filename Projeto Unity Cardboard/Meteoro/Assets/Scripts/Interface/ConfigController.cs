
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ConfigController : MonoBehaviour
{
    public static ConfigController Instance;

    [Header("Volume")]
    public Image[] barrasVolume;
    private int volume = 3;

    [Header("FPS")]
    public TMP_Text textoFPS;
    private int fpsAtual = 60;

    [Header("Controller")]
    public TMP_Text textoController;
    public ControllerType controllerType = ControllerType.Touch;

    private void Awake()
    {
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        Start();
    }

    void Start()
    {
        AtualizarBarrasVolume();
        AtualizarTextoFPS();
        if (controllerType == ControllerType.Touch) SetControllerTouch();
        else if (controllerType == ControllerType.Timer) SetControllerTimer();

        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = fpsAtual;
    }

    // =================================
    // VOLUME
    // =================================

    public void AumentarVolume()
    {
        if (volume < 5)
        {
            volume++;
            AtualizarBarrasVolume();
        }
    }

    public void DiminuirVolume()
    {
        if (volume > 0)
        {
            volume--;
            AtualizarBarrasVolume();
        }
    }

    void AtualizarBarrasVolume()
    {
        if (barrasVolume != null)
        {
            for (int i = 0; i < barrasVolume.Length; i++)
            {
                barrasVolume[i].color = i < volume
                    ? Color.whiteSmoke
                    : Color.gray;
            }
        }

        AudioListener.volume = volume / 5f;
    }

    // =================================
    // FPS
    // =================================

    public void AumentarFPS()
    {
        if (fpsAtual == 60)
        {
            fpsAtual = 120;
            AtualizarFPS();
        }
    }

    public void DiminuirFPS()
    {
        if (fpsAtual == 120)
        {
            fpsAtual = 60;
            AtualizarFPS();
        }
    }

    void AtualizarFPS()
    {
        Application.targetFrameRate = fpsAtual;
        AtualizarTextoFPS();
    }

    void AtualizarTextoFPS()
    {
        if (textoFPS != null)
        {
            textoFPS.text = fpsAtual + " FPS";
        }
    }

    // =================================
    // CONTROLLER
    // =================================

    public void SetControllerTouch()
    {
        controllerType = ControllerType.Touch;
        CustomCardboardReticlePointer.instance.controllerType = controllerType;
        AtualizarControllerText();
    }

    public void SetControllerTimer()
    {
        controllerType = ControllerType.Timer;
        CustomCardboardReticlePointer.instance.controllerType = controllerType;
        AtualizarControllerText();
    }

    void AtualizarControllerText()
    {
        if (textoController != null)
        {
            switch (controllerType)
            {
                case ControllerType.Timer: textoController.text = "Timer"; break;
                case ControllerType.Touch: textoController.text = "Touch"; break;
            }
        }
    }
}
