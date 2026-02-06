using UnityEngine;

public class SquareMove : MonoBehaviour
{


    // Update is called once per frame
    void Update()
    {
        transform.Translate(Vector2.right * Time.deltaTime * 2f);
    }
}
