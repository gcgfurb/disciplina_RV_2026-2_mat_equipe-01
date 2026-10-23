using UnityEngine;

public enum FPSLimitMode
{
    Max30 = 30,
    Max60 = 60,
    Max120 = 120,
    Max144 = 144,
}

public class SetFrameRateLimit : MonoBehaviour
{
    public FPSLimitMode FPSLimit = FPSLimitMode.Max120;
    
    [SerializeField] private FPSLimitMode FPSLimitEditor = FPSLimitMode.Max144;

    void Awake()
    {
        QualitySettings.vSyncCount = 0;

#if UNITY_EDITOR
        Application.targetFrameRate = (int)FPSLimitEditor;
#else
        Application.targetFrameRate = (int)FPSLimit;
#endif
    }
}
