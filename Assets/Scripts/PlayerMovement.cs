using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float speed = 5f;

    [Header("Control")]
    public bool useArrows = false;
    public bool isLocalPlayer = false;

    private Rigidbody rb;
    private Vector3 move;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        if (!isLocalPlayer) return;

        float h = 0f;
        float v = 0f;

        if (useArrows)
        {
            if (Input.GetKey(KeyCode.LeftArrow)) h = -1;
            if (Input.GetKey(KeyCode.RightArrow)) h = 1;
            if (Input.GetKey(KeyCode.UpArrow)) v = 1;
            if (Input.GetKey(KeyCode.DownArrow)) v = -1;
        }
        else
        {
            if (Input.GetKey(KeyCode.A)) h = -1;
            if (Input.GetKey(KeyCode.D)) h = 1;
            if (Input.GetKey(KeyCode.W)) v = 1;
            if (Input.GetKey(KeyCode.S)) v = -1;
        }

        move = new Vector3(h, 0f, v);

        if (move != Vector3.zero)
        {
            transform.forward = move;
        }
    }

    void FixedUpdate()
    {
        if (!isLocalPlayer) return;

        rb.MovePosition(
            rb.position + move * speed * Time.fixedDeltaTime
        );
    }
}