using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    private bool _isMine = false;
    private float _speed = 1f;
    private Vector3 _targetPosition;


    // Start is called before the first frame update
    void Start()
    {
        // Check if this is the local player
        _isMine = Connection.Instance.IsMine(gameObject);

        // Set the target position to the current position
        _targetPosition = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        if (!_isMine)
        {
            return;
        }

        // Touch input handling
        if (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began)
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.GetTouch(0).position);
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit) && hit.collider.CompareTag("Ground"))
            {
                _targetPosition = hit.point;
                _targetPosition.y = transform.position.y; // Maintain player's current height

                // draw the ray in the editor for a 3 seconds
                Debug.DrawRay(ray.origin, ray.direction * 100, Color.green, 3f);
                Debug.Log("Touch input detected. Moving to " + _targetPosition.ToString());

            }
        }

        // Apply movement
        transform.position = Vector3.MoveTowards(transform.position, _targetPosition, _speed * Time.deltaTime);

        // rotate to face the direction of movement slowly
        if (transform.position != _targetPosition)
        {
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(_targetPosition - transform.position), 0.15F);
        }

        // if player is moving, play the walk animation and set the target ring to the target position
        if (transform.position != _targetPosition)
        {
            //GetComponent<Animator>().SetBool("isWalking", true);

            // set the target ring position
            TargetRing targetRing = FindObjectOfType<TargetRing>();

            targetRing?.SetActive(true);
            targetRing?.SetPosition(_targetPosition);

        }
        else
        {
            //GetComponent<Animator>().SetBool("isWalking", false);

            // set the target ring position
            TargetRing targetRing = FindObjectOfType<TargetRing>();

            //targetRing?.SetActive(false);
        }
    }
}
