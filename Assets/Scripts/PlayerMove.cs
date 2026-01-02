using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMove : MonoBehaviour
{
    public static float h = 0;
    Rigidbody2D rb;
    public int maxspeed;
    public float jumppower = 3f;
    public static int jumpnum = 0;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        Debug.Log(Make_Something.tree);
        Debug.Log(Make_Something.iron);
        Debug.Log(Make_Something.coal);
        Debug.Log(Make_Something.diamond);
        rb = GetComponent<Rigidbody2D>();
        h = Input.GetAxisRaw("Horizontal");
        rb.AddForce(h * Vector2.right, ForceMode2D.Impulse);
        if (rb.linearVelocityX > maxspeed)
        {
            rb.linearVelocity = new Vector2(maxspeed, rb.linearVelocityY);
        }
        else if (rb.linearVelocityX < -1 *maxspeed)
        {
            rb.linearVelocity = new Vector2(-1 * maxspeed, rb.linearVelocityY);
        }
        if (h == 0)
        {
            rb.linearVelocity = new Vector2(0, rb.linearVelocityY);
        }
        if ((Input.GetKeyDown(KeyCode.Space)) && jumpnum == 0)
        {
            rb.AddForce(Vector2.up * jumppower, ForceMode2D.Impulse);
            jumpnum = 1;
        }

    }
    void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.tag == "Gang" || other.gameObject.tag == "Ddang")
        {
            jumpnum = 0;
        }
    }
}
