using System;
using UnityEngine;

public class Timer : MonoBehaviour
{
    public TextMesh Text;

    void Update()
    {
        string time = TimeSpan.FromSeconds(GameManager.instance.gameTime).ToString(@"mm\:ss");
        Text.text = time;
    }
}
