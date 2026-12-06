
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ConfigController : MonoBehaviour
{
    [Header("Volume")]
    public Image[] barrasVolume;
    private int volume = 3;

    [Header("FPS")]
    public TMP_Text textoFPS;
    private int fpsAtual = 60;

    [Header("Controller")]
    public TMP_Text textoController;
    public ControllerType controllerType = ControllerType.Touch;

    void Start()
    {
        AtualizarBarrasVolume();
        AtualizarTextoFPS();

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
        for (int i = 0; i < barrasVolume.Length; i++)
        {
            barrasVolume[i].color = i < volume
                ? Color.whiteSmoke
                : Color.gray;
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
        textoFPS.text = fpsAtual + " FPS";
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
        switch (controllerType)
        {
            case ControllerType.Timer: textoController.text = "Timer"; break;
            case ControllerType.Touch: textoController.text = "Touch"; break;
        }
    }
}
