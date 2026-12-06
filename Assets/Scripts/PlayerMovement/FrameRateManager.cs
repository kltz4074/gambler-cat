using UnityEngine;

public class FrameRateManager : MonoBehaviour
{
    public int MaxRate = 9999;

    private void Awake()
    {
        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = MaxRate > 0 ? MaxRate : -1;
    }
}
