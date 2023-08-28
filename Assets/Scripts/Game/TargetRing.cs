using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TargetRing : MonoBehaviour
{


    // Update is called once per frame
    void Update()
    {
        // always rotate the ring
        transform.Rotate(0, 1, 0);
    }

    public void SetPosition(Vector3 position)
    {
        position.y = 0.06f; // Set the height of the ring
        transform.position = position;
    }

    public void SetActive(bool active)
    {
        gameObject.SetActive(active);
    }
}
