// using UnityEngine;

// public class pipes : MonoBehaviour
// {
//     // Start is called once before the first execution of Update after the MonoBehaviour is created
    
//     public float speed = 2f;
//     Rigidbody2D rb;
//     void Start()
//     {
        
//     }

//     // Update is called once per frame
//     void Update()
//     {
//         rb = GetComponent<Rigidbody2D>();
//         rb.linearVelocity = Vector2.left * speed;
//     }
//     private void OnTriggerEnter2D(Collider2D collision)
//     {
//         if (collision.gameObject.tag == "EndPipe")
//         {
//             Destroy(gameObject);
//         }
//     }
// }


using UnityEngine;

public class Pipes : MonoBehaviour
{
    public float speed = 2f;
    private Rigidbody2D rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void FixedUpdate()
    {
        rb.linearVelocity = Vector2.left * speed;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("EndPipe"))
        {
            Destroy(gameObject);
        }
    }
}
