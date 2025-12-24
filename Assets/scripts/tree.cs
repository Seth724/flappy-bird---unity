using UnityEngine;

public class TreeScroll : MonoBehaviour
{
    public float speed = 0.8f;
    public float extraWidth = 2f;   // how far off-screen before reset

    private float leftBoundX;
    private float rightSpawnX;
    private float spriteWidth;

    void Start()
    {
        Camera cam = Camera.main;

        // world width of camera
        float camHalfH = cam.orthographicSize;
        float camHalfW = camHalfH * cam.aspect;

        leftBoundX = cam.transform.position.x - camHalfW - extraWidth;
        rightSpawnX = cam.transform.position.x + camHalfW + extraWidth;

        // sprite width in world units
        var sr = GetComponent<SpriteRenderer>();
        spriteWidth = sr.bounds.size.x;
    }

    void Update()
    {
        transform.position += Vector3.left * speed * Time.deltaTime;

        // if fully past left side, move to right side
        if (transform.position.x < leftBoundX - spriteWidth)
        {
            Vector3 p = transform.position;
            p.x = rightSpawnX + Random.Range(0f, 2f);   // little randomness
            transform.position = p;
        }
    }
}
