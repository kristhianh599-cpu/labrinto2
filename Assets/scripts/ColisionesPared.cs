using UnityEngine;


public class ColisionesPared : MonoBehaviour
{
    [SerializeField] Material materialPorDefecto;
   
    
    [SerializeField] Material materialPorChoque;


    bool paredRoja = false;


    float tiempoParaVolver = 5f;

    private void Update()
    {
    
        if (paredRoja == true)
        
        {
            tiempoParaVolver = tiempoParaVolver - Time.deltaTime;
            if (tiempoParaVolver <= 0.0f)
            {
                gameObject.GetComponent<MeshRenderer>().material = materialPorDefecto;
                paredRoja = false;
                tiempoParaVolver = 5f;
            }
        }


    }

    private void OnCollisionEnter(Collision col)
    {
       
        {
            


            if (col.gameObject.tag == "Player")
            {
                Debug.Log("Colisión con pared");
                gameObject.GetComponent<MeshRenderer>().material = materialPorChoque;
                paredRoja = true;
            }
        }
    }
}
