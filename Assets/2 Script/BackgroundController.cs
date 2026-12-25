// using System.Collections;
// using System.Collections.Generic;
// using UnityEngine;

// public class BackgroundController : MonoBehaviour
// {
//     private float startPos, length;
//     public GameObject cam; // The camera object
//     public float parallaxEffect; // The speed at which the background should move relative to the camera

//     void Start()
//     {
//         startPos = transform.position.x; // Get the starting position of the background
//         length = GetComponent<SpriteRenderer>().bounds.size.x; // Get the width of the background
//     }

//     void FixedUpdate()
//     {
//         // Calculate the distance the background should move based on camera movement
//         float distance = cam.transform.position.x * parallaxEffect;

//         // Update the position based on camera position and parallax effect
//         transform.position = new Vector3(startPos + distance, transform.position.y, transform.position.z);

//         // Handle infinite scrolling by checking if the background has moved out of view
//         if (transform.position.x > startPos + length)
//         {
//             startPos += length; // Move the background seamlessly
//         }
//         else if (transform.position.x < startPos - length)
//         {
//             startPos -= length; // Move the background seamlessly
//         }
//     }
// }
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BackgroundController : MonoBehaviour
{
    private float startPos;
    public GameObject cam; // Kamera utama
    public float parallaxEffect; // Semakin kecil nilainya, makin lambat geraknya (efek parallax)

    void Start()
    {
        startPos = transform.position.x;
    }

    void FixedUpdate()
    {
        float distance = cam.transform.position.x * parallaxEffect;
        transform.position = new Vector3(startPos + distance, transform.position.y, transform.position.z);
    }
}
