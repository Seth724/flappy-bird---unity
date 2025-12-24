// // using UnityEngine;

// // public class PipeSpawner : MonoBehaviour
// // {
// //     // Start is called once before the first execution of Update after the MonoBehaviour is created
// //     public GameObject pipe;
    
// //     void Start()
// //     {
// //         Instantiate(pipe, transform.position, Quaternion.identity);
// //     }

// //     // Update is called once per frame
// //     void Update()
// //     {
        
// //     }
// // }


// using UnityEngine;

// public class PipeSpawner : MonoBehaviour
// {
//     public GameObject pipePrefab;

//     [Header("Spawn")]
//     public float spawnInterval = 3f;
//     public float spawnX = 10f;

//     [Header("Vertical Range")]
//     public float padding = 0.5f;     // distance from screen top/bottom
//     public float gap = 2.5f;         // same gap used in your pipe prefab

//     private float timer;

//     void Update()
//     {
//         timer += Time.deltaTime;
//         if (timer >= spawnInterval)
//         {
//             timer = 0f;
//             Spawn();
//         }
//     }

//     void Spawn()
//     {
//         Camera cam = Camera.main;

//         float camHalfHeight = cam.orthographicSize;
//         float camCenterY = cam.transform.position.y;

//         float minY = camCenterY - camHalfHeight + padding + (gap * 0.5f);
//         float maxY = camCenterY + camHalfHeight - padding - (gap * 0.5f);

//         float y = Random.Range(minY, maxY);

//         Vector3 pos = new Vector3(spawnX, y, 0f);
//         Instantiate(pipePrefab, pos, Quaternion.identity);
//     }
// }


using UnityEngine;

public class PipeSpawner : MonoBehaviour
{
    public GameObject pipePrefab;

    public float spawnInterval = 3.5f;
    public float gap = 2.5f;
    public float edgeOffset = 1.5f;   // how far outside the camera to spawn
    public float padding = 0.7f;      // keep gap away from top/bottom a bit

    Camera cam;

    void Start()
    {
        cam = Camera.main;

        Spawn(); // spawn immediately
        InvokeRepeating(nameof(Spawn), spawnInterval, spawnInterval); // then repeat
    }

    void Spawn()
    {
        float camHalfH = cam.orthographicSize;
        float camHalfW = camHalfH * cam.aspect;

        float rightEdgeX = cam.transform.position.x + camHalfW;
        float spawnX = rightEdgeX + edgeOffset;

        float minY = cam.transform.position.y - camHalfH + padding + gap * 0.5f;
        float maxY = cam.transform.position.y + camHalfH - padding - gap * 0.5f;

        float y = Random.Range(minY, maxY);

        Instantiate(pipePrefab, new Vector3(spawnX, y, 0f), Quaternion.identity);
    }
}
