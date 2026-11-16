using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInputController : MonoBehaviour
{
    [SerializeField]
    float speed,ThrustForce;
    Vector2 move;
    float directionX, directionZ;
    bool jump, isGrounded;
    Rigidbody rb;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        if (jump) //si me han pulsado pa q salte salto,sino me muevo solo y ya
        {
            Jump();
        }
        Move();
    }

    private void Move()
    {
        //movimiento hacia delante en el eje z (vector forward)
        transform.Translate(Vector3.right * speed * Time.deltaTime);
    }

    private void Jump()
    {
        Debug.Log("Jumping!"); //para q salga por la ventana de comandos
        rb.AddRelativeForce(Vector3.up * ThrustForce * Time.fixedDeltaTime); //tr
        jump = false; //para q vuelva a estar inicializado y que no siga saltando en bucle en cada frame
    }
    public void OnJump(InputValue value)
    {
        jump = value.isPressed;
    }

}
