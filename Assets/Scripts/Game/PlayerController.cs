using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    private bool _isMine = false;
    private readonly float _speed = 1f;
    private Vector3 _startingTouchPosition; // Store the starting touch position
    private bool _isTouching = false; // Check if a touch is ongoing

    // Bounds
    private readonly float _maxX = 2.3f;
    private readonly float _maxZ = 4.9f;

    // Start is called before the first frame update
    void Start()
    {
        // Check if this is the local player
        _isMine = Connection.Instance.IsMine(gameObject);
    }

    // Update is called once per frame
    void Update()
    {
        if (!_isMine)
        {
            return;
        }

        HandleTouchInput(); // Detect touch input and update _startingTouchPosition
        Move(); // Move the player based on touch input
        RotateTowardsTheWayItsMoving(); // Rotate the player towards the way it's moving
        KeepPlayerInBounds(); // Keep the player in bounds
    }

    private void HandleTouchInput()
    {
        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);

            if (touch.phase == TouchPhase.Began)
            {
                _startingTouchPosition = touch.position;
                _isTouching = true;
            }
            else if (touch.phase == TouchPhase.Ended)
            {
                _isTouching = false;

                // stop the walk animation
                GetComponent<Animator>().SetBool("isRunning", false);
            }
        }
    }

    Vector3 movement;
    private void Move()
    {
        if (_isTouching)
        {
            Vector3 currentTouchPosition = Input.GetTouch(0).position;
            Vector3 touchDirection = (currentTouchPosition - _startingTouchPosition).normalized;

            // store the movement
            movement = -touchDirection * _speed * Time.deltaTime;

            if (!WaitingForOpponentDialog.IsHost)
            {
                movement = -movement;
            }

            // screen to world point
            movement.z = movement.y;
            movement.y = 0f;

            // translate with world point
            transform.Translate(movement, Space.World);

            if (movement != Vector3.zero)
            {
                // play the walk animation
                GetComponent<Animator>().SetBool("isRunning", true);
            }
        }
    }

    private void RotateTowardsTheWayItsMoving()
    {
        // rotate slowly towards the way its moving
        if (movement != Vector3.zero)
        {
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(movement), 0.15F);
        }
    }

    private void KeepPlayerInBounds()
    {
        Vector3 position = transform.position;

        if (position.x > _maxX)
        {
            position.x = _maxX;
        }
        else if (position.x < -_maxX)
        {
            position.x = -_maxX;
        }

        if (position.z > _maxZ)
        {
            position.z = _maxZ;
        }
        else if (position.z < -_maxZ)
        {
            position.z = -_maxZ;
        }

        transform.position = position;
    }
}
