using UnityEngine;

public class MovimientoJuga : MonoBehaviour
{
    public float movientoEjeX;
    public float movientoEjeY;
    public float movientoEjeZ;
    //moviento y ejes y eso 

public float velocidad = 6.0f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        movientoEjeX = Input.GetAxis("Vertical") * Time.deltaTime * velocidad;
        movientoEjeZ = Input.GetAxis("Horizontal") * Time.deltaTime * velocidad;
        transform.Translate(movientoEjeZ, movientoEjeY, movientoEjeX);
    }
}
