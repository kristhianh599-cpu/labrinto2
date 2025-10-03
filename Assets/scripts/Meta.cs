using UnityEngine;
using TMPro;




public class Meta : MonoBehaviour
{
    [SerializeField]
    private GameObject pantallafinal;




    [SerializeField]
    private TextMeshProUGUI LabelTime;

    
   


    float tiempodejuego = 0f;
    bool  jugando = true;
    private void Update()
    {
        if (jugando == true)
        {
            tiempodejuego = tiempodejuego + Time.deltaTime;

        }
    }


    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Has ganado");
            pantallafinal.SetActive(true);
            other.GetComponent<MovimientoJuga>().enabled = false;
            jugando = false;
            LabelTime.text =  tiempodejuego.ToString("f2") + " segundos";
        }
    }
}
