


using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using UnityEngine.UI;


public class PlayerController : MonoBehaviour
{
    public float Force ;

    private Rigidbody2D rb;
    private Animator anim;

    private int Points = 0;
    public Text ScoreText;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
    }

    void Update()
{
    if (Mouse.current.leftButton.wasPressedThisFrame)
    {
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, Force);
        anim.SetBool("Clicked", true);
    }
    else
    {
        anim.SetBool("Clicked", false);
    }
}


    private void OnCollisionEnter2D(Collision2D collision)
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("PipeScore"))
        {
            Points++;
            ScoreText.text = Points.ToString();
        }
    }
}

