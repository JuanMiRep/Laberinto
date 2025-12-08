using UnityEngine;

public class Movimiento : MonoBehaviour
{
    public float velocidadAvance = 4.0f;
    public float velocidadGiro = 200.0f;

    private CharacterController controlador;

    void Start()
    {
        controlador = GetComponent<CharacterController>();
    }

    void Update()
    {
        float valorGiro = Input.GetAxis("Horizontal");
        float valorAvance = Input.GetAxis("Vertical");



        float giroTotal = valorGiro * velocidadGiro * Time.deltaTime;

        transform.Rotate(Vector3.up * giroTotal);


        Vector3 movimientoLocal = new Vector3(0, 0, valorAvance);

        movimientoLocal *= velocidadAvance * Time.deltaTime;

        Vector3 movimientoGlobal = transform.TransformDirection(movimientoLocal);

        controlador.Move(movimientoGlobal);
    }
}