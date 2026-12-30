using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public Rigidbody2D rb;
    public float speed = 5f;
    public Animator animator;
    private Vector2 movement;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        movement.x = Input.GetAxisRaw(axisName: "Horizontal");
        movement.y = Input.GetAxisRaw(axisName: "Vertical");

        animator.SetFloat(name: "horizontal", movement.x);
        animator.SetFloat(name: "vertical", movement.y);
        animator.SetFloat(name: "speed", movement.sqrMagnitude);
    }

    private void FixedUpdate()
    {
        rb.MovePosition(rb.position + movement * speed * Time.fixedDeltaTime);
    }
}
