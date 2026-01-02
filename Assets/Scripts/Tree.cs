using UnityEngine;

public class Tree : MonoBehaviour
{
    private float time;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        time += Time.deltaTime;
    }
    void OnCollisionStay2D(Collision2D other)
    {
        if (time >= 1f && other.gameObject.tag == "Player")
        {
            time = 0f;
            Make_Something.tree += 1;
        }
    }
}
