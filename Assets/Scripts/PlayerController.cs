using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private int playerId;
    public bool isLocalPlayer = false;

    private Vector3 targetPosition;

    [SerializeField] private float smoothing = 15f;

    [Header("Multimedia & Visuals")]
    [SerializeField] private GameObject visualNormal;

    [SerializeField] private GameObject visualPerseguidor;

    private Animator animatorActivo;
    private Rigidbody rb;

    private void Start()
    {
        targetPosition = transform.position;
        rb = GetComponent<Rigidbody>();

        GameManager gm = Object.FindFirstObjectByType<GameManager>();

        if (gm != null)
        {
            gm.RegisterPlayer(this);
        }
    }

    public void ConfigurarRol(bool esPerseguidor)
    {
        if (visualNormal != null && visualPerseguidor != null)
        {
            visualNormal.SetActive(!esPerseguidor);
            visualPerseguidor.SetActive(esPerseguidor);

            if (esPerseguidor)
            {
                animatorActivo = visualPerseguidor.GetComponent<Animator>();
            }
            else
            {
                animatorActivo = visualNormal.GetComponent<Animator>();
            }
        }
    }

    public void MovePlayer(Vector3 position)
    {
        if (!isLocalPlayer)
        {
            targetPosition = position;
        }
    }

    private void FixedUpdate()
    {
        if (!isLocalPlayer)
        {
            Vector3 proximaPos = Vector3.Lerp(
                rb.position,
                targetPosition,
                Time.fixedDeltaTime * smoothing
            );

            rb.MovePosition(proximaPos);
        }
    }

    private void Update()
    {
        Vector3 direccionMovimiento = Vector3.zero;

       if (isLocalPlayer)
{
    float h = 0f;
    float v = 0f;

    // Player 1 = WASD
    if (playerId == 0)
    {
        if (Input.GetKey(KeyCode.A)) h = -1;
        if (Input.GetKey(KeyCode.D)) h = 1;
        if (Input.GetKey(KeyCode.W)) v = 1;
        if (Input.GetKey(KeyCode.S)) v = -1;
    }

    // Player 2 = Flechas
    if (playerId == 1)
    {
        if (Input.GetKey(KeyCode.LeftArrow)) h = -1;
        if (Input.GetKey(KeyCode.RightArrow)) h = 1;
        if (Input.GetKey(KeyCode.UpArrow)) v = 1;
        if (Input.GetKey(KeyCode.DownArrow)) v = -1;
    }

    direccionMovimiento = new Vector3(h, 0, v);
}
        else
        {

            direccionMovimiento = targetPosition - transform.position;
        }

        // ROTACIÓN
        if (direccionMovimiento.magnitude > 0.1f)
        {
            direccionMovimiento.y = 0;

            Quaternion nuevaRotacion =
                Quaternion.LookRotation(direccionMovimiento.normalized);

            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                nuevaRotacion,
                Time.deltaTime * 10f
            );
        }

        // ANIMACIÓN
        if (animatorActivo != null)
        {
            float velocidadParaAnimar = 0f;

            if (isLocalPlayer)
            {
                velocidadParaAnimar = direccionMovimiento.magnitude;
            }
            else
            {
                float distanciaAlObjetivo =
                    Vector3.Distance(transform.position, targetPosition);

                velocidadParaAnimar =
                    distanciaAlObjetivo > 0.1f ? 1f : 0f;
            }

            animatorActivo.SetFloat("Speed", velocidadParaAnimar);
        }
    }

    public int GetPlayerId()
    {
        return playerId;
    }

    public Vector3 GetPosition()
    {
        return transform.position;
    }

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("TRIGGER DETECTADO");
        if (other.CompareTag("Player"))
        {
            PlayerController otherController =
                other.GetComponent<PlayerController>();

            if (otherController != null)
            {
                GameManager gm =
                    Object.FindFirstObjectByType<GameManager>();

                if (gm != null)
                {
                    gm.CheckCollision(
                        playerId,
                        otherController.GetPlayerId()
                    );

                    Debug.Log("Choque detectado!");
                }
            }
        }
    }
}