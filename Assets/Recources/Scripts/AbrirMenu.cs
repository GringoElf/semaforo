using UnityEngine;

public class AbrirMenu : MonoBehaviour
{
    //Variables

    public bool estaAbierto = false;
    public GameObject panelOpciones;
    
    // = asignacion
    
    public void AbrirMenuOpciones()
    {
        // == comprobation
        if(estaAbierto == true) // si es verdadero
        {
            //Cambiar booleano
            estaAbierto = false;
            //Mensaje consola
            Debug.LogWarning("El menu esta cerrado");
            //Hacer objeto visible o no
            panelOpciones.SetActive(false);
        }
        else // si es falso
        {
            //Cambiar booleano
            estaAbierto = true;
            //Mensaje consola
            Debug.Log("El menu esta abierto");
            //Hacer objeto visible o no
            panelOpciones.SetActive(true);
        }
     

    }

}
