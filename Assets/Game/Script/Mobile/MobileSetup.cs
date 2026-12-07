using UnityEngine;

public class MobileSetup : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Apply()
    {
        if (!Application.isMobilePlatform) return;
        
        Application.targetFrameRate = 60;
        
        Screen.sleepTimeout = SleepTimeout.NeverSleep;
    }
}
