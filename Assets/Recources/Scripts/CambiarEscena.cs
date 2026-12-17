using UnityEngine;
using UnityEngine.SceneManagement;

public class CambiarEscena : MonoBehaviour
{
   // Funcion pa ir a gameplay
    public void IrAGameplay()
    {
        SceneManager.LoadScene("Gameplay");


    }

    public void ReiniciarEscena()
    {
        SceneManager.LoadScene("Gameplay");
    
    }

    public void IrAMenu()
    {
        SceneManager.LoadScene("Menu");

    }

}
