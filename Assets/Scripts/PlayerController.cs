using Unity.VisualScripting;
using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 7f;
    public bool HasReachedFinish;
    public Transform movePoint;
    public LayerMask blocksMovement;
    private Rigidbody2D rb;
    public bool isLoopFinished = false;
    public float distanceSnapThreshold = 2f;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        movePoint.parent = null;
        HasReachedFinish = false;
        movePoint.position = transform.position;
    }

    public enum Direction
    {
        UP,
        DOWN,
        RIGHT,
        LEFT
    }
    public void Move(Direction direction)
    {
        StartCoroutine(DelayedMove(direction));
    }

    private IEnumerator DelayedMove(Direction direction)
    {
        Vector3 vector;
        switch (direction)
        {
            case Direction.UP:
                vector = new Vector3(0, 1, 0);
                break;
            case Direction.DOWN:
                vector = new Vector3(0, -1, 0);
                break;
            case Direction.RIGHT:
                vector = new Vector3(1, 0, 0);
                break;
            case Direction.LEFT:
                vector = new Vector3(-1, 0, 0);
                break;
            default:
                vector = new Vector3(0, 0, 0);
                break;
        }
        while (!Physics2D.OverlapCircle(movePoint.position + vector, .2f, blocksMovement))
        {
            if (HasReachedFinish) 
            {
                break;
            }
            movePoint.position += vector;
            yield return new WaitForSeconds(0.5f);
        }
        isLoopFinished = true;
    }


    private void Update()
    {
        if (Vector3.Distance(transform.position, movePoint.position) > distanceSnapThreshold)
        {
            transform.position = movePoint.position;
        } 
        else
        { 
            transform.position = Vector3.MoveTowards(transform.position, movePoint.position, moveSpeed * Time.deltaTime); 
        }
            
    }
}