using UnityEngine;

public class PlayerFollow : MonoBehaviour
{
    public float speed = 5f;
    private Rigidbody2D rb;

    void Start()
    {
      rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        
        Vector2 vel = new Vector2(0,0);
        
       
        if (Input.GetKey(KeyCode.RightArrow))
        {
            vel.x = speed;
        }
        
        if (Input.GetKey(KeyCode.LeftArrow))
        {
            vel.x = -speed;
        }
      
        if (Input.GetKey(KeyCode.UpArrow))
        {
            vel.y = speed;
        }
       
        if (Input.GetKey(KeyCode.DownArrow))
        {
            vel.y = -speed;
        }
        
        
        rb.linearVelocity = vel;
    }
}
   





  
