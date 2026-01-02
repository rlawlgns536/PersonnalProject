using UnityEngine;

public class Make2 : MonoBehaviour
{
    public Vector2 pos;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (Make.col == true)
        {
            pos = new Vector2(0, 4);
        }
        else
        {
            pos = new Vector2(0, 10);
        }
        transform.position = new Vector3(pos.x, pos.y, transform.position.z);
    }
}



