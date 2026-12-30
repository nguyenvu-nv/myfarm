using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
public class PlayerMovement_mouse : MonoBehaviour
{
    public Rigidbody2D rb;
    public float speed = 5f;
    public Animator animator;
    private Vector2 targetPositon;
    private Vector2 movement;
    private bool isMoving;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButtonDown(button: 0)){
            targetPositon= Camera.main.ScreenToWorldPoint(Input.mousePosition);
            isMoving = true;
        }
        movement = (targetPositon - rb.position).normalized;
        animator.SetFloat(name: "horizontal", movement.x);
        animator.SetFloat(name: "vertical", movement.y);
        animator.SetFloat(name: "speed", isMoving? 1 : 0);
    }
    private void FixedUpdate()
    {
        if (isMoving == true)
        {

            rb.MovePosition(rb.position + movement * speed * Time.fixedDeltaTime);
            if (Vector2.Distance(rb.position, targetPositon) < 0.2)
            {
                isMoving = false;
            }
        }
    }
}
