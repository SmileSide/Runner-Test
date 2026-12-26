using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnvironmentMove : MonoBehaviour
{
    // Start is called before the first frame update
    public Vector2 StartPosition;
    public Vector2 EndPosition;
    private Rigidbody2D rb;
    public float speed;
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        rb.velocity = new Vector2(-speed, 0);
        if (transform.position.x <= EndPosition.x)
        {
            transform.position = StartPosition;
        }
    }
}
