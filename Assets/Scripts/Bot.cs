using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bot : MonoBehaviour
{
    public float speed;
    public float force;
    public int hitHeight;
    Animator animator;
    public Transform ball;
    public Transform target;

    Vector3 targetPosition;

    // Start is called before the first frame update
    void Start()
    {
        targetPosition = transform.position;
        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        Move();
    }

    void Move()
    {
        targetPosition.x = ball.position.x;
        transform.position = Vector3.MoveTowards(transform.position, targetPosition, speed * Time.deltaTime);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Ball"))
        {
            Debug.Log("Bot got the Ball, Hitting the Ball");
            Vector3 direction = target.position - transform.position;
            other.GetComponent<Rigidbody>().velocity = direction.normalized * force + new Vector3(0, hitHeight, 0);

            Vector3 ballDir = ball.position - transform.position;
            if(ballDir.x >= 0)
            {
                animator.Play("forehand");
            } else
            {
                animator.Play("backhand");
            }
        }
    }
}
