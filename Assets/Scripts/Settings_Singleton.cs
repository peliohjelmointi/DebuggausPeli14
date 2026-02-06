using UnityEngine;

public class Settings_Singleton : MonoBehaviour
{
    public static Settings_Singleton instance;

    public bool debugEnabled = true;

    private void Awake()
    {
        if(instance != null)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
        DontDestroyOnLoad(gameObject);

    

    }
}
