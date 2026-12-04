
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

    void Start()
    {
        AtualizarBarrasVolume();
        AtualizarTextoFPS();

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
}
