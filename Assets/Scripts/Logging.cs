using UnityEngine;

public class Logging : MonoBehaviour
{
    int x = 10;

    private void Start()
    {   
        if (Settings.DebugEnabled)
        {
            Debug.Log("Debug Log");
            print("print on alias Debug.Log");

            Debug.Log("<color=green><b>Green text.. </b></color>");
            Debug.Log("<color=green><i>Green text.. </i></color>");

            Debug.LogWarning("Log Warning");
            Debug.LogError("Log Error");

            Debug.Assert(x > 11, "X:n tulee olla isompi kuin 11");
            Debug.Assert(x < 3); //assertion failed
                                 //Debug.Assert(player != null);
        }

        Settings.Log("Tämä näkyy jos debugEnabled=true Settings-luokassa");
        Settings_Singleton.instance.debugEnabled = false;
        PrintHelloWorld();
        ChangeXTo100();
    }

    void PrintHelloWorld()
    {
        print("Hello World");       
    }

    void ChangeXTo100()
    {
        x = 100;
    }


    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.F1))
        {
            Settings.DebugEnabled = !Settings.DebugEnabled;
            Debug.Log("Debug mode: " + Settings.DebugEnabled);
        }
    }
}

// TIP: Pelin pausetus Unityssä: Aseta Time.TimeScale =0
//normaalisti arvo on 1