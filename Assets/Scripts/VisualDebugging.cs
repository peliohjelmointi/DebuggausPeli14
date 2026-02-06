using UnityEngine;

public class VisualDebugging : MonoBehaviour
{
    [SerializeField] GameObject cube;

    [SerializeField] bool isGUIActive = true;

    private void OnGUI()
    {
        if (isGUIActive) {
            //TEXT LABEL
            GUI.Label(new Rect(10, 10, 200, 20), "HELLO WORLD");
            GUI.Label(new Rect(30, 30, 200, 20), cube.transform.position.x.ToString());


            //BUTTON 
            if (GUI.Button(new Rect(100, 40, 100, 30), "Click me"))
            {
                cube.transform.position = Vector2.zero; // sama kuin 0,0 (0) jos 3D
            }
        }
   

    }
}
