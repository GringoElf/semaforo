using UnityEngine;
using System.Collections;

public class ModoAuto : MonoBehaviour
{
    //Variables

    public GameObject[] bloquesColores;
    private bool flag;

    //Corrutina
    private IEnumerator CorrutinaRotarAutomatico()
    {
        CambiarRojo();
        //Esperar
        yield return new WaitForSeconds(1);
        CambiarAmarillo();
        //Esperar
        yield return new WaitForSeconds(1);
        CambiarVerde();
        //Esperar
        yield return new WaitForSeconds(1);
        flag = false;
        RotarAutomatico();
    }
    //Llamar Corrutina
    public void RotarAutomatico()
    {
        if (flag == false)
        {
            StartCoroutine(CorrutinaRotarAutomatico());
            flag = true;
        }
        
    }

    public void DetenerModoAuto()
    {
        //Detener corrutinas
        StopAllCoroutines();
        flag = false;
    }



    public void CambiarRojo()
    {
        //Encender Rojo
        bloquesColores[0].SetActive(true);
        //Apagar Verde y Amarillo
        bloquesColores[1].SetActive(false);
        bloquesColores[2].SetActive(false);
    }
    
    public void CambiarAmarillo()
    {
        //Encender Amarello
        bloquesColores[1].SetActive(true);
        //Apagar Verde y Rojo
        bloquesColores[2].SetActive(false);
        bloquesColores[0].SetActive(false);
    }
    
    public void CambiarVerde()
    {
        //Encender Verde
        bloquesColores[2].SetActive(true);
        //Apagar Rojo y Amarillo
        bloquesColores[1].SetActive(false);
        bloquesColores[0].SetActive(false);
    }
    
    
}
